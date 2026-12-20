using UnityEngine;
using System.Linq;
using System.Collections.Generic;
public partial class VetPins
{
    int mode;
    Dictionary<string, string[]> facts = new();
    Dictionary<string, Vector3> contacts = new();
    int Group(Part p) => p.layer == 0              ? 0
                         : p.layer == 1            ? 1
                         : p.layer == 4            ? 2
                         : p.region == "digestive" ? 4
                                                   : 3;
    string[] groups = { "Bones", "Muscles", "Joints", "Nerves & vessels", "Digestive organs" };
    void LoadSystems()
    {
        foreach (string line in Rows("Anatomy/systems"))
        {
            var r = line.Trim().Split('|');
            var p = parts[r[0]];
            facts.Add(p.id, r);
            keys.Add(p.id, new[] { p.id, p.nav, "", p.region, r[2] });
            items.Add(p.id, p);
        }
        foreach (string line in Rows("Anatomy/contacts").Concat(Rows("Anatomy/sections")))
        {
            var r = line.Split('|');
            float Num(int n) => float.Parse(r[n], System.Globalization.CultureInfo.InvariantCulture);
            contacts.Add(r[0], new(Num(1), Num(2), Num(3)));
        }
    }
    void OpenGroup(int g)
    {
        Go(1, g == 0 ? null : parts.Values.First(p => Group(p) == g));
    }
    string Prompt() => selected.region == "vagus"                              ? "Which vagal branch is pinned?"
                       : question.fidelity == "MRI"             ? "Which MRI region is pinned?"
                       : question.layer == 4                    ? "Which joint is shown?"
                       : question.layer == 1                    ? "Which muscle is pinned?"
                       : Detail(question) || question.layer > 0 ? "Which structure is marked by the pin?"
                                                                : "Which bone is marked by the pin?";
    void SystemCard()
    {
        if (selected.region != "vagus" &&
            (layer == 1 ||
             layer == 2 && active.Count(q => q.region == selected.region && q.layer == layer) > 1) &&
            Btn(1091, 651, 295, 58, isolate ? "Show in context" : "Isolate", 3, 21))
        {
            PickModel(selected, !isolate);
            return;
        }
        if (Btn(1091, 728, 295, 54, "Browse species", 0, 20))
        {
            browsing = true;
            return;
        }
        var r = facts[selected.id];
        int g = Group(selected);
        var list = active.Where(q => Group(q) == g).ToList();
        int i = list.IndexOf(selected);
        Icon(g == 4 ? 0 : 4 + g, 1076, 182, 55);
        T(new(1140, 178, 263, 65), groups[g], 24, dark, true);
        T(new(1071, 247, 331, 73), selected.nav, 23);
        Box(new(1080, 327, 313, 2), "D7BFA2");
        T(new(1078, 337, 317, 121), r[1], 18, dark, true);
        T(new(1078, 458, 317, 40), r[2] + " • " + selected.fidelity, 15, green);
        if (Btn(1080, 505, 72, 43, "‹", 0, 25))
            PickModel(list[(i + list.Count - 1) % list.Count], true);
        T(new(1158, 505, 151, 43), (i + 1) + " / " + list.Count, 18);
        if (Btn(1321, 505, 72, 43, "›", 0, 25))
            PickModel(list[(i + 1) % list.Count], true);
        if (Btn(1080, 562, 313, 49, "Pin Test", 1, 21))
            StartDeck(Atlas(selected)
                          ? new[] { selected }
                                .Concat(list.Where(q => q != selected && q.region == selected.region)
                                            .OrderBy(q => Random.value)
                                            .Take(9))
                                .ToList()
                          : list.Where(q => items.ContainsKey(q.id)).GroupBy(q => q.nav)
                                .Select(a => a.First())
                                .OrderBy(p => Random.value)
                                .Take(10)
                                .ToList(),
                      false);
    }
    bool Stomach(Part p) => p.animal == 3 && p.region == "digestive";
    // Find the broadest visible patch on the target compartment with the rest of the stomach present.
    void StomachView()
    {
        int best = -1;
        float yaw = 0, pitch = 0;
        mag = .72f;
        pan = Vector2.zero;
        for (int step = 0; step < 12; step++)
        {
            orbit = step % 8 * 45;
            tilt = step < 8 ? 0 : step < 10 ? 55 : -55;
            if (step >= 8)
                orbit = step % 2 * 180;
            Pose();
            Physics.SyncTransforms();
            int score = 0;
            for (int x = -10; x <= 10; x++)
                for (int y = -10; y <= 10; y++)
                    if (Physics.Raycast(cam.ViewportPointToRay(new(.5f + x / 28f, .5f + y / 28f, 0)),
                                        out var h, 60) &&
                        h.collider.gameObject == selected.obj)
                        score++;
            if (score > best)
            {
                best = score;
                yaw = orbit;
                pitch = tilt;
            }
        }
        orbit = yaw;
        tilt = pitch;
        Pose();
        Physics.SyncTransforms();
    }
    void SystemPin()
    {
        bool joint = selected.layer == 4;
        orbit = selected.layer == 5 ? 0 : -90;
        tilt = 0;
        mag = 1;
        Pose();
        if (layer == 5)
        {
            mag = .77f;
            Pose();
        }
        else
            FrameBone();
        Physics.SyncTransforms();
        if (Atlas(selected))
        {
            AtlasPose();
            Physics.SyncTransforms();
        }
        if (Stomach(selected))
        {
            PickModel(selected, false);
            foreach (var q in active.Where(Stomach))
                q.renderer.sharedMaterial = shades[2];
            StomachView();
        }
        var t =
            layer == 5 || Stomach(selected) || Atlas(selected)
                ? cam.WorldToViewportPoint(selected.obj.transform.TransformPoint(selected.mesh.bounds.center))
            : joint ? cam.WorldToViewportPoint(selected.obj.transform.TransformPoint(contacts[selected.id]))
                    : new Vector3(.5f, .5f, 0);
        if (selected.region == "vagus")
            t = cam.WorldToViewportPoint(selected.obj.transform.TransformPoint(contacts[selected.id]));
        RaycastHit hit = default;
        float best = float.MaxValue;
        for (int y = -40; y <= 40; y++)
            for (int x = -40; x <= 40; x++)
            {
                float d = x * x + y * y;
                if (d >= best)
                    continue;
                var ray = cam.ViewportPointToRay(t + new Vector3(x / 90f, y / 90f, 0));
                if (Physics.Raycast(ray, out var h, 60) && h.collider.gameObject == selected.obj)
                {
                    hit = h;
                    best = d;
                }
            }
        if (Stomach(selected) && hit.collider)
        {
            // Prefer a point surrounded by the same compartment to avoid its boundary.
            int margin = 0;
            for (int x = -16; x <= 16; x++)
                for (int y = -16; y <= 16; y++)
                {
                    var pos = new Vector3(.5f + x / 45f, .5f + y / 45f, 0);
                    if (!Physics.Raycast(cam.ViewportPointToRay(pos), out var h, 60) ||
                        h.collider.gameObject != selected.obj)
                        continue;
                    int radius = 0;
                    for (int d = 1; d <= 6; d++)
                    {
                        bool inside = true;
                        for (int i = 0; i < 8; i++)
                        {
                            float a = i * Mathf.PI / 4;
                            if (!Physics.Raycast(cam.ViewportPointToRay(
                                                     pos + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * d / 72f),
                                                 out var near, 60) ||
                                near.collider.gameObject != selected.obj)
                            {
                                inside = false;
                                break;
                            }
                        }
                        if (!inside)
                            break;
                        radius = d;
                    }
                    if (radius > margin)
                    {
                        hit = h;
                        margin = radius;
                    }
                }
            Debug.Log("Compartment margin " + selected.id + " " + margin);
        }
        if (selected.region == "vagus" && hit.collider)
        {
            float delta = Mathf.Abs(selected.obj.transform.InverseTransformPoint(hit.point).y -
                                    contacts[selected.id].y);
            Debug.Log("Trace section deviation " + selected.id + " " + delta);
            Check(delta < .001f);
        }
        if (!hit.collider)
            throw new System.InvalidOperationException(selected.id);
        if (layer == 1 && !Atlas(selected))
        {
            var ray = cam.ViewportPointToRay(cam.WorldToViewportPoint(hit.point));
            foreach (var bone in active.Where(p => p.layer == 0 && p.id.EndsWith(".L") &&
                                                   p.region == "pelvic-limb"))
            {
                bone.obj.SetActive(true);
                bone.renderer.sharedMaterial = shades[0];
                Physics.SyncTransforms();
                if (bone.obj.GetComponent<MeshCollider>().Raycast(ray, out var front, hit.distance + .02f))
                    bone.obj.SetActive(false);
            }
        }
        if (joint)
        {
            var projected = cam.WorldToViewportPoint(hit.point);
            float error = Vector2.Distance(t, projected);
            Debug.Log("Joint projection " + selected.id + " " + error);
            Check(error < .035f);
        }
        marks[selected.id] = selected.obj.transform.InverseTransformPoint(hit.point);
        if (Atlas(selected) && selected.region != "tissue-map")
            AtlasContext();
        Debug.Log("SystemPin|" + selected.id + "|" + hit.triangleIndex + "|" +
                  hit.barycentricCoordinate.ToString("F8") + "|" + hit.point.ToString("F6"));
    }
}
