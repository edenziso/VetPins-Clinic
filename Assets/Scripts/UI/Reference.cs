using UnityEngine;
using System;
using System.Linq;
using R = UnityEngine.Rect;
public partial class VetPins
{
    int topic, settingsTab;
    bool help, expanded;
    float elapsedStart;
    string[] subjects = { "Bones", "Muscles", "Joints", "Nerves & Vessels" };
    string[] fields = { "Osteology", "Myology", "Arthrology", "Neurovascular" };
    Texture2D icons;
    Texture2D[] tones = new Texture2D[5];
    void LoadUI()
    {
        brand = Resources.Load<Texture2D>("Brand");
        pills = Resources.Load<Texture2D>("Pills");
        LoadGuides();
        roomplate = Resources.Load<Texture2D>("roomplate");
        props = Resources.Load<Texture2D>("props");
        icons = Resources.Load<Texture2D>("Icons");
        string[] lightEnd = { "FFFDF3", "81C956", "FFFF9E", "50785C", "EDEAE2" },
                 baseEnd = { "FFE2BE", "27712B", "FFB524", "103D30", "CAC6BC" };
        for (int j = 0; j < 5; j++)
        {
            Texture2D t = new(1, 256, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            for (int i = 0; i < 256; i++)
            {
                float u = i / 255f;
                var c = Color.Lerp(C(baseEnd[j]), C(lightEnd[j]), u * u * .72f + .28f * u);
                t.SetPixel(0, i, Color.Lerp(c, Color.white, Mathf.Pow(u, 10) * .28f));
            }
            t.Apply(false, true);
            tones[j] = t;
        }
    }
    void Icon(int id, float x, float y, float w)
    {
        GUI.DrawTextureWithTexCoords(new(x, y, w, w), icons,
                                     new(id % 4 * .25f + .004f, .75f - id / 4 * .25f + .004f, .242f, .242f));
    }
    void Face(R r, int tone, int radius)
    {
        if (r.height > 200)
        {
            Tile(r);
            return;
        }
        if ((screen == 8 || screen == 10) && r.y > 600 && r.width > 140 && tone != 3)
        {
            Box(new(r.x - 2, r.y + 6, r.width + 4, r.height + 3), "40210E49", radius + 2);
            Box(new(r.x - 2, r.y - 2, r.width + 4, r.height + 6), tone == 4 ? "AFAC98" : "315A32",
                radius + 2);
            Box(r, "FFFFFB", radius);
            GUI.DrawTexture(new(r.x + 3, r.y + 3, r.width - 6, r.height - 6), tones[tone],
                            ScaleMode.StretchToFill, true, 0, Color.white, 0, radius - 3);
            return;
        }
        if (tone != 4 && r.width > r.height * 1.38f)
        {
            Pill(r, tone);
            return;
        }
        Box(new(r.x - 2, r.y + 6, r.width + 4, r.height + 2), "47291240", radius + 2);
        Box(new(r.x - 1, r.y + 3, r.width + 2, r.height + 1), tone == 1 || tone == 3 ? "1F412B" : "B58149",
            radius + 1);
        Box(r, "FFFDF2", radius);
        GUI.DrawTexture(new(r.x + 2, r.y + 2, r.width - 4, r.height - 4), tones[tone],
                        ScaleMode.StretchToFill, true, 0, Color.white, 0, radius - 2);
    }
    bool Hot(R r)
    {
        if (r.Contains(Event.current.mousePosition))
            Box(r, Input.GetMouseButton(0) ? "32231422" : "FFFFFF29", (int)Math.Min(30, r.height / 2));
        if (tapPending && Event.current.type == EventType.Repaint && r.Contains(testPoint))
        {
            tapPending = false;
            return true;
        }
        return GUI.Button(r, "", GUIStyle.none);
    }
    bool ActionCard(R r, int id, string label, int tone = 0, int size = 24)
    {
        bool over = r.Contains(Event.current.mousePosition);
        float d = over ? (Input.GetMouseButton(0) ? 3 : -2) : 0;
        R b = r;
        b.y += d;
        Face(b, tone, (int)b.height / 2);
        float w = b.height * (screen == 0 ? .90f : .72f);
        Icon(id, b.x + b.height * (screen == 0 ? .41f : .21f), b.center.y - w / 2, w);
        R caption = screen == 0 ? new(b.x + w + 35, b.y, b.width - w - 61, b.height)
                                : new(b.x + w + 22, b.y, b.width - w - 37, b.height);
        T(new(caption.x, caption.y + 2, caption.width, caption.height), label, size,
          tone == 3 ? "00000066" : "FFFFFFCE");
        T(caption, label, size, tone == 3 || tone == 1 ? white : "11251D");
        return Hot(r);
    }
    void Title(string label, int id, float x = 570, float y = 169, float w = 580)
    {
        float h = viewer ? 59 : 81;
        Face(new(x, y, w, h), 3, (int)h / 2);
        float offset = viewer ? 0 : Mathf.Clamp((w - h - label.Length * 18f) * .38f, 0, 82);
        Icon(id, x + 22 + offset, y + 3, h - 6);
        T(new(x + h + 10 + offset, y + 2, w - h - 43 - 2 * offset, h), label, viewer ? 27 : 31, "031912");
        T(new(x + h + 10 + offset, y, w - h - 43 - 2 * offset, h), label, viewer ? 27 : 31, white);
    }
    void Header()
    {
        if (screen > 0)
        {
            Stage();
            if (!viewer && screen != 4 && screen != 13 && screen != 11)
                Guide();
        }
        else if (screen == 0)
            GUI.DrawTexture(new(0, 0, 1440, 810), art[0]);
        else
            GUI.DrawTextureWithTexCoords(new(0, 0, 1440, 810), art[0], new(0, .03f, .79f, .94f));
        Face(new(32, 17, 335, 78), 3, 37);
        Box(new(20, 12, 88, 88), gold, 44);
        if (screen > 0)
            GUI.DrawTexture(new(20, 12, 88, 88), portrait, ScaleMode.StretchToFill, true, 0, Color.white, 0,
                            44);
        else
            for (int i = 0; i < 82; i++)
            {
                float y = (i + .5f) / 82f - .5f;
                float cut = .5f - Mathf.Sqrt(.25f - y * y);
                GUI.DrawTextureWithTexCoords(new(23 + 82 * cut, 15 + i, 82 * (1 - cut * 2), 1.3f), art[0],
                                             new(.012f + .175f * cut, .36f + (.99f - i / 82f) * .31f,
                                                 .175f * (1 - cut * 2), .31f / 82));
            }
        T(new(114, 20, 119, 36), DoctorName, 24, white);
        T(new(111, 54, 91, 32), "Level " + (1 + xp / 100), 18, white);
        Box(new(207, 63, 133, 14), "7F9189", 8);
        if (xp % 100 > 0)
            Box(new(207, 63, 133 * (xp % 100) / 100f, 14), gold, 8);
        if (screen == 0)
            ClinicSigns();
        else
            Sprite(brand, new(548, 1, 344, 121), 14, 149, 605, 273);
        Face(new(986, 22, 185, 58), 3, 29);
        Icon(10, 993, 26, 48);
        T(new(1032, 22, 135, 58), streak + " Day Streak", 18, white);
        Face(new(1183, 22, 157, 58), 3, 29);
        Icon(11, 1192, 26, 47);
        T(new(1237, 22, 92, 58), xp + " XP", 20, white);
        Face(new(1355, 16, 68, 68), 3, 34);
        Icon(12, 1363, 24, 52);
        if (screen == 9)
            return;
        if (Hot(new(1355, 16, 68, 68)))
            Go(6);
        if (Hot(new(20, 12, 347, 86)))
            Go(5);
        if (Hot(new(1183, 22, 157, 58)))
            Go(5);
        if (Hot(new(986, 22, 185, 58)))
            Go(4);
        if (screen != 0 && Btn(24, 118, 150, 46, "‹  Home", 3, 20))
            Go(0);
    }
    void MainMenu()
    {
        Header();
        if (accountsEnabled && Btn(1164, 110, 232, 48, profile == null ? "Sign in" : "My account", 3, 19))
        {
            OpenAccount();
            return;
        }
        if (paused != null && Btn(590, 716, 420, 69,
                                  "Resume " + (paused.exam ? "exam" : "practice") + "  ·  " +
                                      (paused.index + 1) + " / " + paused.ids.Length,
                                  1, 22))
        {
            Resume();
            return;
        }
        for (int i = 0; i < 4; i++)
            if (ActionCard(new(590, 242 + 119 * i, 420, 102), i,
                           new[] { "Study", "Pin Test", "Exam Mode", "My Progress" }[i], i == 0 ? 2 : 0, 36))
            {
                if (i == 1)
                    MixedSession(false);
                else
                    Go(new[] { 12, 2, 3, 4 }[i]);
                return;
            }
    }
    void Bubble(string s)
    {
        if (screen == 4 || screen == 13)
        {
            float left = screen == 4 ? 218 : 230;
            Sprite(brand, new(left, 131, 229, 245), 615, 586, 608, 581);
            T(new(left + 23, 163, 184, 128), s, 20);
            Guide();
            return;
        }
        float x = viewer ? 123 : 145, y = viewer ? 186 : 160, w = viewer ? 265 : 250, h = viewer ? 207 : 222;
        Sprite(brand, new(x, y, w, h), 615, 586, 608, 581);
        T(new(x + w * .107f, y + h * .089f, w * .786f, h * .57f), s, 22);
    }
    void Topics()
    {
        Header();
        Title("Study – Choose a Topic", 0, 459, 192, 632);
        Bubble("Great! What would you like to study today?");
        for (int i = 0; i < 4; i++)
        {
            R r = new(391 + i * 251, 348, 245, 316);
            float y = r.Contains(Event.current.mousePosition) ? 341 : 348;
            if (topic == i + 1 || r.Contains(Event.current.mousePosition))
                Box(new(r.x - 4, y - 3, r.width + 8, 326), "FFD94ECD", 41);
            Tile(new(r.x, y, r.width, r.height));
            Icon(4 + i, r.x + 24, y + 6, 197);
            T(new(r.x + 4, y + 192, 237, 61), subjects[i], i == 3 ? 29 : 36);
            T(new(r.x + 4, y + 246, 237, 48), "(" + fields[i] + ")", 24);
            if (Hot(r))
            {
                OpenGroup(i);
                return;
            }
        }
        if (ActionCard(new(441, 695, 435, 67), 0, "Digestive organs", 0, 23))
        {
            OpenGroup(4);
            return;
        }
        if (ActionCard(new(900, 695, 435, 67), 0, "Veterinary Library", 3, 23))
            OpenLibrary();
    }
    void ProgressPage()
    {
        Header();
        Bubble(Plan().Any(NeedsWork) ? "Review your missed pins in Weak Topics."
                                     : "Try the next set in your study plan.");
        Panel(new(407, 219, 973, 378));
        Title("My Progress", 3, 598, 170, 517);
        int n = Get("total"), k = Get("correct");
        Box(new(466, 264, 278, 278), "D7C8AC", 139);
        for (int i = 0; n > 0 && i < 360f * k / n; i++)
        {
            float a = i * Mathf.Deg2Rad;
            Box(new(592 + 126 * Mathf.Sin(a), 390 - 126 * Mathf.Cos(a), 26, 26), "5AAB28", 13);
        }
        Box(new(491, 289, 228, 228), white, 114);
        T(new(491, 334, 228, 90), n == 0 ? "—" : Math.Round(100f * k / n).ToString(), 85);
        T(new(491, 425, 228, 49), "/ 100", 27);
        for (int i = 0; i < 3; i++)
        {
            int y = 269 + i * 96;
            Face(new(782, y, 565, 75), 0, 36);
            Icon(new[] { 13, 1, 14 }[i], 792, y + 5, 65);
            T(new(865, y, 319, 75), new[] { "Last set · correct", "Last set · missed", "Last set · time" }[i],
              26, dark, true);
            T(new(1179, y, 148, 75), new[] {
                k.ToString(), (n - k).ToString(), TimeSpan.FromSeconds(Get("duration")).ToString(@"mm\:ss")
            }[i], 27);
        }
        if (ActionCard(new(396, 610, 306, 90), 13, "Study Plan"))
            Go(13);
        if (ActionCard(new(718, 610, 308, 90), 0, "Weak Topics"))
        {
            var weak = Plan().Where(NeedsWork).Take(10).ToList();
            if (weak.Count == 0)
                Go(13);
            else
                StartDeck(weak, false);
            return;
        }
        if (ActionCard(new(1045, 610, 342, 90), 14, "Exam History"))
            Go(14);
        if (Hot(new(466, 264, 278, 278)))
            Go(5);
    }
    void StudyPlan() => PersonalPlan();
    void Achievements()
    {
        Header();
        Title("Achievements", 9, 515, 165, 539);
        var progress =
            new[] { items.Keys.Count(k => Get("seen" + k) > 0), Get("best"), streak, Get("passed") };
        for (int i = 0; i < 4; i++)
        {
            int x = 379 + 251 * i, goal = new[] { 10, 5, 5, 3 }[i];
            bool earned = progress[i] >= goal;
            Tile(new(x, 274, 238, 359));
            if (!earned)
                GUI.color = new Color(1, 1, 1, .67f);
            Icon(new[] { 8, 1, 0, 9 }[i], x + 30, 287, 179);
            GUI.color = Color.white;
            T(new(x + 5, 464, 230, 66),
              new[] { "Anatomy Explorer", "Pin Master", "Dedicated Learner", "Exam Pro" }[i], 22);
            T(new(x + 8, 528, 224, 49), new[] {
                "Review 10 items", "5 correct in a row", "Study 5 days in a row", "Pass 3 exams"
            }[i], 18);
            T(new(x, 578, 240, 41), earned ? "Earned" : progress[i] + " / " + goal, 22, green);
        }
        if (Btn(551, 697, 303, 59, "Study plan", 3))
            Go(13);
        if (Btn(894, 697, 303, 59, "My progress", 3))
            Go(4);
    }
    void SettingsPage()
    {
        Header();
        Panel(new(381, 226, 1018, 472));
        Title("Settings", 12, 630, 166, 445);
        string[] sections = { "General", "Study", "Exam", accountsEnabled ? "Account" : "Progress" };
        for (int i = 0; i < 4; i++)
            if (ActionCard(new(405, 282 + i * 94, 242, 70), new[] { 12, 0, 2, 8 }[i], sections[i],
                           i == settingsTab ? 1 : 0, 22))
                settingsTab = i;
        Panel(new(672, 258, 708, 411));
        if (settingsTab == 0)
        {
            for (int i = 0; i < 4; i++)
            {
                int y = 289 + i * 73;
                Box(new(700, y, 648, 64), "FFFCF0AB", 26);
                Icon(new[] { 12, 15, 0, 14 }[i], 715, y + 4, 55);
                T(new(781, y, 345, 64), new[] {
                    "Sound effects", "Hints in practice", "Language", "Anatomical terms"
                }[i], 23, dark, true);
                if (i < 2)
                {
                    bool on = i == 0 ? !muted : Get("noHints") == 0;
                    R track = new(1205, y + 10, 114, 44);
                    Face(track, on ? 1 : 4, 22);
                    Box(new(on ? 1277 : 1209, y + 13, 38, 38), white, 19);
                    if (Hot(new(702, y, 644, 64)))
                    {
                        if (i == 0)
                        {
                            muted = !muted;
                            Save("mute", muted ? 1 : 0);
                        }
                        else
                            Save("noHints", on ? 1 : 0);
                        PlayerPrefs.Save();
                    }
                }
                else
                    T(new(1158, y, 178, 64), i == 2 ? "English" : "Latin", 23);
            }
            if (Btn(848, 594, 362, 53, "Quit VetPins", 3))
                Application.Quit();
        }
        else
        {
            T(new(689, 325, 700, 168), new[] {
                "", "Drag to rotate. Scroll to zoom.\nRight-drag to pan.",
                    "10 mixed pins in 10 minutes.\nAnswers are checked on submission.",
                    "Local profile   •   Dr Chis\n" + xp + " XP"
            }[settingsTab], 24);
            if (Btn(798, 533, 472, 70,
                    new[] { "", "Course index", "Start mixed exam", "Achievements" }[settingsTab], 1))
                Go(new[] { 0, 7, 3, 5 }[settingsTab]);
        }
    }
    void History()
    {
        T(new(458, 215, 773, 53), "Recent sessions", 29);
        int n = Get("sessions");
        if (n == 0)
            T(new(452, 354, 786, 88), "Finish a session to see your scores.");
        for (int i = 0; i < Math.Min(5, n); i++)
            T(new(453, 278 + i * 65, 782, 56), ReadText("history" + (n - i) % 5), 23);
        if (Btn(638, 615, 425, 52, "Back to progress", 3))
            Go(4);
    }
}
