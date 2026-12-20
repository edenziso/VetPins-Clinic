using UnityEngine;
public partial class VetPins
{
    Texture2D examiner, portrait;
    void Accent(float x, float y, float angle, float length)
    {
        var m = GUI.matrix;
        GUI.matrix = m * Matrix4x4.TRS(new Vector3(x, y), Quaternion.Euler(0, 0, angle), Vector3.one);
        Box(new(-length / 2, -5, length, 10), "FFF6CC", 5);
        Box(new(2 - length / 2, -3, length - 4, 6), "FFBD21", 3);
        GUI.matrix = m;
    }
    // Clip each pose to its illustrated silhouette in source pixels.
    Texture2D Original(string name, int[] outline)
    {
        var source = new Texture2D(2, 2, TextureFormat.RGBA32, true);
        source.LoadImage(Resources.Load<TextAsset>(name).bytes);
        var pixels = source.GetPixels32();
        for (int y = 0; y < source.height; y++)
        {
            var edges = new System.Collections.Generic.List<float>();
            for (int i = 0, j = outline.Length - 2; i < outline.Length; j = i, i += 2)
            {
                int a = outline[i + 1], b = outline[j + 1];
                if ((a > y) != (b > y))
                    edges.Add(outline[i] + (y - a) * (outline[j] - outline[i]) / (float)(b - a));
            }
            edges.Sort();
            for (int x = 0; x < source.width; x++)
            {
                float alpha = 0;
                for (int n = 1; n < edges.Count; n += 2)
                    alpha = Mathf.Max(alpha, Mathf.Clamp01(Mathf.Min(x - edges[n - 1], edges[n] - x) / 2));
                pixels[(source.height - y - 1) * source.width + x].a = (byte)(alpha * 255);
            }
        }
        source.SetPixels32(pixels);
        source.Apply(true, true);
        return source;
    }
    void LoadGuides()
    {
        portrait = Resources.Load<Texture2D>("Portrait");
        examiner =
            Original("ExamGuide",
                     new[] { 8,   122, 32,  95,  63,  73,  91,  66,  101, 56,  112, 60,  125, 43,  135, 48,
                             148, 36,  167, 43,  171, 27,  191, 18,  221, 26,  243, 34,  249, 51,  244, 55,
                             229, 51,  235, 76,  254, 100, 248, 101, 268, 137, 274, 170, 255, 213, 249, 225,
                             273, 258, 306, 328, 340, 363, 346, 376, 368, 388, 384, 417, 376, 437, 316, 440,
                             275, 434, 226, 435, 220, 422, 128, 410, 25,  406, 52,  322, 78,  262, 103, 236,
                             109, 218, 86,  196, 64,  148, 53,  140, 34,  150, 16,  137 });
        mascot = Original("StudyGuide",
                          new[] { 40,  84,  62,  58,  85,  45,  105, 45,  108, 35,  124, 33,  133, 23,
                                  144, 29,  152, 21,  163, 24,  170, 8,   186, 1,   216, 3,   226, 13,
                                  225, 23,  209, 22,  217, 48,  241, 81,  248, 110, 230, 163, 269, 204,
                                  292, 250, 305, 265, 326, 284, 327, 304, 314, 318, 250, 316, 232, 313,
                                  161, 313, 150, 320, 82,  314, 48,  312, 39,  293, 53,  247, 83,  200,
                                  119, 162, 94,  133, 78,  106, 66,  99,  55,  106 });
    }
}
