using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using R = UnityEngine.Rect;
using V = UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class VetPins : MonoBehaviour
{
    public Shader surface;
    const string dark = "193D31", light = "FFF2DE", green = "466956", mint = "CDE4CA", gold = "FFC053",
                 red = "B73B33", white = "FFFAF1";
    Texture2D[] art;
    Texture2D dog, englishHome;
    Font font, clinicFont;
    bool inList;
    float end, started, spent, zoom = 1;
    V pan, scroll;
    bool revealed, exam, correct, muted;
    AudioSource source;
    AudioClip good, bad;

#if UNITY_WEBGL && !UNITY_EDITOR
    string prefix = "vp2.";
#else
    string prefix =
        System.Environment.GetCommandLineArgs().Contains("-vetTest") ? "audit." + Guid.NewGuid() : "vp2.";
#endif

    int xp => Get("xp");
    string[] Rows(string n) => Resources.Load<TextAsset>(n).text.Trim().Split('\n');
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        Debug.Log("VetPins startup");
#if UNITY_WEBGL && !UNITY_EDITOR
        font = clinicFont = quizFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Arial Hebrew", "Helvetica" }, 32);
        quizFont = Font.CreateDynamicFontFromOSFont(new[] { "Avenir Next", "Helvetica Neue", "Arial" }, 36);
        clinicFont = Font.CreateDynamicFontFromOSFont(
            new[] { "Avenir Next Condensed", "AvenirNextCondensed-Bold", "Helvetica Neue", "Arial" }, 36);
#endif
        quizFont = Resources.Load<Font>("ClinicType");
        Debug.Log("Clinic UI typeface " + string.Join(",", clinicFont.fontNames));
        muted = Get("mute") == 1;
        source = gameObject.AddComponent<AudioSource>();
        gameObject.AddComponent<AudioListener>();
        good = Tone(620);
        bad = Tone(245);
        art = new[] { Resources.Load<Texture2D>("Clinic") };
        InitModel();
        Catalog();
        LoadKeys();
        Debug.Log("VetPins ready");
#if UNITY_WEBGL && !UNITY_EDITOR

#else
        var args = Environment.GetCommandLineArgs();
        int ai = Array.IndexOf(args, "-vetTest");
        if (ai > 0)
            StartCoroutine(Audit(args[ai + 1]));
#endif
    }
    AudioClip Tone(int hz)
    {
        var a = AudioClip.Create("note", 8800, 1, 44100, false);
        var b = new float[8800];
        for (int i = 0; i < b.Length; i++)
            b[i] = .13f * Sin(i * hz * .00014248f * (i > 4400 ? 1.5f : 1)) * Sin(PI * (i % 4400) / 4400f);
        a.SetData(b, 0);
        return a;
    }
    string H(string s) => s;
    Color C(string c) => ColorUtility.TryParseHtmlString("#" + c, out var v) ? v : Color.white;
    void Box(R r, string c, int rad = 18) => GUI.DrawTexture(r, Texture2D.whiteTexture,
                                                             ScaleMode.StretchToFill, true, 0, C(c), 0, rad);
    Font quizFont;
    void T(R r, string s, int size = 24, string c = dark, bool rtl = false)
    {
        if (screen != -1)
            size = Mathf.RoundToInt(size * (size < 24 ? 1.19f : screen > 0 ? 1.17f : 1.12f));
        bool useClinic =
            screen >= 0 && quizFont != null && s.All(ch => ch < 128 || quizFont.HasCharacter(ch));
        var style =
            new GUIStyle(GUI.skin.label) { font = screen == -1 ? font
                                                  : useClinic  ? quizFont
                                                               : clinicFont,
                                           fontSize = size,
                                           fontStyle = useClinic ? FontStyle.Normal : FontStyle.Bold,
                                           alignment = rtl ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                                           wordWrap = true,
                                           padding = new RectOffset(4, 4, 1, 1) };
        style.normal.textColor = C(c);

        float widthScale = screen < 0 || inList ? 1f : useClinic ? .94f : screen > 0 ? .865f : 1.11f;
        if (widthScale != 1f)
        {
            r.x /= widthScale;
            r.width /= widthScale;
        }
        while (style.fontSize > 13 && (style.CalcHeight(new GUIContent(s), r.width) > r.height ||
                                       s.Split('\n').Any(x => x.Length > 0 && !x.Contains(" ") &&
                                                              style.CalcSize(new GUIContent(x)).x > r.width)))
            style.fontSize--;
        if (screen == -1 || inList)
        {
            GUI.Label(r, s, style);
            return;
        }
        // Rasterize dynamic labels at the display pixel scale.
        var matrix = GUI.matrix;
        float k = Mathf.Max(1f, matrix.m00);
        GUI.matrix = matrix * Matrix4x4.Scale(new(widthScale / k, 1 / k, 1));
        style.fontSize = Mathf.RoundToInt(style.fontSize * k);
        Rect textBox = new(r.x * k, r.y * k, r.width * k, r.height * k);
        GUI.Label(textBox, s, style);
        if (!useClinic && size >= 24 && style.normal.textColor.a > .9f)
        {
            textBox.x += Mathf.Max(.65f, k * (screen > 0 ? 1.15f : .67f));
            GUI.Label(textBox, s, style);
        }
        GUI.matrix = matrix;
    }
    void OnGUI()
    {
        if (art == null)
            return;

        float s = Min(Screen.width / 1440f, Screen.height / 810f);
        GUI.matrix = Matrix4x4.TRS(new((Screen.width - 1440 * s) / 2, (Screen.height - 810 * s) / 2, 0),
                                   Quaternion.identity, new(s, s, 1));
        Box(new(0, 0, 1440, 810), dark, 0);
        if (requestedPack != null)
        {
            LoadingModel();
            return;
        }
        Clinic();
    }
    string Field(R r, string value)
    {
        Box(r, white, 12);
        var st = new GUIStyle(GUI.skin.textField) { font = clinicFont, fontSize = 28,
                                                    alignment = TextAnchor.MiddleCenter };
        foreach (var a in new[] { st.normal, st.hover, st.focused, st.active })
        {
            a.background = null;
            a.textColor = C(dark);
        }
        return GUI.TextField(r, value, 95, st);
    }
    Camera cam;
    RenderTexture rt;
    bool dragging;
    void InitModel()
    {
        var back = gameObject.AddComponent<Camera>();
        back.cullingMask = 0;
        back.clearFlags = CameraClearFlags.SolidColor;
        back.backgroundColor = C("0D1B20");
        cam = new GameObject("Specimen camera").AddComponent<Camera>();
        cam.transform.position = new(0, 0, -12);
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.clear;
        rt = new RenderTexture(1280, 1280, 24) { antiAliasing = 1 };
        cam.targetTexture = rt;
        var lamp = new GameObject("Key").AddComponent<Light>();
        lamp.type = LightType.Directional;
        lamp.transform.rotation = Quaternion.Euler(45, -44, 0);
        lamp.intensity = 1.02f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = C("8D8480");
    }
}