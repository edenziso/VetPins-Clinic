using UnityEngine;
using System.Collections;
public partial class VetPins
{
    bool tapPending;
    Vector2 testPoint;
    IEnumerator Tap(int x, int y, int expected)
    {
        testPoint = new(x, y);
        tapPending = true;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        if (tapPending || screen != expected)
            Debug.LogError("UI failure " + testPoint + " expected " + expected + " got " + screen);
        tapPending = false;
    }
    IEnumerator Walkthrough()
    {
        Go(0);
        yield return Tap(740, 272, 12);
        yield return Tap(726, 456, 1);
        Check(layer == 1);
        yield return Tap(1220, 678, 1);
        Check(!isolate);
        yield return Tap(1220, 678, 1);
        Check(isolate);
        yield return Tap(1187, 750, 1);
        Check(browsing);
        yield return Tap(1170, 260, 1);
        Check(animal == 0);
        yield return Tap(1185, 203, 1);
        Check(selected.fidelity == "scan");
        yield return Tap(1230, 585, 8);
        Check(question.layer == 1);
        Go(12);
        yield return Tap(977, 456, 1);
        Check(layer == 4);
        Go(12);
        yield return Tap(1244, 456, 1);
        Check(Group(selected) == 3);
        yield return Tap(1200, 750, 1);
        yield return Tap(1340, 290, 1);
        Check(animal == 6);
        yield return Tap(1185, 203, 1);
        yield return Tap(1230, 585, 8);
        Check(question.animal == 6);
        Go(12);
        yield return Tap(465, 435, 1);
        var original = selected.id;
        yield return Tap(994, 199, 1);
        Check(expanded);
        yield return Tap(1210, 156, 1);
        Check(!expanded && selected.id == original);
        yield return Tap(550, 183, 1);
        Check(browsing);
        yield return Tap(1177, 206, 1);
        Check(!browsing);
        yield return Tap(550, 183, 1);
        Check(browsing);
        yield return Tap(1350, 136, 7);
        yield return Tap(55, 140, 0);
        yield return Tap(790, 380, 2);
        for (int system = 2; system <= 5; system++)
        {
            yield return Tap(510 + 135 * system, 225, 2);
            Check(mode == system && System.Linq.Enumerable.Any(Pool()));
            yield return Tap(849, 625, 8);
            Check(Group(question) == system - 1);
            Go(2);
        }
        yield return Tap(635, 225, 2);
        Check(mode == 1);
        scope = 6;
        Check(System.Linq.Enumerable.Count(Pool()) == 6);
        yield return Tap(849, 625, 8);
        Check(question.animal == 5);
        Go(2);
        yield return Tap(510, 225, 2);
        scope = 3;
        yield return Tap(849, 625, 8);
        yield return Tap(489, 749, 8);
        Check(help);
        yield return Tap(1141, 327, 8);
        Check(answers[0] != null);
        yield return Tap(940, 753, 8);
        Check(revealed);
        yield return Tap(1180, 642, 8);
        Check(index == 1);
        yield return Tap(690, 748, 8);
        Check(index == 2);
        yield return Tap(67, 139, 0);
        yield return Tap(788, 502, 3);
        yield return Tap(849, 625, 9);
        yield return Tap(1130, 415, 9);
        Check(flags[0]);
        yield return Tap(1280, 491, 9);
        Check(index == 1);
        yield return Tap(1090, 491, 9);
        Check(index == 0);
        answers[0] = question.nav;
        yield return Tap(1180, 619, 9);
        Check(revealed);
        yield return Tap(1180, 619, 11);
        Check(known == 1);
        yield return Tap(645, 661, 10);
        yield return Tap(1186, 148, 10);
        Check(index == deck.Count - 1);
        yield return Tap(1004, 148, 10);
        Check(index == 0);
        yield return Tap(752, 752, 15);
        yield return Tap(1133, 650, 10);
        Check(index == 0);
        yield return Tap(1248, 755, 10);
        Check(index == 1);
        yield return Tap(960, 755, 10);
        Check(index == 0);
        yield return Tap(92, 141, 0);
        yield return Tap(776, 611, 4);
        yield return Tap(1216, 650, 14);
        yield return Tap(830, 640, 4);
        yield return Tap(525, 659, 13);
        yield return Tap(204, 60, 5);
        yield return Tap(1384, 55, 6);
        yield return Tap(1230, 332, 6);
        Check(muted);
        yield return Tap(1230, 332, 6);
        Check(!muted);
        yield return Tap(1247, 391, 6);
        Check(Get("noHints") == 1);
        yield return Tap(1247, 391, 6);
        Check(Get("noHints") == 0);
        yield return Tap(69, 136, 0);
        Debug.Log("UI walkthrough complete");
    }
}
