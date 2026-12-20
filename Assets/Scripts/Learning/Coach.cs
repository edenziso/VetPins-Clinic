using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
public partial class VetPins
{
    List<Part> plan;
    int planDate;
    bool NeedsWork(Part p) => Get("weak" + p.id) > 0 || Get("flag" + p.id) > 0;
    bool Due(Part p) => Get("seen" + p.id) > 0 && Get("due" + p.id) <= today;

    // Lower scores appear first on the personal review plan.
    int Priority(Part part)
    {
        if (Get("weak" + part.id) > 0) return 0;
        if (Get("flag" + part.id) > 0) return 1;
        if (Due(part)) return 2;
        return Get("seen" + part.id) == 0 ? 3 : 4;
    }

    IOrderedEnumerable<Part> Rank(IEnumerable<Part> pool) =>
        pool.OrderBy(Priority)
            .ThenByDescending(part => Get("miss" + part.id))
            .ThenBy(part => Get("due" + part.id));

    List<Part> Plan()
    {
        if (plan == null || planDate != today)
        {
            planDate = today;
            plan = Rank(items.Values).ToList();
        }
        return plan;
    }
    void Remember(int i, bool correct)
    {
        var p = deck[i];
        string id = p.id;
        Save("flag" + id, flags[i] ? 1 : 0);
        Save("skip" + id, string.IsNullOrWhiteSpace(answers[i]) ? 1 : 0);
        if (!correct)
            Save("miss" + id, Get("miss" + id) + 1);
        // Retain only recognized atlas terms, never arbitrary typed input.
        var choice =
            correct ? null
                    : items.Values.FirstOrDefault(q => Match(answers[i], q.nav) && q.animal == p.animal &&
                                                       Group(q) == Group(p) && Detail(p) == Detail(q) &&
                                                       (!Atlas(p) || q.region == p.region));
        WriteText("confused" + id, choice?.nav ?? "");
        plan = null;
    }
    string ReviewReason(Part p)
    {
        string id = p.id;
        if (Get("weak" + id) > 0)
        {
            var previous = ReadText("confused" + id, "");
            if (previous != "")
                return "Compare with " + previous;
            if (Get("skip" + id) > 0)
                return "Skipped · name it before looking at the choices";
            return "Missed · rotate and locate the same pin again";
        }
        if (Get("flag" + id) > 0)
            return "Flagged · try again without hints";
        if (Due(p))
            return "Due today · recall the name before choosing";
        if (Get("seen" + id) == 0)
            return "New · study the shape from two angles";
        return "Review in " + (Get("due" + id) - today) + " days";
    }
    string Clue(Part p)
    {
        if (!Detail(p))
            return p.layer switch {
                0 => "Start with the region: " + keys[p.id][3].ToLowerInvariant() +
                     ". Compare the shape of both ends.",
                1 => "Trace the highlighted muscle from one end to the other. Note which bones it passes.",
                4 => "Identify the bones that meet at the marked joint.",
                _ when Atlas(p) =>
                    "Locate the pin relative to the midline. Rotate the model and check its depth.",
                _ when Stomach(p) =>
                    "Rotate the stomach and compare the size and position of the compartments.",
                _ => "Trace the highlighted structure and compare its position with nearby structures."
            };
        return p.nav switch {
            "Fossa supraspinata" => "Find the scapular spine. Look for the depression cranial to it.",
            "Fossa infraspinata" => "Find the scapular spine. Look for the depression caudal to it.",
            "Spina scapulae" => "Follow the raised ridge between the two depressions.",
            "Fossa subscapularis" => "Check the surface facing the ribs.",
            "Processus condylaris" => "Find the projection that forms the jaw joint.",
            "Arcus dorsalis" or "Arcus ventralis" =>
                "Orient the atlas first. Does the pin mark the roof or floor of the canal?",
            _ when p.nav.StartsWith("Corpus ") => "Find the body of the bone, away from its ends.",
            _ when p.nav.StartsWith("Caput ") =>
                "Look at the proximal end. Identify the rounded articular surface.",
            _ =>
                "Orient the " + parts[keys[p.id][0]].nav + ". Is the pin on a projection, depression or edge?"
        };
    }
    string Strategy(Part p)
    {
        if (Get("weak" + p.id) > 0 && Get("miss" + p.id) > 1)
            return "Missed " + Get("miss" + p.id) + " times. " + Clue(p);
        return Clue(p);
    }
    void PersonalPlan()
    {
        var all = Plan();
        int missed = all.Count(NeedsWork), due = all.Count(p => !NeedsWork(p) && Due(p));
        Header();
        Bubble(missed > 0 ? "Start with your missed or flagged pins."
               : due > 0  ? "Time to test your recall!"
                          : "Try naming each pin before reading the choices.");
        Panel(new(421, 234, 730, 457));
        Panel(new(1140, 234, 256, 457));
        Title("My Study Plan", 3, 562, 175, 527);
        for (int i = 0; i < Math.Min(3, all.Count); i++)
        {
            Part p = all[i];
            int y = 292 + i * 125;
            Rect r = new(452, y, 665, 110);
            Box(r, "FFFDF4CC", 29);
            Face(new(469, y + 22, 64, 64), 1, 32);
            T(new(469, y + 19, 64, 64), "›", 39, white);
            T(new(548, y + 6, 541, 32),
              speciesHe[p.animal] + "  ·  " + (Detail(p) ? parts[keys[p.id][0]].nav : groups[Group(p)]), 16,
              green, true);
            T(new(548, y + 36, 548, 37), p.nav, 23, dark, true);
            T(new(548, y + 72, 545, 32), ReviewReason(p), 16, NeedsWork(p) ? "8A3F2B" : green, true);
            if (Hot(r))
            {
                string pair = ReadText("confused" + p.id, "");
                var practice = all.Where(q => q.animal == p.animal && Group(q) == Group(p) &&
                                              Detail(p) == Detail(q) && (!Atlas(p) || p.region == q.region))
                                   .OrderBy(q => q == p          ? 0
                                                 : q.nav == pair ? 1
                                                                 : 2)
                                   .Take(5)
                                   .ToList();
                StartDeck(practice, false);
                return;
            }
        }
        Icon(13, 1216, 258, 90);
        T(new(1151, 340, 230, 72), missed + " to revisit\n" + due + " due today", 21);
        T(new(1155, 411, 224, 91), "After a correct answer, review in 1, 3, then 7 days.", 16);
        if (Btn(1153, 603, 229, 54, "Custom practice", 0, 17))
        {
            Go(2);
            return;
        }
        if (Btn(1153, 526, 229, 58, missed + due > 0 ? "Review now" : "Practice", 1, 20))
            StartDeck(all.Take(missed + due > 0 ? Math.Min(10, missed + due) : 5).ToList(), false);
    }
}
