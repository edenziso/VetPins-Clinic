using UnityEngine;
using V = UnityEngine.Vector2;
using R = UnityEngine.Rect;
using static UnityEngine.Mathf;

public partial class VetPins
{
    // Apply fresh drag deltas about screen axes, independently of the starting view.
    Quaternion manual = Quaternion.identity;
    R inputRect;
    int rectFrame = -100, activeButton = -1, wheelFrame = -100;
    bool moved;
    V pressPoint, previousPoint;
    void ReleasePointer()
    {
        dragging = moved = false;
        activeButton = -1;
    }
    void ResetPointer()
    {
        ReleasePointer();
        rectFrame = -100;
        manual = Quaternion.identity;
        spin = false;
    }
    void RotateDrag(V d)
    {
        if (d.sqrMagnitude < .00001f)
            return;
        spin = false;
        Vector3 axis = new Vector3(d.y, -d.x, 0);
        manual = (Quaternion.AngleAxis(d.magnitude * .5f, axis.normalized) * manual).normalized;
    }
    void Wheel(float amount)
    {
        float factor = Exp(Clamp(amount, -6, 6) * .16f);
        mag = Clamp(mag * factor, .4f, 8);
    }
    bool Accept(V p)
    {
        if (!inputRect.Contains(p))
            return false;
        if (expanded)
            return true;
        if (screen == 1)
            return !(p.y < 226 && p.x < 707) && !(p.x < 430 && p.y > 410) && !(p.x > 969 && p.y < 224) &&
                   !(p.x > 651 && p.x < 764 && p.y > 541);
        return !(p.x < 456 && p.y > 323) && !(p.x > 929 && p.y < 395) &&
               !(p.x > 651 && p.x < 764 && p.y > 534);
    }
    void Press(V p, int button)
    {
        if (!Accept(p) || dragging)
            return;
        pressPoint = previousPoint = p;
        activeButton = button;
        dragging = true;
        moved = false;
    }
    void MovePointer(V p)
    {
        if (!dragging)
            return;
        if (!moved && (p - pressPoint).sqrMagnitude < 9)
            return;
        moved = true;
        V d = p - previousPoint;
        previousPoint = p;
        if (activeButton == 0)
            RotateDrag(d);
        else
            pan += d;
    }
    void OnApplicationFocus(bool value)
    {
        if (!value)
            ReleasePointer();
    }
    void PollPointer()
    {
        if (Time.frameCount - rectFrame > 1)
        {
            ReleasePointer();
            return;
        }
        float s = Min(Screen.width / 1440f, Screen.height / 810f);
        V p = new V((Input.mousePosition.x - Screen.width * .5f) / s + 720,
                    (Screen.height * .5f - Input.mousePosition.y) / s + 405);
        for (int b = 0; b < 3; b++)
            if (Input.GetMouseButtonDown(b))
                Press(p, b);
        if (dragging && Input.GetMouseButton(activeButton))
            MovePointer(p);
        float wheel = Input.mouseScrollDelta.y;
        if (Accept(p) && Abs(wheel) > .0001f)
        {
            Wheel(wheel);
            wheelFrame = Time.frameCount;
        }
    }
    bool HandleModel(R rect)
    {
        inputRect = rect;
        rectFrame = Time.frameCount;
        Event e = Event.current;
        var pt = e.mousePosition;
        if (e.type == EventType.MouseDown)
            Press(pt, e.button);
        if (e.type == EventType.MouseDrag && dragging)
        {
            if (!Input.GetMouseButton(activeButton))
                MovePointer(pt);
            e.Use();
        }
        if (e.type == EventType.ScrollWheel && Accept(pt))
        {
            if (wheelFrame != Time.frameCount)
                Wheel(-e.delta.y / 3f);
            e.Use();
        }
        if (e.rawType == EventType.MouseUp && dragging)
        {
            bool click = activeButton == 0 && !moved && Accept(pt) && (pt - pressPoint).sqrMagnitude < 9;
            ReleasePointer();
            if (!click && e.type == EventType.MouseUp)
                e.Use();
            return click;
        }
        if (dragging && e.type == EventType.Repaint && !Input.GetMouseButton(activeButton) &&
            Input.GetMouseButtonUp(activeButton))
            ReleasePointer();
        return false;
    }
}
