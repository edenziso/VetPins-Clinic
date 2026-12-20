using UnityEngine;
public partial class VetPins
{
    bool Choice(int i, string title, bool active)
    {
        int y = 309 + i * 69;
        Rect r = new(1024, y, 386, 58);
        bool hover = r.Contains(Event.current.mousePosition);
        if (hover)
            r.y -= 2;
        if (active)
            Box(new(r.x - 4, r.y - 4, r.width + 8, r.height + 9), "B5DB85", 34);
        Box(new(r.x, r.y + 4, r.width, r.height), "70452748", 29);
        Box(r, active ? "9AD97B" : "C6B199", 29);
        Box(new(r.x + 1, r.y + 1, r.width - 2, r.height - 2), "FFFFF9", 28);
        GUI.DrawTexture(new(r.x + 4, r.y + 4, r.width - 8, r.height - 8), tones[active ? 1 : 0],
                        ScaleMode.StretchToFill, true, 0,
                        active ? Color.white : new Color(.99f, .99f, 1, .53f), 0, 25);
        if (!active)
            Box(new(r.x + 3, r.y + 3, r.width - 6, r.height - 6), "F6E9DABF", 25);
        Box(new(1037, y + 8, 44, 44), "63360E44", 22);
        Box(new(1036, y + 6, 44, 44), active ? "216220" : "FFF9EE", 22);
        T(new(1036, y + 6, 44, 44), "ABCD"[i] + ".", 24, active ? white : dark);
        T(new(1089, y + 2, 310, 53), title, 27, active ? white : "131D16", true);
        return Hot(r);
    }
}
