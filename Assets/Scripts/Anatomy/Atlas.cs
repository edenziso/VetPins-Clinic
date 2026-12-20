using System.Linq;
using UnityEngine;
public partial class VetPins
{
    bool Atlas(Part p) => p.fidelity == "MRI" || p.fidelity == "path";
    void AtlasContext()
    {
        // Remove occluding labels rather than moving the target away from its source mesh.
        var eye = cam.ViewportPointToRay(
            cam.WorldToViewportPoint(selected.obj.transform.TransformPoint(marks[selected.id])));
        var dist = Vector3.Distance(eye.origin, selected.obj.transform.TransformPoint(marks[selected.id]));
        foreach (var other in active.Where(q => q != selected && q.region == selected.region))
        {
            other.obj.SetActive(true);
            other.renderer.sharedMaterial = shades[5];
            Physics.SyncTransforms();
            if (other.obj.GetComponent<MeshCollider>().Raycast(eye, out var h, dist + .025f))
                other.obj.SetActive(false);
        }
        Physics.SyncTransforms();
    }
    void AtlasPose()
    {
        orbit = 0;
        tilt = 0;
        mag = 1;
        pan = Vector2.zero;
        if (selected.fidelity == "path" ||
            (selected.region == "equine-atlas" || selected.region == "cornell-horse" ||
             selected.region == "illinois-piglet"))
        {
            Bounds box = selected.mesh.bounds;
            foreach (var p in active.Where(p => p.region == selected.region))
                box.Encapsulate(p.mesh.bounds);
            center = box.center;
            fit = box.extents.magnitude * 1.1f;
            mag = (selected.region == "equine-atlas" || selected.region == "cornell-horse" ||
                   selected.region == "illinois-piglet")
                      ? Mathf.Min(1.5f, 1.34f * fit / box.size.y, 2.04f * fit / box.size.x)
                      : .73f;
        }
        Pose();
        if (selected.region == "tissue-map")
        {
            FrameBone();
            mag *= .92f;
            Pose();
        }
    }
}
