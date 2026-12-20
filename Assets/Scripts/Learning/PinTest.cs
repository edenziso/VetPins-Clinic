using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
public partial class VetPins
{
    Dictionary<string, string[]> keys = new();
    Dictionary<string, Vector3> marks = new();
    string[][] options;
    bool scored, landmarks = true;
    float chooseUntil;
    Dictionary<string, Part> items = new();
    bool Detail(Part p) => keys[p.id].Length >= 9;
    Part question => deck[index];
    void LoadKeys()
    {
        englishHome = Resources.Load<Texture2D>("HomeEN");
        screen = -1;
        scope = 3;
        foreach (string row in Rows("Bank"))
        {
            var r = row.Trim().Split('|');
            if (parts.TryGetValue(r[0], out var p) && p.nav == r[1] && p.fidelity == "scan")
            {
                keys.Add(p.id, r);
                items.Add(p.id, p);
            }
        }
        LoadUI();
        LoadSystems();
        foreach (string row in Rows("Landmarks"))
        {
            var r = row.Trim().Split('|');
            var bone = parts[r[0]];
            string id = bone.id + "#" + r[1];
            keys.Add(id, r);
            items.Add(id, new Part { id = id, nav = r[1], animal = bone.animal, family = bone.family,
                                     region = bone.region });
        }
        LoadAnswerNames(items.Values);
        // Keep uncertain models available for study, never as targets or distractors.
        foreach (string id in PendingIdentification)
            items.Remove(id);
    }
    bool Right(int i) => Match(answers[i], deck[i].nav);
    void StartDeck(List<Part> items, bool timed, Attempt resume = null)
    {
        if (resume == null)
            items = items.Where(p => this.items.ContainsKey(p.id)).ToList();
        if (items.Count == 0)
            return;
        exam = timed;
        marks.Clear();
        deck = items;
        known = 0;
        scored = false;
        answers = new string[deck.Count];
        flags = new bool[deck.Count];
        options =
            deck.Select(p => this.items.Values
                                 .Where(q => (!Atlas(p) && p.region != "vagus" ||
                                              q.animal == p.animal && q.region == p.region) &&
                                             Group(q) == Group(p) && Detail(q) == Detail(p) &&
                                             q.nav != p.nav &&
                                             !acceptedNames[canonical[p.nav]].Contains(canonical[q.nav]))
                                 .OrderBy(q => q.animal == p.animal && q.region == p.region ? -1
                                               : q.animal == p.animal                       ? 0
                                               : q.family == p.family                       ? 1
                                                                                            : 2)
                                 .ThenBy(q => UnityEngine.Random.value)
                                 .Select(q => q.nav)
                                 .Distinct()
                                 .Take(3)
                                 .Append(p.nav)
                                 .OrderBy(
                                     _ => UnityEngine.Random.value)
                                 .ToArray())
                .ToArray();
        paused = null;
        restoreFeedback = false;
        if (resume != null)
        {
            answers = resume.answers;
            flags = resume.flags;
            known = resume.known;
            options = resume.choices.Select(row => row.Split('|')).ToArray();
            restoreFeedback = resume.feedback;
        }
        elapsedStart = Time.unscaledTime - (resume?.elapsed ?? 0);
        Go(timed ? 9 : 8);
        end = Time.unscaledTime + (resume?.remaining ?? 60 * minutes);
        Show(resume?.index ?? 0);
        Capture();
    }
    void Show(int i)
    {
        chooseUntil = 0;
        help = false;
        index = i;
        revealed = false;
        var row = keys[question.id];
        if (Fetch(parts[row[0]], () => Show(i)))
            return;
        PickModel(parts[row[0]], true);
        if (restoreFeedback)
        {
            revealed = true;
            restoreFeedback = false;
        }
        if (facts.ContainsKey(question.id))
        {
            SystemPin();
            return;
        }
        if (Detail(question))
        {
            orbit = int.Parse(row[7]);
            tilt = 0;
            mag = 1.04f;
            Pose();
            Physics.SyncTransforms();
            int tri = int.Parse(row[9]) * 3;
            var faces = selected.mesh.triangles;
            var verts = selected.mesh.vertices;
            Vector3 point = Vector3.zero;
            for (int v = 0; v < 3; v++)
                point += verts[faces[tri + v]] *
                         float.Parse(row[10 + v], System.Globalization.CultureInfo.InvariantCulture);
            marks[selected.id] = point;
            Debug.Log("Fixed landmark " + question.id + " triangle " + row[9]);
            FrameBone();
            return;
        }
        // Sample the visible target mesh, then add only neighbours that leave the pin exposed.
        Physics.SyncTransforms();
        RaycastHit hit = default;
        float best = float.MaxValue;
        for (int y = -16; y <= 16; y++)
            for (int x = -16; x <= 16; x++)
            {
                int d = x * x + y * y;
                if (d >= best)
                    continue;
                if (Physics.Raycast(cam.ViewportPointToRay(new(.5f + x / 34f, .5f + y / 34f, 0)), out var h,
                                    50) &&
                    h.collider.gameObject == selected.obj)
                {
                    best = d;
                    hit = h;
                }
            }
        if (hit.collider == null)
            throw new InvalidOperationException(selected.id);
        marks[selected.id] = selected.obj.transform.InverseTransformPoint(hit.point);
        mag = .93f;
        Pose();
        var ray = cam.ViewportPointToRay(cam.WorldToViewportPoint(hit.point));
        foreach (var q in active.Where(q => q != selected && keys.ContainsKey(q.id) &&
                                            keys[q.id][3] == keys[selected.id][3]))
        {
            q.obj.SetActive(true);
            q.renderer.sharedMaterial = shades[0];
            Physics.SyncTransforms();
            if (q.obj.GetComponent<MeshCollider>().Raycast(ray, out var block, 60) &&
                block.distance < Vector3.Distance(ray.origin, hit.point) + .01f * ViewUnit)
                q.obj.SetActive(false);
        }
        Debug.Log("Anchor " + selected.id + " triangle " + hit.triangleIndex + " local " +
                  marks[selected.id].ToString("F6"));
    }
    void Record(int i)
    {
        string id = deck[i].id;
        bool yes = Right(i);
        Remember(i, yes);
        if (yes)
            known++;
        Save("chain", yes ? Get("chain") + 1 : 0);
        Save("best", Math.Max(Get("best"), Get("chain")));
        Save("weak" + id, yes ? 0 : 1);
        int run = yes ? Math.Min(3, Get("run" + id) + 1) : 0;
        Save("run" + id, run);
        Save("due" + id, flags[i] ? today : today + new[] { 0, 1, 3, 7 }[run]);
        Save("seen" + id, Get("seen" + id) + 1);
        Save("xp", xp + (yes ? 5 : 1));
        if (Get("day") != today)
        {
            Save("streak", streak + 1);
            Save("day", today);
        }
        PlayerPrefs.Save();
    }
    void Finish()
    {
        if (scored)
            return;
        if (screen == 9)
            for (int i = 0; i < deck.Count; i++)
                Record(i);
        scored = true;
        paused = null;
        dirty = true;
        Save("duration", (int)(Time.unscaledTime - elapsedStart));
        if (screen == 9 && known * 10 >= deck.Count * 7)
            Save("passed", Get("passed") + 1);
        Save("sessions", Get("sessions") + 1);
        WriteText("history" + Get("sessions") % 5, DateTime.Now.ToString("dd MMM HH:mm") + "    •    " +
                                                       (screen == 9 ? "Exam" : "Practice") + "    •    " +
                                                       known + " / " + deck.Count);
        Save("total", deck.Count);
        Save("correct", known);
        PlayerPrefs.Save();
        Go(11);
    }
    void AnswerCard()
    {
        if (screen == 8 && !revealed)
        {
            Icon(1, 1031, 210, 67);
            T(new(1106, 207, 294, 79), Prompt(), 25, dark, true);
            Box(new(1033, 292, 357, 2), "D5BDA5");
            for (int i = 0; i < options[index].Length; i++)
            {
                var option = options[index][i];
                if (Choice(i, option, answers[index] == option))
                    answers[index] = option;
            }
            if (question.region == "vagus")
                T(new(1040, 473, 348, 96), "SPARC 287  •  Pig 1\nMicro-CT segment of the left vagus", 19,
                  green);
            if (question.region == "tissue-map")
                T(new(1040, 473, 348, 96), "Virginia Tech • TNL70\nMRI tissue maps at 50% probability", 19,
                  green);
            Face(new(1116, 719, 282, 67), 4, 33);
            T(new(1116, 719, 282, 67), "Next Question   ›", 25, "77796C");
            if (Time.unscaledTime < chooseUntil && answers[index] == null)
                T(new(1024, 585, 382, 85), "Choose an answer first.", 21, red);
            else if (help)
                T(new(1024, 585, 382, 85), Clue(question), 18);
            if (Get("noHints") == 1)
            {
                Face(new(421, 725, 168, 56), 4, 28);
                T(new(421, 725, 168, 56), "Hints off", 20, green);
            }
            else if (ActionCard(new(421, 725, 168, 56), 15, help ? "Hide" : "Hint", help ? 1 : 0, 22))
                help = !help;
            if (Btn(610, 725, 152, 56, "››  Skip", 0, 24))
            {
                answers[index] = null;
                Record(index);
                if (index + 1 == deck.Count)
                    Finish();
                else
                    Show(index + 1);
                return;
            }
            if (answers[index] == null)
            {
                if (Btn(778, 718, 320, 69, "✓  Check Answer", 1, 29))
                    chooseUntil = Time.unscaledTime + 2;
            }
            else if (Btn(778, 718, 320, 69, "✓  Check Answer", 1, 29))
            {
                Record(index);
                Show(index);
                revealed = true;
                spin = false;
                if (!muted)
                    source.PlayOneShot(Right(index) ? good : bad);
            }
            return;
        }
    }
    void Summary()
    {
        int total = deck.Count, wrong = total - known;
        var groups = Enumerable.Range(0, total).GroupBy(i => deck[i].animal).ToArray();
        Sprite(brand, new(210, 139, 230, 224), 615, 586, 608, 581);
        T(new(237, 165, 174, 119),
          wrong == 0           ? "Perfect score!"
          : known * 2 >= total ? "Nice work! Keep going."
                               : "Let’s review together.",
          21);
        Guide();
        Panel(new(412, 222, 974, 373));
        Title(exam ? "Exam Results" : "Practice Results", 14, 609, 170, 568);
        Box(new(461, 278, 260, 260), "D9CBB4", 130);
        for (int i = 0; i < 360f * known / total; i++)
        {
            float a = i * Mathf.Deg2Rad;
            Box(new(578 + 117 * Mathf.Sin(a), 395 - 117 * Mathf.Cos(a), 26, 26), "5AAB28", 13);
        }
        Box(new(486, 303, 210, 210), white, 105);
        T(new(487, 346, 208, 80), Math.Round(100f * known / total) + "%", 53);
        T(new(487, 426, 208, 49), known + " / " + total, 26);
        int row = 245 / Math.Max(3, groups.Length), y = 272;
        foreach (var g in groups)
        {
            int n = g.Count(), k = g.Count(Right);
            Face(new(752, y, 598, row - 10), 0, (row - 10) / 2);
            T(new(779, y, 191, row - 10), speciesHe[g.Key], 24, dark, true);
            Box(new(962, y + row / 2 - 13, 213, 16), "D9CBB4", 8);
            if (k > 0)
                Box(new(962, y + row / 2 - 13, 213f * k / n, 16), "60A934", 8);
            T(new(1180, y, 155, row - 10), k + " / " + n, 25);
            y += row;
        }
        T(new(735, 519, 620, 51),
          answers.Count(string.IsNullOrWhiteSpace) + " unanswered     •     " + flags.Count(b => b) +
              " flagged",
          20);
        var focus = deck.Where((p, i) => !Right(i) || flags[i])
                        .OrderByDescending(p => Get("miss" + p.id))
                        .FirstOrDefault();
        if (Btn(422, 728, 963, 59,
                focus == null
                    ? "Open study plan  ›"
                    : "Study plan  ·  Review " + speciesHe[focus.animal] + "  ·  " + focus.nav + "  ›",
                3, 21))
        {
            Go(13);
            return;
        }
        if (ActionCard(new(415, 624, wrong > 0 ? 316 : 462, 84), 0, "Review answers", 0, 22))
        {
            Go(10);
            Show(0);
            return;
        }
        if (wrong > 0 && ActionCard(new(747, 624, 324, 84), 1, "Retry mistakes", 1, 22))
        {
            StartDeck(deck.Where((p, i) => !Right(i)).ToList(), false);
            return;
        }
        if (ActionCard(new(wrong > 0 ? 1088 : 906, 624, wrong > 0 ? 298 : 480, 84), 2, "New exam", 0, 23))
            Go(3);
    }
    void Check(bool pass)
    {
        if (!pass)
            Debug.LogError("AUDIT FAILURE " + selected?.id);
    }
    IEnumerator Audit(string dir)
    {
        Check(Match(" FeMur ", "Os femoris") && Match("os  FEMORIS", "Os femoris") && !Match(null, "Atlas") &&
              !Match("Axis", "Atlas"));
        yield return new WaitForSeconds(1f);
        foreach (int n in new[] { -1, 0,  13, 1,  2,  3,  8,  9,  11, 10, 4,  5,  6,  7,  12, 15, 16, 18,
                                  17, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35,
                                  36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52 })
        {
            if (n >= 51)
            {
                var p =
                    parts[n == 51 ? "horse.visceral.optical-pathways" : "horse.visceral.anterior-commissure"];
                if (n == 51)
                {
                    Go(1);
                    PickModel(p, true);
                }
                else
                    StartDeck(new List<Part> { p }, false);
            }
            else if (n >= 47)
            {
                var p = parts[new[] {
                    "horse.visceral.cornell-optic-pathway", "piglet.visceral.illinois-cerebellum",
                        "horse.visceral.cornell-thalamus", "piglet.visceral.illinois-pons"
                }[n - 47]];
                if (n < 49)
                {
                    Go(1);
                    PickModel(p, true);
                }
                else
                    StartDeck(new List<Part> { p }, false);
            }
            else if (n >= 41)
            {
                var p = parts[new[] {
                    "swine.visceral.pulmonary", "horse.visceral.hippocampus", "mini.visceral.WM",
                        "swine.visceral.pulmonary", "horse.visceral.thalamus", "mini.visceral.GM"
                }[n - 41]];
                if (n <= 43)
                {
                    Go(1);
                    PickModel(p, true);
                }
                else
                    StartDeck(new List<Part> { p }, false);
            }
            else if (n >= 30)
            {
                var p = parts[new[] {
                    "cow.visceral.rumen", "horse.visceral.heart", "cat.visceral.brain.cerebellum",
                        "mini.skeletal.C6.Female", "cow.joint.stifle", "horse.visceral.large-colon",
                        "mini.skeletal.L5.Male", "cow.visceral.omasum", "cow.visceral.reticulum",
                        "cow.visceral.rumen", "cow.visceral.abomasum"
                }[n - 30]];
                if (n <= 33)
                {
                    Go(1);
                    PickModel(p, true);
                }
                else
                    StartDeck(new List<Part> { p }, false);
            }
            else if (n >= 20)
            {
                var p = parts[new[] {
                    "dog.muscular.biceps-femoris.L", "dog.joint.hip", "dog.visceral.heart",
                        "swine.visceral.laryngeal", "dog.muscular.gluteus-medius.L", "dog.joint.elbow",
                        "dog.visceral.aorta", "swine.visceral.laryngeal", "dog.muscular.biceps-femoris.L",
                        "dog.visceral.heart"
                }[n - 20]];
                if (n < 24 || n >= 28)
                {
                    Go(1);
                    PickModel(p, n < 24);
                }
                else
                    StartDeck(new List<Part> { p }, false);
            }
            else if (n == 8)
                StartDeck(items.Values.Where(p => Detail(p)).Take(5).ToList(), false);
            else if (n == 9)
                Begin(true);
            else if (n == 11)
            {
                answers[0] = deck[0].nav;
                answers[1] = "wrong";
                Finish();
                Check(known == 1);
            }
            else if (n == 10)
            {
                Go(10);
                Show(0);
            }
            else if (n == 15)
                Go(13);
            else if (n == 16)
            {
                StartDeck(items.Values.Where(Detail).Take(5).ToList(), false);
                answers[0] = question.nav;
                revealed = true;
            }
            else if (n == 18)
            {
                StartDeck(items.Values.Where(Detail).OrderByDescending(p => p.nav.Length).Take(5).ToList(),
                          false);
                answers[0] = "Processus condylaris";
                Check(!Right(0));
                revealed = true;
            }
            else if (n == 17)
                Go(14);
            else if (n == 19)
            {
                Go(12);
                OpenLibrary();
            }
            else if (n == 13)
                Go(12);
            else if (n == 12)
            {
                Go(1);
                PickModel(parts["pig.skeletal.calcaneus"], true);
            }
            else
                Go(n);
            yield return new WaitForSeconds(.28f);
            ScreenCapture.CaptureScreenshot(dir + "/" + n + ".png");
            yield return new WaitForSeconds(.18f);
            if (viewer && n != 16 && n != 18)
            {
                var p = inputRect.center;
                float old = mag;
                Press(p, 0);
                MovePointer(p + new Vector2(110, 80));
                ReleasePointer();
                Wheel(1);
                Check(Quaternion.Angle(manual, Quaternion.identity) > 20 && mag > old);
                Wheel(-1);
                Check(Math.Abs(mag - old) < .001f);
            }
        }
        yield return Walkthrough();
        StartDeck(items.Values.ToList(), true);
        for (int i = 0; i < deck.Count; i++)
        {
            Show(i);
            Physics.SyncTransforms();
            Check(marks.ContainsKey(selected.id));
            var pos = selected.obj.transform.TransformPoint(marks[selected.id]);
            Check(Physics.Raycast(cam.ViewportPointToRay(cam.WorldToViewportPoint(pos)), out var hit, 60) &&
                  hit.collider.gameObject == selected.obj && Vector3.Distance(hit.point, pos) < .015f * ViewUnit);
            if (Detail(question))
            {
                var fixedPoint = marks[selected.id];
                int tri = int.Parse(keys[question.id][9]);
                Check(hit.triangleIndex == tri);
                RotateDrag(new Vector2(-106, 194));
                Pose();
                Check((selected.obj.transform.InverseTransformPoint(
                           selected.obj.transform.TransformPoint(fixedPoint)) -
                       fixedPoint)
                          .magnitude < .00001f);
            }
            if (facts.ContainsKey(question.id))
            {
                var local = marks[selected.id];
                RotateDrag(new Vector2(57, -88));
                Pose();
                Physics.SyncTransforms();
                var moved = selected.obj.transform.TransformPoint(local);
                Check(Vector3.Distance(selected.obj.transform.InverseTransformPoint(moved), local) < .00001f);
            }
            Check(options[i].Distinct().Count() ==
                      (question.region == "tissue-map" || question.region == "vagus" ? 2 : 4) &&
                  options[i].Count(t => Match(t, question.nav)) == 1);
            answers[i] = question.nav;
        }
        Finish();
        Check(known == items.Count);
        Debug.Log("Audited " + known + " specimens");
        Application.Quit();
    }
}
