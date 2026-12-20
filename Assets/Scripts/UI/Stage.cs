using UnityEngine;
using System.Linq;
using R = UnityEngine.Rect;
public partial class VetPins
{
    Texture2D mascot, roomplate, props;
    bool browsing;
    void Stage()
    {
        bool lab = screen == 1, plan = screen == 13, progress = screen == 4;
        float desk = screen == 11              ? 696
                     : screen == 12            ? 728
                     : screen == 8 && revealed ? 712
                     : lab                     ? 700
                     : progress                ? 676
                     : plan                    ? 619
                     : viewer                  ? 653
                                               : 687;
        var tint = GUI.color;
        GUI.color = new Color(1f, .994f, .989f, 1f);
        GUI.DrawTextureWithTexCoords(new(0, 0, 1440, desk), roomplate,
                                     viewer ? new(0, .20f, .95f, .775f) : new(.012f, .20f, .97f, .8f));
        GUI.DrawTextureWithTexCoords(new(0, desk, 1440, 810 - desk), roomplate, new(0, 0, 1, .2f));
        GUI.color = tint;
    }
    void Guide()
    {
        bool lab = screen == 1, plan = screen == 13, progress = screen == 4;
        R dog = lab                       ? new(-11, 397, 366, 359)
                : plan                    ? new(-16, 213, 417, 432)
                : progress                ? new(-17, 271, 453, 427)
                : screen == 8 && revealed ? new(-24, 287, 493, 464)
                : viewer                  ? new(-8, 286, 347, 380)
                : screen == 12            ? new(-13, 366, 413, 389)
                                          : new(-26, 330, 423, 399);
        if (screen == 11)
            dog = new(-23, 310, 455, 429);
        for (int i = 0; i < 6; i++)
            Box(new(dog.x + dog.width * .17f - i * 3, dog.yMax - 21 - i, dog.width * .68f + 6 * i,
                    13 + 2 * i),
                "481F1212", 18);
        if (viewer && !lab && !(screen == 8 && revealed))
        {
            Accent(37, 444, 36, 39);
            Accent(32, 469, 13, 46);
            Accent(43, 496, -20, 32);
            Accent(263, 439, -42, 36);
            Accent(275, 456, -22, 49);
            Accent(278, 478, 10, 34);
        }
        GUI.DrawTexture(dog, viewer && !lab && !(screen == 8 && revealed) ? examiner : mascot);
        bool examPose = viewer && !lab && !(screen == 8 && revealed);
        Badge(examPose ? new R(dog.x + dog.width * .378f, dog.y + dog.height * .728f, dog.width * .195f,
                               dog.height * .092f)
                       : new R(dog.x + dog.width * .446f, dog.y + dog.height * .748f, dog.width * .235f,
                               dog.height * .105f));
        if (plan || (screen == 8 && !revealed) || screen == 9 || screen == 10)
            GUI.DrawTexture(plan ? new(-68, 582, 471, 247) : new(-65, 622, 462, 234), props);
    }
    void Speech(bool lab, bool timed)
    {
        R bubble = lab ? new(120, 199, 282, 290) : new(130, 169, 267, 249);
        Sprite(brand, bubble, 615, 586, 608, 581);
        if (lab)
        {
            T(new(150, 235, 219, 162),
              selected.fidelity == "path" ? "Forelimb muscle path. Width is symbolic. Drag to rotate."
              : layer == 5                ? "Branch diagram. The selected nerve is highlighted."
              : layer > 0
                  ? "Drag to rotate. Use the wheel to zoom. Select the title to browse."
                  : "Explore the " + selected.nav + ". Rotate, zoom and view it from different angles.",
              20);
        }
        else if (screen == 10)
        {
            T(new(153, 207, 212, 67), flags[index] ? "Flagged for review" : "Review the pin", 22);
            T(new(197, 274, 159, 85), speciesHe[animal] + " • " + selected.nav, 18);
        }
        else
        {
            T(new(154, 207, 213, 62), Prompt(), 21);
            T(new(196, 270, 164, 87),
              selected.region == "vagus"           ? "Identify the traced branch."
              : question.layer == 5 ? "Branch diagram"
              : timed               ? "Enter the study label."
                                    : "Inspect the model and choose an answer.",
              17);
        }
        Guide();
    }
    // Fit the projected vertices, preserving the scan's true aspect ratio.
    void FrameBone()
    {
        if (!isolate)
            return;
        var rot = manual * Quaternion.Euler(tilt, orbit, 0);
        var min = Vector3.one * float.MaxValue;
        var max = Vector3.one * float.MinValue;
        foreach (var v in selected.mesh.vertices)
        {
            var pos = rot * (v - center);
            min = Vector3.Min(min, pos);
            max = Vector3.Max(max, pos);
        }
        var size = max - min;
        mag =
            Mathf.Clamp(2 * fit * Mathf.Min(1.05f / size.x, (screen == 1 ? .673f : .75f) / size.y), .65f, 3f);
        var offset = (max + min) * .5f * (3 / fit) * mag;
        pan = new(-offset.x * 100, offset.y * 100);
        Pose();
    }
    void Ink(Vector2 a, Vector2 b, float width, string color)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        var m = GUI.matrix;
        var d = b - a;
        GUI.matrix =
            m * Matrix4x4.TRS(a, Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg), Vector3.one);
        Box(new(-width / 2, -width / 2, d.magnitude + width, width), color, (int)(width * .5f));
        GUI.matrix = m;
    }
    void ViewArrow(float x, float y, int sign)
    {
        foreach (int offset in new[] { 2, 0 })
        {
            Vector2 point = new(x + sign * 6, y + offset);
            foreach (int v in new[] { -1, 1 })
                Ink(point, point + new Vector2(-sign * 13, v * 13), offset == 0 ? 5 : 7,
                    offset == 0 ? white : "10251DBB");
        }
    }
    void TurnArrows(Vector2 center)
    {
        foreach (int sign in new[] { -1, 1 })
        {
            Vector2 pos = new(center.x + sign * 65, center.y - 18);
            for (int i = 1; i <= 16; i++)
            {
                float t = i * Mathf.PI / 16;
                Vector2 end = new(center.x + sign * (65 + 32 * Mathf.Sin(t) + 8 * i / 16f),
                                  center.y - 18 * Mathf.Cos(t));
                Ink(pos, end, 3, "FFF1D6");
                pos = end;
            }
            Ink(pos, pos + new Vector2(10 * sign, -8), 3, "FFF1D6");
            Ink(pos, pos + new Vector2(12 * sign, 4), 3, "FFF1D6");
        }
    }
    void Paw(float x, float y)
    {
        Box(new(x - 12, y - 5, 24, 17), gold, 9);
        Box(new(x - 8, y - 10, 16, 17), gold, 8);
        for (int i = 0; i < 4; i++)
            Box(new(x - 19 + 10 * i, y - (i == 1 || i == 2 ? 23 : 16), 8, 11), gold, 4);
    }
    bool Tool(float x, float y, string label)
    {
        R r = new(x, y, 43, 41);
        Box(new(x - 1, y + 2, 45, 43), "101F1CD9", 14);
        Box(r, "DFE5CC", 13);
        Box(new(x + 2, y + 2, 39, 37), "143E30", 11);
        Box(new(x + 4, y + 3, 35, 15), "FFFFFF16", 9);
        Vector2 c = r.center;
        if (label == "+" || label == "−")
        {
            Ink(c + Vector2.left * 9, c + Vector2.right * 9, 4, white);
            if (label == "+")
                Ink(c + Vector2.up * 9, c + Vector2.down * 9, 4, white);
        }
        else if (label == "2×")
        {
            Box(new(x + 9, y + 8, 20, 20), white, 10);
            Box(new(x + 12, y + 11, 14, 14), "143E30", 7);
            Ink(new(x + 26, y + 25), new(x + 33, y + 32), 4, white);
        }
        else if (label == "Pin")
        {
            Ink(c + new Vector2(-7, 10), c + new Vector2(4, -6), 3, white);
            Box(new(c.x - 2, c.y - 12, 13, 13), white, 7);
        }
        else
        {
            for (int i = -1; i <= 1; i += 2)
                for (int j = -1; j <= 1; j += 2)
                {
                    Vector2 p = c + new Vector2(10 * i, 10 * j);
                    Ink(p, p - new Vector2(6 * i, 0), 3, white);
                    Ink(p, p - new Vector2(0, 6 * j), 3, white);
                }
        }
        return Hot(r);
    }
    void LabSide()
    {
        if (layer == 0 && animal != 5)
            WriteText("last", selected.id);
        Panel(new(1056, 164, 364, 465));
        if (!browsing && facts.ContainsKey(selected.id))
        {
            SystemCard();
            return;
        }
        if (browsing)
        {
            if (Btn(1074, 185, 326, 48, "‹  Back to scan", 3, 20))
                browsing = false;
            var species = parts.Values.Where(p => Group(p) == Group(selected))
                              .Select(p => p.animal)
                              .Distinct()
                              .ToArray();
            for (int i = 0; i < species.Length; i++)
            {
                int j = species[i];
                int cols = species.Length > 4 ? 3 : 2, w = 330 / cols;
                if (Btn(1075 + i % cols * w, species.Length > 6 ? 239 + i / cols * 35 : 246 + i / cols * 49,
                        w - 6, species.Length > 6 ? 32 : 42, speciesHe[j], animal == j ? 1 : 0, 16))
                {
                    PickModel(parts.Values.First(p => p.animal == j && Group(p) == Group(selected)), true);
                    scroll = Vector2.zero;
                    query = "";
                }
            }
            query = Field(new(1075, 348, 326, 43), query);
            if (query == "")
                T(new(1076, 349, 324, 40), "Search scans", 18, green);
            var list = active
                           .Where(p => Group(p) == Group(selected) &&
                                       p.Label.IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0)
                           .OrderBy(p => p.Label)
                           .ToList();
            inList = true;
            scroll = GUI.BeginScrollView(new(1074, 402, 327, 195), scroll, new(0, 0, 300, list.Count * 52));
            for (int i = 0; i < list.Count; i++)
                if (Btn(2, i * 52, 294, 43, list[i].Label, list[i] == selected ? 1 : 0, 17))
                {
                    PickModel(list[i], true);
                    browsing = false;
                }
            GUI.EndScrollView();
            inList = false;
            return;
        }
        Icon(4, 1074, 182, 65);
        T(new(1141, 178, 264, 78), selected.nav, 30, dark, true);
        Box(new(1079, 259, 318, 2), "C9B597");
        T(new(1091, 268, 301, 42), "Species     " + speciesHe[animal], 21, dark, true);
        T(new(1091, 309, 301, 42), "Category   Bone", 21, dark, true);
        Box(new(1079, 358, 318, 2), "C9B597");
        Box(new(1081, 379, 113, 133), "375441", 17);
        if (previews[0])
            GUI.DrawTexture(new(1086, 383, 103, 124), previews[0], ScaleMode.ScaleToFit);
        var related = items.Values.Where(p => Detail(p) && keys[p.id][0] == selected.id).ToList();
        string info = animal == 1 ? "Sus scrofa research template"
                                  : selected.region.Replace("-", " ") + "\n" +
                                        (related.Count > 0 ? related.Count + " landmarks" : "Study scan");
        if (animal == 6)
            info = "MRI PAS 171882\nPhysical scale unverified";
        if (selected.family == "scapula")
            info = "A flat, triangular bone in the shoulder region.";
        T(new(1204, 369, 191, 151), info, 19, dark, true);
        if (related.Count > 0)
        {
            if (Btn(1079, 538, 318, 64, "Key Landmarks   ›", 1, 23))
            {
                landmarks = true;
                StartDeck(related.OrderBy(p => UnityEngine.Random.value).ToList(), false);
                return;
            }
        }
        else if (animal == 6 && layer == 0)
        {
            if (Btn(1079, 538, 318, 64, "Pin Test   ›", 1, 23))
                StartDeck(active.Where(p => items.ContainsKey(p.id)).OrderBy(p => p != selected).ToList(), false);
        }
        else if (Btn(1079, 538, 318, 64, "Course index   ›", 1, 23))
            Go(7);
    }
}
