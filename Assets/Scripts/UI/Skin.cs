using UnityEngine;
using R = UnityEngine.Rect;
public partial class VetPins
{
    Texture2D brand, pills;
    void Sprite(Texture2D t, R dst, float x, float y, float w, float h)
    {
        if (Event.current.type == EventType.Repaint)
            GUI.DrawTextureWithTexCoords(dst, t, new R(x / 1254, 1 - (y + h) / 1254, w / 1254, h / 1254));
    }
    // Preserve the end caps of the button at every aspect ratio.
    void Pill(R r, int tone)
    {
        int y = tone == 3 ? 83 : tone == 0 ? 382 : tone == 2 ? 678 : 970;
        float h = tone == 1 ? 277 : 292;
        r.x -= r.height * .055f;
        r.width += r.height * .11f;
        r.y -= r.height * .045f;
        r.height *= 1.16f;
        float cap = Mathf.Min(r.width * .48f, r.height * .57f);
        Sprite(pills, new(r.x, r.y, cap, r.height), 25, y, 167, h);
        Sprite(pills, new(r.x + cap - 1, r.y, r.width - 2 * cap + 2, r.height), 192, y, 867, h);
        Sprite(pills, new(r.xMax - cap, r.y, cap, r.height), 1059, y, 167, h);
    }
    void Tile(R r)
    {
        // Nine-slice the cream frame to avoid stretching its rounded corners.
        float a = Mathf.Min(65, Mathf.Min(r.width, r.height) * .42f);
        float[] u = { 60, 199, 435, 575 }, v = { 573, 711, 1042, 1195 };
        float[] x = { r.x - 8, r.x + a, r.xMax - a, r.xMax + 8 },
                y = { r.y - 7, r.y + a, r.yMax - a, r.yMax + 13 };
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                Sprite(brand, new(x[i], y[j], x[i + 1] - x[i] + 1, y[j + 1] - y[j] + 1), u[i], v[j],
                       u[i + 1] - u[i], v[j + 1] - v[j]);
    }
}
