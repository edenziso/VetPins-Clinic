using UnityEngine;
public partial class VetPins
{
    RenderTexture[] previews = new RenderTexture[5];
    string cacheKey;
    int[] angles = { -90, 90, 180, 0, 0 };
    void Views()
    {
        var key = selected.id + isolate;
        if (cacheKey != key && Event.current.type == EventType.Repaint)
        {
            float m = mag, o = orbit, t = tilt;
            var q = manual;
            var p = pan;
            var old = RenderTexture.active;
            manual = Quaternion.identity;
            pan = Vector2.zero;
            mag = 1.08f;
            for (int i = 0; i < 5; i++)
            {
                previews[i] ??= new RenderTexture(320, 216, 24);
                cam.targetTexture = previews[i];
                orbit = angles[i];
                tilt = i == 4 ? -90 : 0;
                Pose();
                Bounds b = selected.renderer.bounds;
                foreach (var part in active)
                    if (part.obj.activeInHierarchy)
                        b.Encapsulate(part.renderer.bounds);
                cam.transform.position = new(b.center.x, b.center.y, -12);
                cam.orthographicSize = Mathf.Max(.001f, b.extents.y, b.extents.x * 216f / 320f) * 1.04f;
                cam.Render();
            }
            RenderTexture.active = old;
            cam.targetTexture = rt;
            manual = q;
            mag = m;
            orbit = o;
            tilt = t;
            pan = p;
            Pose();
            Physics.SyncTransforms();
            cacheKey = key;
        }
        bool lab = screen == 1;
        if (!lab)
            Box(new(398, 592, 594, 100), "FFEBD4", 16);
        for (int i = 0; i < 5; i++)
        {
            int x = lab ? 398 + 138 * i : 402 + 117 * i;
            int y = lab ? 639 : 598;
            int w = lab ? 129 : 111;
            bool active =
                tilt == (i == 4 ? -90 : 0) && orbit == angles[i] &&
                (manual == Quaternion.identity ||
                 lab && i == 0 && Quaternion.Angle(manual, Quaternion.AngleAxis(-9, Vector3.forward)) < .1f);
            Rect r = new(x, y, w, lab ? 110 : 89);
            if (active)
            {
                Box(new(x - 5, y - 4, w + 10, r.height + 10), "7CC74B66", 22);
                Box(new(x - 2, y - 2, w + 4, r.height + 5), "94CF64", 20);
            }
            Box(new(x, y + 3, w, r.height), "4A2A194C", 18);
            Box(r, active ? "FFFFF6" : "FFF8E8CC", 17);
            Rect inset = new(x + 2, y + 2, w - 4, r.height - 4);
            Box(inset, active ? "316434" : lab ? "4D505BCD" : "F9E4CB", 16);
            Box(new(x + 4, y + 4, w - 8, 27), "FFFFFF13", 14);
            Box(new(x + 4, y + r.height - 31, w - 8, 28),
                active ? "437F38"
                : lab  ? "FFFFFF0C"
                       : "FFF5E996",
                13);
            if (previews[i])
            {
                float h = lab ? 76 : 59;
                GUI.DrawTexture(new(x + 4, y + 2, w - 8, h), previews[i], ScaleMode.ScaleToFit);
            }
            T(new(x, y + (lab ? 74 : 57), w, 30),
              animal >= 5 || layer == 5 || Atlas(selected) ? "View " + (i + 1) : new[] {
                  "Left", "Right", "Front", "Back", "Top"
              }[i], 18, active || lab ? white : dark);
            if (Hot(r))
            {
                ResetPointer();
                pan = Vector2.zero;
                mag = 1;
                orbit = angles[i];
                tilt = i == 4 ? -90 : 0;
                FrameBone();
                Pose();
            }
        }
    }
    string ExplainPin()
    {
        if (facts.ContainsKey(question.id))
            return facts[question.id][1];
        if (!Detail(question))
            return speciesHe[animal] + " • " + keys[question.id][3] + "\n" + keys[question.id][4] +
                   "  ·  Osteologia p. " + keys[question.id][2];
        return question.nav switch {
            "Spina scapulae" =>
                "This ridge separates the supraspinous and infraspinous fossae on the lateral scapula.",
            "Fossa supraspinata" =>
                "This depression lies cranial to the scapular spine and contains the supraspinatus muscle.",
            "Fossa infraspinata" =>
                "This depression lies caudal to the scapular spine and contains the infraspinatus muscle.",
            "Fossa subscapularis" =>
                "This broad depression faces the ribs on the medial side of the scapula.",
            "Collum scapulae" => "The neck narrows just above the glenoid cavity of the scapula.",
            "Acetabulum" => "The socket in the hip bone receives the head of the femur.",
            "Olecranon" => "This proximal projection of the ulna forms the point of the elbow.",
            "Trochanter major" =>
                "This projection lies lateral to the femoral head at the proximal end of the femur.",
            "Caput humeri" => "The rounded proximal head articulates with the glenoid cavity of the scapula.",
            "Caput ossis femoris" => "The rounded head of the femur fits into the acetabulum.",
            "Collum ossis femoris" => "The neck connects the femoral head to the proximal shaft.",
            "Fossa masseterica" => "This depression lies on the lateral surface of the mandibular ramus.",
            "Ramus mandibulae" => "This rising part of the mandible extends dorsally from its body.",
            "Processus coronoideus" =>
                "This tall projection of the mandible provides attachment for the temporalis muscle.",
            "Processus condylaris" => "This projection articulates with the temporal bone at the jaw joint.",
            "Angulus mandibulae" => "The angle lies where the body of the mandible meets the ramus.",
            "Arcus zygomaticus" => "This bony arch forms the lateral outline of the cheek.",
            "Ala ossis ilii" => "The wing is the broad, expanded cranial part of the ilium.",
            "Tuber ischiadicum" => "This prominence lies at the caudal end of the ischium.",
            "Arcus dorsalis" => "The dorsal arch forms the roof of the vertebral canal in the atlas.",
            "Arcus ventralis" => "The ventral arch forms the floor of the vertebral canal in the atlas.",
            "Caput radii" => "The head lies at the proximal end of the radius, at the elbow.",
            "Caput fibulae" =>
                "The head is the proximal end of the fibula, beside the lateral tibial condyle.",
            _ when question.nav.StartsWith("Corpus ") =>
                "Corpus means body. The pin marks the main body of the " + selected.nav.ToLowerInvariant() +
                ".",
            _ => speciesHe[animal] + " • " + selected.nav + "  ·  Osteologia p. " + keys[question.id][2]
        };
    }
    void FeedbackPage()
    {
        Header();
        if (screen != 8)
            return;
        bool ok = Right(index);
        Panel(new(384, 276, 1005, 427));
        Guide();
        Face(new(538, 183, 468, 114), 3, 56);
        Box(new(530, 175, 131, 131), "FFFCE4", 66);
        Face(new(535, 180, 121, 121), ok ? 1 : 3, 60);
        if (ok)
        {
            Ink(new(566, 240), new(586, 259), 12, white);
            Ink(new(586, 259), new(622, 214), 12, white);
        }
        else
        {
            Ink(new(575, 220), new(616, 261), 10, white);
            Ink(new(616, 220), new(575, 261), 10, white);
        }
        T(new(668, 186, 315, 108), ok ? "Correct!" : "Incorrect", 49, white);
        var m = GUI.matrix;
        for (int i = 0; i < 4; i++)
        {
            Vector2 pt = new(i < 2 ? 486 : 1052, i % 2 == 0 ? 194 : 235);
            GUI.matrix = m *
                         Matrix4x4.TRS(pt, Quaternion.Euler(0, 0, (i < 2 ? 1 : -1) * (i % 2 == 0 ? 43 : 12)),
                                       Vector3.one) *
                         Matrix4x4.Translate(-pt);
            Box(new(pt.x - 33, pt.y - 7, 66, 15), "FFF9DA", 8);
            Box(new(pt.x - 31, pt.y - 5, 62, 11), gold, 6);
            GUI.matrix = m;
        }
        T(new(452, 329, 586, 61),
          question.layer == 4                      ? "The joint is"
          : Detail(question) || question.layer > 0 ? "The marked structure is"
                                                   : "The marked bone is",
          34, dark, true);
        T(new(452, 385, 592, 84), question.nav + ".", 42, dark, true);
        Box(new(441, 479, 601, 3), "D7BFA2");
        Box(new(454, 506, 53, 53), gold, 27);
        T(new(454, 506, 53, 53), "i", 32);
        T(new(524, 501, 510, 60), "Explanation", 29, dark, true);
        T(new(524, 560, 499, ok ? 116 : 86), ExplainPin(), 21, dark, true);
        if (!ok)
            T(new(455, 650, 578, 40), "Your answer: " + answers[index], 17, "943C29", true);
        Face(new(1054, 303, 301, 277), 0, 31);
        Box(new(1059, 308, 291, 267), "CEC4A9", 29);
        GUI.DrawTexture(new(1061, 310, 287, 263), tones[4], ScaleMode.StretchToFill, true, 0,
                        new Color(1, .96f, .84f, .75f), 0, 27);
        Rect preview = new(1061, 310, 287, 263);
        GUI.DrawTexture(preview, rt, ScaleMode.ScaleToFit);
        DrawPin(preview, preview.height);
        Panel(new(424, 719, 963, 78));
        T(new(453, 723, 903, 70),
          ok ? (Get("run" + question.id) == 1 ? "Review tomorrow. Name the pin before reading the choices."
                                              : "Review in " + (Get("due" + question.id) - today) +
                                                    " days. Try a different viewing angle.")
             : Strategy(question),
          18, dark, true);
        if (Btn(1022, 602, 345, 76, index + 1 == deck.Count ? "Results   ›" : "Next Question   ›", 0, 28))
        {
            if (index + 1 == deck.Count)
                Finish();
            else
                Show(index + 1);
        }
    }
}
