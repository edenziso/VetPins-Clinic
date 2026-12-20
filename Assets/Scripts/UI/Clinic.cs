using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using R = UnityEngine.Rect;
using V = UnityEngine.Vector2;
public partial class VetPins
{
    string[] tabs = { "Home",         "Learning Lab", "Practice",     "Exam",     "Progress",
                      "Achievements", "Settings",     "Course index", "Practice", "Pin Exam",
                      "Review",       "Summary",      "Study",        "Plan",     "History" };
    int screen, scope, kind, count = 5, index, minutes = 5, known;
    int[] animals = { 0, 2, 3, -1, 1, 4, 5, 6, 7 };
    string[] names = { "Dog", "Horse", "Cattle", "Mixed", "Wild boar", "Cat", "Minipig", "Pig", "Piglet" };
    List<Part> deck = new();
    string[] answers;
    bool[] flags;
    string[] terms;
    int today => (DateTime.Today - new DateTime(2020, 1, 1)).Days;
    int streak => Get("day") >= today - 1 ? Get("streak") : 0;
    bool viewer => screen == 1 || screen == 8 || screen == 9 || screen == 10;
    void Panel(R r, string color = "FFF1DE", int radius = 26)
    {
        if (screen != -1 && r.height > 180 && color != "20392F")
        {
            Tile(r);
            return;
        }
        Box(new(r.x - 2, r.y + 6, r.width + 4, r.height + 2), "59351D48", radius + 2);
        Box(new(r.x - 1, r.y + 2, r.width + 2, r.height + 1), "C58F51", radius + 1);
        Box(r, "FFFBE8", radius);
        r.xMin += 2;
        r.xMax -= 2;
        r.yMin += 2;
        r.yMax -= 2;
        Box(r, color, radius - 2);
        if (color == "FFF1DE")
            Box(new(r.x + 4, r.y + 4, r.width - 8, 70), "FFFFFE40", radius - 4);
    }
    bool Btn(float x, float y, float w, float h, string s, int type = 0, int size = 22)
    {
        R r = new(x, y, w, h);
        if (screen != -1)
        {
            R visual = r;
            if (r.Contains(Event.current.mousePosition))
                visual.y += Input.GetMouseButton(0) ? 2 : -1;
            Face(visual, type, (int)h / 2);
            if (s == "✓  Check Answer")
            {
                Vector2 c = new(x + 43, visual.center.y);
                Ink(c + new Vector2(-12, 0), c + new Vector2(-4, 9), 6, white);
                Ink(c + new Vector2(-4, 9), c + new Vector2(13, -10), 6, white);
                visual.xMin += 54;
                visual.xMax -= 14;
                w = visual.width;
                s = "Check Answer";
            }
            if (type == 3 || type == 1)
                T(new(visual.x, visual.y + 1.5f, w, h), s, size, "102414AA");
            T(visual, s, size, type == 1 || type == 3 ? white : dark);
            return Hot(r);
        }
        Panel(r, new[] { "F7E5CF", "438238", "FFBD37", "24513E" }[type], (int)h / 2);
        Box(new(x + 4, y + 3, w - 8, h * .48f), "FFFFFF25", (int)h / 4);
        T(r, s, size, type == 1 || type == 3 ? white : dark);
        if (r.Contains(Event.current.mousePosition))
            Box(r, "FFFFFF21", (int)h / 2);
        return GUI.Button(r, "", GUIStyle.none);
    }
    void Go(int n, Part entry = null)
    {
        if (n == 0)
            Capture();
        if (n == 3)
        {
            MixedSession(true);
            return;
        }
        browsing = expanded = help = false;
        topic = 0;
        screen = n;
        ResetPointer();
        scroll = V.zero;
        query = "";
        revealed = false;
        GUIUtility.keyboardControl = 0;
        cacheKey = null;
        if (n == 1)
            PickModel(entry ?? parts[ReadText("last", "dog.skeletal.scapula.L")], true);
        if (!viewer)
        {
            cam.enabled = false;
            world.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (accountOpen || requestedPack != null)
            return;
        if (viewer)
        {
            PollPointer();
            if (spin)
                orbit += Time.deltaTime * 32;
            Pose();
            if (screen == 9 && Time.unscaledTime >= end)
                Finish();
        }
        if (Input.GetKeyDown(KeyCode.Escape) && screen != 9)
        {
            if (screen == 15)
                ReturnLibrary();
            else if (expanded)
                expanded = false;
            else
                Go(screen == 0 ? -1 : 0);
        }
    }
    void Clinic()
    {
        if (screen == -1)
        {
            GUI.DrawTexture(new(0, 0, 1440, 810), englishHome);
            if (Btn(557, 644, 326, 78, "Start", 2, 35))
            {
                if (readyToSync)
                    Go(0);
                else
                    OpenAccount();
            }
            return;
        }
        if (screen == 0)
        {
            MainMenu();
            return;
        }
        if (screen == 15)
        {
            LibraryPage();
            return;
        }
        if (screen == 12)
        {
            Topics();
            return;
        }
        if (screen == 4)
        {
            ProgressPage();
            return;
        }
        if (screen == 5)
        {
            Achievements();
            return;
        }
        if (screen == 6)
        {
            SettingsPage();
            return;
        }
        if (screen == 13)
        {
            StudyPlan();
            return;
        }
        if (viewer)
        {
            Viewer();
            return;
        }
        int before = screen;
        Header();
        if (screen != before)
            return;
        if (screen == 11)
        {
            Summary();
            return;
        }
        Panel(new(396, 164, 900, 526));
        Title(tabs[screen], screen == 3 ? 2 : screen == 2 ? 1 : 14, 610, 121, 472);
        if (screen == 2)
            Setup();
        else if (screen == 7)
            Index();
        else if (screen == 14)
            History();
    }
    void Setup()
    {
        const bool timed = false;
        for (int i = 0; i < 6; i++)
            if (Btn(443 + i * 135, 204, 129, 48, new[] {
                    "Landmarks", "Bones", "Muscles", "Joints", "Neurovascular", "Digestive"
                }[i], mode == i ? 1 : 0, 18))
            {
                mode = i;
                landmarks = i == 0;
                if (i >= 2)
                {
                    scope = 3;
                    if (kind == 1)
                        kind = 0;
                }
            }
        var scopes =
            Enumerable.Range(0, animals.Length)
                .Where(j => j != 3 && items.Values.Any(p => MatchesTopic(p) && p.animal == animals[j]))
                .ToList();
        if (scopes.Count > 1)
            scopes.Add(3);
        if (!scopes.Contains(scope))
            scope = scopes[0];
        int width = 800 / scopes.Count;
        for (int i = 0; i < scopes.Count; i++)
            if (Btn(448 + i * width, 271, width - 10, 48, names[scopes[i]], scope == scopes[i] ? 1 : 0, 19))
                scope = scopes[i];
        for (int i = 0; i < 3; i++)
            if ((mode < 2 || i != 1) && Btn(453 + i * 264, 340, 250, 48, new[] {
                    "Random", "Custom", "Smart review"
                }[i], kind == i ? 1 : 0))
                kind = i;
        T(new(445, 405, 180, 48), "Questions");
        for (int i = 0; i < 3; i++)
            if (Btn(640 + i * 201, 405, 184, 48, (5 << i).ToString(), count == (5 << i) ? 1 : 0))
                count = 5 << i;
        if (!timed)
            T(new(453, 468, 777, 48), "Multiple choice   •   Feedback after each answer", 20, green);
        if (mode >= 2 && kind == 1)
            kind = 0;
        if (kind == 1)
            for (int i = 0; i < 4; i++)
                if (Btn(652 + i * 150, 534, 145, 44, new[] { "Forelimb", "Hindlimb", "Trunk", "Skull" }[i],
                        zone == i ? 1 : 0, 18))
                    zone = i;
        if (kind == 1)
            T(new(438, 534, 222, 44), "Filter by region", 19);
        else
            T(new(446, 531, 800, 48),
              kind == 2 ? "Due and difficult specimens appear first."
                        : "Independent study   •   Pending faculty review",
              20);
        int n = Pool().Count();
        if (n > 0 && Btn(600, 598, 492, 62, "Start   •   " + Math.Min(count, n) + " questions", 1, 26))
            Begin(timed);
        if (n == 0)
            T(new(500, 599, 690, 56), "No matching scans. Change the filter.");
    }
    int zone;
    bool MatchesTopic(Part p) => mode >= 2 ? Group(p) == mode - 1 : Group(p) == 0 && Detail(p) == (mode == 0);
    IEnumerable<Part> Pool() =>
        items.Values
            .Where(p => MatchesTopic(p) && (scope == 3 || p.animal == animals[scope]) &&
                        (kind != 1 ||
                         keys[p.id][3] == new[] { "FORELIMB", "HINDLIMB", "TRUNK", "SKULL" }[zone]))
            .GroupBy(p => p.animal == 5 ? p.nav : p.id)
            .Select(g => g.First());
    void Begin(bool timed)
    {
        var pool = Pool()
                       .Where(p => !PendingIdentification.Contains(p.id))
                       .OrderBy(p => UnityEngine.Random.value)
                       .ToList();
        if (kind == 2)
            pool = Rank(pool).ToList();
        else if (scope == 3)
            pool = pool.GroupBy(p => p.animal)
                       .SelectMany(g => g.Select((p, i) => (p, i)))
                       .OrderBy(t => t.i)
                       .Select(t => t.p)
                       .ToList();
        StartDeck(pool.Take(count).ToList(), timed);
    }
    void DrawPin(R r, float side)
    {
        if (marks.TryGetValue(selected.id, out var mark))
        {
            var pin = cam.WorldToViewportPoint(selected.obj.transform.TransformPoint(mark));
            V pt = r.center + new V(pin.x - .5f, .5f - pin.y) * side;
            if (r.Contains(pt) && Physics.Raycast(cam.ViewportPointToRay(pin), out var face, 60) &&
                face.collider.gameObject == selected.obj &&
                Mathf.Abs(cam.WorldToViewportPoint(face.point).z - pin.z) < .015f * ViewUnit)
            {
                float dir = pt.y < r.y + 66 ? -1 : 1;
                float angle = pt.x > r.xMax - 55 ? -22 : 22;
                var m = GUI.matrix;
                GUI.matrix = m * Matrix4x4.TRS(pt, Quaternion.Euler(0, 0, angle), Vector3.one) *
                             Matrix4x4.Translate(-pt);
                Box(new(pt.x - 2, pt.y - (dir > 0 ? 58 : 0), 4, 58), "615044", 2);
                Box(new(pt.x - 1, pt.y - (dir > 0 ? 58 : 0), 2, 58), "FFF5DA", 1);
                GUI.matrix = m;
                Vector2 head =
                    pt +
                    new V(Mathf.Sin(angle * Mathf.Deg2Rad), -Mathf.Cos(angle * Mathf.Deg2Rad)) * 58 * dir;
                Box(new(pt.x - 4, pt.y - 4, 8, 8), "A92719", 4);
                Box(new(head.x - 14, head.y - 14, 28, 28), "890707", 14);
                Box(new(head.x - 13, head.y - 14, 26, 24), "E62315", 12);
                Box(new(head.x - 8, head.y - 11, 10, 7), "FFDED0", 4);
            }
        }
    }
    void Viewer()
    {
        bool lab = screen == 1, timed = screen == 9;
        int old = screen;
        bool practice = screen == 8;
        if (practice && revealed)
        {
            FeedbackPage();
            return;
        }
        if (!expanded)
        {
            Header();
            if (screen != old)
                return;
            if (!lab)
            {
                Title((timed      ? "Exam"
                       : practice ? "Pin Test"
                                  : "Review") +
                          " – " +
                          (question.layer > 0 ? groups[Group(question)]
                           : Detail(question) ? "Landmarks"
                                              : "Bone Identification"),
                      1, 298, 121, 496);
                Face(new(818, 126, 402, 47), 0, 25);
                Face(new(1250, 126, 159, 47), 0, 25);
                T(new(826, 129, 173, 38), "Question " + (index + 1) + " of " + deck.Count, 19);
                for (int k = 0; k < deck.Count; k++)
                {
                    float w = 190f / deck.Count;
                    if (screen == 10 && k == index)
                        Box(new(999 + w * k, 139, w + 3, 25), dark, 5);
                    Box(new(1001 + w * k, 143, w - 1, 17),
                        screen == 10 ? (Right(k)                                ? "62A341"
                                        : string.IsNullOrWhiteSpace(answers[k]) ? "DED1BE"
                                                                                : "C76345")
                        : k <= index ? "62A341"
                                     : "D7CDBE",
                        5);
                    if (screen == 10 && Hot(new(1001 + w * k, 132, w, 35)))
                        Show(k);
                }
                if (screen == 10)
                    T(new(1250, 126, 159, 47), known + " / " + deck.Count, 22);
                else
                {
                    Box(new(1269, 136, 29, 29), dark, 15);
                    Box(new(1272, 139, 23, 23), white, 12);
                    Box(new(1278, 131, 11, 4), dark, 2);
                    Box(new(1282, 141, 3, 11), dark, 1);
                    Box(new(1282, 150, 7, 3), dark, 1);
                    T(new(1300, 129, 97, 38),
                      TimeSpan
                          .FromSeconds(
                              Math.Max(0, timed ? end - Time.unscaledTime : Time.unscaledTime - elapsedStart))
                          .ToString(@"mm\:ss"),
                      23);
                }
            }
            if (lab)
            {
                Panel(new(352, 162, 698, 464), "FFEDDA", 32);
                Box(new(360, 169, 682, 450), "1D392F", 30);
            }
            else
            {
                Panel(new(384, 185, 613, 519), "FFEDDA", 31);
                Box(new(396, 194, 594, 397), "20392F", 26);
            }
            Speech(lab, timed);
            if (!lab)
                T(new(148, 180, 220, 29), speciesHe[animal], 16, green);
        }
        else
            GUI.DrawTexture(new(0, 0, 1440, 810), art[0]);
        R r = lab ? new(373, 175, 655, 436) : new(401, 197, 582, 390);
        if (expanded)
        {
            Panel(new(145, 115, 1150, 680), "20392F");
            r = new(260, 128, 920, 645);
        }
        if (HandleModel(r) && lab && !isolate && layer == 0)
        {
            Physics.SyncTransforms();
            V d = (Event.current.mousePosition - r.center) / (r.height * 1.25f);
            if (Physics.Raycast(cam.ViewportPointToRay(new(.5f + d.x, .5f - d.y, 0)), out var h, 60) &&
                hits.TryGetValue(h.collider.gameObject, out var p))
            {
                if (lab && !isolate)
                    PickModel(p, false, false);
            }
        }
        float side = r.height * 1.25f;
        GUI.BeginGroup(r);
        GUI.DrawTexture(new((r.width - side) * .5f, (r.height - side) * .5f, side, side), rt);
        GUI.EndGroup();
        if (!lab)
            DrawPin(r, side);
        if (expanded)
        {
            if (Btn(1181, 137, 95, 53, "Close", 3))
                expanded = false;
            return;
        }
        if (lab)
        {
            Face(new(341, 151, 363, 74), 3, 37);
            Paw(380, 191);
            T(new(408, 151, 248, 73), selected.nav + " (" + speciesHe[animal] + ")", 24, white);
            T(new(654, 153, 40, 68), "›", 29, white);
            if (Hot(new(341, 151, 363, 74)))
                browsing = !browsing;
        }
        int tx = lab ? 384 : 411, ty = lab ? 421 : 408;
        if (Tool(lab ? 973 : 933, lab ? 181 : 209, ""))
            expanded = true;
        if (Tool(tx, ty, "+"))
            Wheel(1);
        if (Tool(tx, ty + 44, "−"))
            Wheel(-1);
        if (Tool(tx, ty + 88, "2×"))
            mag = 2;
        if (Tool(tx, ty + 132, lab ? "Fit" : "Pin"))
        {
            if (lab)
                PickModel(selected, isolate);
            else
                Show(index);
        }
        TurnArrows(new(703, lab ? 578 : 555));
        if (Btn(652, lab ? 557 : 534, 102, 42, spin ? "Stop" : "360°", 3, 21))
            spin = !spin;
        if (!lab)
        {
            ViewArrow(428, 357, -1);
            ViewArrow(962, 357, 1);
            if (Hot(new(402, 328, 51, 58)))
                RotateDrag(new V(-70, 0));
            if (Hot(new(936, 328, 51, 58)))
                RotateDrag(new V(70, 0));
        }
        Views();
        if (lab)
        {
            if (browsing)
            {
                if (Btn(1259, 105, 151, 49, "Index", 0, 19))
                {
                    Go(7);
                    return;
                }
                if (layer == 0 && animal != 1 && animal != 5 &&
                    Btn(1090, 652, 309, 61, isolate ? "Show assembly" : "Isolate bone", 3, 20))
                {
                    PickModel(selected, !isolate);
                    browsing = false;
                }
            }
            LabSide();
            return;
        }
        Panel(new(1005, 190, 422, 513));
        if (screen == 10)
        {
            ReviewPage();
            return;
        }
        if (!practice)
        {
            if (timed)
            {
                Panel(new(436, 719, 952, 66));
                T(new(436, 719, 952, 66),
                  "Rotate and zoom to inspect the pin. Answers are graded after submission.", 23);
            }
        }
        if (timed)
        {
            T(new(1021, 227, 369, 60), "Your answer", 28);
            answers[index] = Field(new(1021, 300, 369, 64), answers[index] ?? "");
            if (Btn(1021, 389, 369, 51, flags[index] ? "Remove flag" : "Flag for review",
                    flags[index] ? 2 : 0))
                flags[index] = !flags[index];
            if (index > 0 && Btn(1021, 464, 178, 48, "Back"))
                Show(index - 1);
            if (index + 1 < deck.Count && Btn(1211, 464, 179, 48, "Next", 1))
                Show(index + 1);
            T(new(1021, 530, 369, 46), answers.Count(string.IsNullOrWhiteSpace) + " unanswered", 20);
            if (Btn(1021, 594, 369, 60, revealed ? "Confirm submission" : "Submit exam", 3))
            {
                if (revealed)
                    Finish();
                else
                    revealed = true;
            }
        }
        else
            AnswerCard();
    }
    void Index()
    {
        terms ??= Rows("Osteologia").Where(t => !t.Contains("(fe")).ToArray();
        T(new(440, 212, 240, 51), "Search Latin");
        query = Field(new(684, 212, 555, 51), query);
        var rows = terms.Where(t => t.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        inList = true;
        scroll = GUI.BeginScrollView(new(422, 281, 850, 325), scroll, new(0, 0, 810, rows.Count * 57));
        for (int i = 0; i < rows.Count; i++)
        {
            var t = rows[i].Split('|');
            if (i % 2 == 0)
                Box(new(0, i * 57, 810, 55), "F6E3C8");
            T(new(4, i * 57, 477, 55), t[0], 19);
            T(new(486, i * 57, 315, 55), t[1] + "   /   p. " + t[3], 16);
        }
        GUI.EndScrollView();
        inList = false;
        if (Btn(466, 619, 379, 49, "Veterinary Library", 3))
            OpenLibrary();
        if (Btn(864, 619, 360, 49, "Learning Lab", 1))
            Go(1);
    }
}
