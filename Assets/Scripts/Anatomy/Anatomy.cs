using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using R = UnityEngine.Rect;
using V = UnityEngine.Vector2;

public partial class VetPins
{
    readonly string[] speciesIds = { "dog", "pig", "horse", "cow", "cat", "mini", "swine", "piglet" },
                      speciesHe = { "Dog", "Wild boar", "Horse", "Cattle",
                                    "Cat", "Minipig",   "Pig",   "Piglet" };
    readonly string[] systems = { "skeletal", "muscular", "visceral", "integumentary", "joint", "nerve" },
                      layersHe = { "Skeleton", "Muscles", "Organs", "Exterior" };
    class Part
    {
        public string id, nav, region, fidelity, family, suffix;
        public int animal, layer;
        public GameObject obj;
        public Mesh mesh;
        public MeshRenderer renderer;
        public string Label => nav +
                               (region == "cornell-horse"  ? " · Cornell"
                                : region == "equine-atlas" ? " · Turone"
                                                           : "") +
                               (suffix.Length == 0 ? "" : "  ·  " + suffix.ToUpperInvariant());
    }
    Dictionary<string, Part> parts = new();
    Dictionary<GameObject, Part> hits = new();
    List<Part> active = new();
    Transform world;
    Material[] shades;
    int loaded = -1, animal, layer, region;
    Part selected;
    bool isolate, spin, context, credits, GUIFocus;
    string query = "", courseTerm = "";
    V listScroll, creditScroll, dragStart;
    string[][] creditLines;
    float orbit = 90, tilt = 6, mag = 1;
    Vector3 center;
    float fit;
    void Catalog()
    {
        foreach (var line in Rows("Anatomy/packs"))
        {
            var row = line.Split('|');
            packs.Add(row[0], row);
        }
        world = new GameObject("Comparative anatomy").transform;
        shades = new[] { "E9CC9F", "B34437", "CD7565", "D4B58C", "FFC93F", "5D777A", "9D352F",
                         "E07D65", "8C797A", "A36B41", "DBA475", "EBAB8C", "49879A", "BD5350" }
                     .Select(c =>
                             {
                                 var m = new Material(surface) { color = C(c) };
                                 m.SetFloat("_Glossiness", .19f);
                                 return m;
                             })
                     .ToArray();
        foreach (string row in Rows("Anatomy/catalog"))
        {
            var v = row.Trim().Split('|');
            var ids = v[0].Split('.');
            var p = new Part { id = v[0],
                               nav = v[1],
                               region = v[2],
                               fidelity = v[3],
                               family = ids[2],
                               suffix = string.Join(" ", ids.Skip(3)),
                               animal = Array.IndexOf(speciesIds, ids[0]),
                               layer = Array.IndexOf(systems, ids[1]) };
            parts.Add(p.id, p);
        }
        creditLines =
            Rows("Anatomy/credits").Select(l => l.Split('|').Select(x => x.Trim()).ToArray()).ToArray();
    }
    string loadedPack, requestedPack;
    Action onReady;
    float waitFrom;
    bool retry;
    UnityEngine.Networking.UnityWebRequest download;
    readonly Dictionary<string, string[]> packs = new();
    string Pack(Part p) => speciesIds[p.animal] + "-" + Group(p);
    bool Fetch(Part p, Action resume)
    {
        string key = Pack(p);
        if (key == loadedPack)
            return false;
        if (requestedPack == null)
        {
            requestedPack = key;
            onReady = resume;
            waitFrom = Time.unscaledTime;
            StartCoroutine(DownloadPack());
        }
        return true;
    }
    System.Collections.IEnumerator DownloadPack()
    {
        retry = false;
        var row = packs[requestedPack];
        var url = new Uri(new Uri(Application.absoluteURL), "models/" + row[1]).AbsoluteUri;
        using (var req = UnityEngine.Networking.UnityWebRequest.Get(url))
        {
            download = req;
            req.timeout = 90;
            yield return req.SendWebRequest();
            download = null;
            var bytes = req.result == UnityEngine.Networking.UnityWebRequest.Result.Success
                            ? req.downloadHandler.data
                            : null;
            if (bytes == null || bytes.Length != int.Parse(row[2]))
            {
                Debug.LogWarning("Model download failed " + requestedPack + " " + req.error);
                retry = true;
                yield break;
            }
            LoadAnimal(Array.IndexOf(speciesIds, requestedPack.Split('-')[0]), bytes);
        }
        loadedPack = requestedPack;
        requestedPack = null;
        var resume = onReady;
        onReady = null;
        float delay = Time.unscaledTime - waitFrom;
        if (screen == 9)
            end += delay;
        if (screen == 8 || screen == 9)
            elapsedStart += delay;
        resume();
    }
    void LoadingModel()
    {
        Stage();
        Panel(new(410, 288, 620, 232));
        T(new(430, 311, 580, 52),
          retry ? "Model download interrupted"
                : "Loading " + speciesHe[Array.IndexOf(speciesIds, requestedPack.Split('-')[0])] + " · " +
                      groups[int.Parse(requestedPack.Split('-')[1])],
          26);
        if (retry)
        {
            if (Btn(475, 403, 230, 58, "Retry", 1))
                StartCoroutine(DownloadPack());
            if (Btn(735, 403, 230, 58, "Home", 0))
            {
                requestedPack = null;
                onReady = null;
                retry = false;
                Go(0);
            }
        }
        else
        {
            float progress = download == null ? 0 : Mathf.Clamp01(download.downloadProgress);
            Box(new(470, 398, 500, 18), "D8C8B5", 9);
            Box(new(470, 398, Mathf.Max(15, 500 * progress), 18), "458639", 9);
            T(new(452, 438, 536, 42), screen == 9 ? "Exam timer paused" : "Preparing the 3D view", 18);
        }
    }
    void LoadAnimal(int number, byte[] packed)
    {
        world.gameObject.SetActive(false);
        foreach (var p in active)
        {
            p.obj.SetActive(false);
            Destroy(p.obj);
            Destroy(p.mesh);
            p.obj = null;
            p.mesh = null;
            p.renderer = null;
        }
        active.Clear();
        hits.Clear();

        using (var br = new BinaryReader(new MemoryStream(packed)))
        {
            int count = br.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                var id = System.Text.Encoding.UTF8.GetString(br.ReadBytes(br.ReadInt32())).Split('|')[0];
                var p = parts[id];
                var nv = br.ReadInt32();
                var ni = br.ReadInt32();
                var vertices = new Vector3[nv];
                var faces = new int[ni];
                for (int j = 0; j < nv; j++)
                    vertices[j] = new(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                Buffer.BlockCopy(br.ReadBytes(ni * 4), 0, faces, 0, ni * 4);
                var mesh = new Mesh { name = id, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                mesh.vertices = vertices;
                mesh.triangles = faces;
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                var obj = new GameObject(id);
                obj.transform.SetParent(world, false);
                obj.AddComponent<MeshFilter>().sharedMesh = mesh;
                p.renderer = obj.AddComponent<MeshRenderer>();
                p.mesh = mesh;
                p.obj = obj;
                obj.AddComponent<MeshCollider>().sharedMesh = mesh;
                hits.Add(obj, p);
                active.Add(p);
            }
        }
        loaded = number;
        Debug.Log("VetPins meshes loaded: " + speciesIds[number] + " " + active.Count);
    }
    void PickModel(Part p, bool solo, bool reset = true)
    {
        if (screen == 1 && Stomach(p) && p != selected)
            solo = false;
        if (screen == 1 && p.fidelity == "path" && selected != p)
            solo = false;
        if (Fetch(p, () => PickModel(p, solo, reset)))
            return;
        animal = p.animal;
        layer = p.layer;
        selected = p;
        isolate = solo;
        if (reset)
        {
            ResetPointer();
            mag = 1;
            orbit = p.id.EndsWith(".R") ? 74 : -74;
            tilt = 7;
            pan = V.zero;
        }
        bool first = true;
        Bounds box = new();
        foreach (var q in active)
        {
            bool show = solo ? q == p : q.layer == layer;
            if (layer == 5)
                show = q.layer == 5;
            if (!solo && layer == 1)
                show = q == p || (q.layer == 0 && q.id.EndsWith(".L") && q.region == "pelvic-limb");
            if (!solo && p.fidelity == "path")
                show = q.region == p.region;
            if (!solo && layer == 2)
                show = q.layer == 2 && q.region == p.region;
            q.obj.SetActive(show);
            if (!show)
                continue;
            int k = q.layer == 4 ? 0 : q.layer == 5 ? 4 : q.layer;
            if (q.layer == 1)
                k = 6 + active.IndexOf(q) / 2 % 2;
            if (q.layer == 2)
                k = q.region == "nervous" ? 11 : q.id.Contains("ven") ? 12 : 13;
            if (layer == 5)
                k = screen == 1 && q == p ? 7 : 4;
            if (q.layer != layer)
                k = 0;
            if (q == p && !solo && layer != 1 && p.family != "skin")
                k = 4;
            if (Atlas(p))
                k = q == p ? (p.layer == 1 ? 4 : 11) : 5;
            q.renderer.sharedMaterial = shades[k];
            if (first)
            {
                box = q.mesh.bounds;
                first = false;
            }
            else
                box.Encapsulate(q.mesh.bounds);
        }
        center = box.center;
        fit = Max(.001f, box.extents.magnitude * (solo ? 1.08f : .94f));
        if (!solo)
            fit = Max(fit, Max(box.extents.y, box.extents.z) * 1.1f);
        Pose();
        if (screen == 1 && reset)
        {
            orbit = p.layer == 5 ? 0 : p.id.EndsWith(".R") ? 90 : -90;
            tilt = 0;
            if (p.family == "scapula" && !p.id.EndsWith(".R"))
                manual = Quaternion.AngleAxis(-9, Vector3.forward);
            if (!solo)
            {
                mag = .64f;
                Pose();
            }
            else if (layer != 5)
                FrameBone();
            else
            {
                mag = .65f;
                Pose();
            }
            if (!solo && Stomach(p))
                StomachView();
            if (Atlas(p))
            {
                orbit = 0;
                tilt = 0;
                if (solo)
                    FrameBone();
                Pose();
            }
        }
    }
    // Bone coordinates are metres. Fit the camera to the specimen without resizing its mesh.
    // Other packs retain their original display normalization (some use atlas voxel space).
    float ViewUnit => layer == 0 ? fit / 3f : 1f;

    void Pose()
    {
        world.gameObject.SetActive(true);
        cam.enabled = true;
        var rot = manual * Quaternion.Euler(tilt, orbit, 0);
        float scale = layer == 0 ? 1f : 3f / fit;
        world.localScale = Vector3.one * scale;
        world.rotation = rot;
        world.position = -(rot * center) * scale;
        cam.transform.position = new(-pan.x * .01f * ViewUnit / mag, pan.y * .01f * ViewUnit / mag, -12);
        cam.orthographicSize = 3f * ViewUnit / mag;
    }
}
