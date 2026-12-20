using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;
public partial class VetPins
{
    [Serializable]
    class Value
    {
        public string key, text;
        public int number;
    }
    [Serializable]
    class Attempt
    {
        public string[] ids, answers, choices;
        public bool[] flags;
        public int index, known;
        public bool exam, feedback;
        public float remaining, elapsed;
    }
    [Serializable]
    class Profile
    {
        public int version = 1;
        public Value[] values;
        public Attempt attempt;
    }
    [DllImport("__Internal")]
    static extern void ClinicAccount(string snapshot);
    [DllImport("__Internal")]
    static extern void ClinicSave(string snapshot);
    Dictionary<string, Value> profile;
    Attempt paused;
    [HideInInspector]
    public bool accountsEnabled;
    bool accountOpen, dirty, readyToSync;
    float nextClock;
    int Get(string key, int fallback = 0) => profile == null ? PlayerPrefs.GetInt(prefix + key, fallback)
                                             : profile.TryGetValue(key, out var v) ? v.number
                                                                                   : fallback;
    string ReadText(string key, string fallback = "") => profile == null
                                                             ? PlayerPrefs.GetString(prefix + key, fallback)
                                                         : profile.TryGetValue(key, out var v) ? v.text
                                                                                               : fallback;
    void Save(string key, int value)
    {
        if (profile == null)
            PlayerPrefs.SetInt(prefix + key, value);
        else
        {
            profile[key] = new Value { key = key, number = value };
            dirty = true;
        }
    }
    void WriteText(string key, string value)
    {
        if (ReadText(key, null) == value)
            return;
        if (profile == null)
            PlayerPrefs.SetString(prefix + key, value);
        else
        {
            profile[key] = new Value { key = key, text = value };
            dirty = true;
        }
    }
    Value[] LocalData()
    {
        var data = new List<Value>();
        void Number(string key)
        {
            if (PlayerPrefs.HasKey(prefix + key))
                data.Add(new Value { key = key, number = Get(key) });
        }
        void TextValue(string key)
        {
            if (PlayerPrefs.HasKey(prefix + key))
                data.Add(new Value { key = key, text = ReadText(key) });
        }
        foreach (var key in
                 "best chain correct day duration mute noHints passed sessions streak total xp".Split(' '))
            Number(key);
        for (int i = 0; i < 5; i++)
            TextValue("history" + i);
        TextValue("last");
        var fields = "due flag miss run seen skip weak".Split(' ');
        foreach (var id in items.Keys)
        {
            foreach (var field in fields)
                Number(field + id);
            TextValue("confused" + id);
        }
        return data.ToArray();
    }
    void OpenAccount()
    {
        if (!accountsEnabled)
        {
            OpenProfile("guest");
            return;
        }
        if (accountOpen)
            return;
        accountOpen = true;
        WebGLInput.captureAllKeyboardInput = false;
        ClinicAccount(profile == null ? JsonUtility.ToJson(new Profile { values = LocalData() }) : "");
    }
    [Preserve]
    public void OpenProfile(string json)
    {
        accountOpen = false;
        WebGLInput.captureAllKeyboardInput = true;
        if (json == "cancel")
            return;
        if (json != "guest")
        {
            var data = JsonUtility.FromJson<Profile>(json);
            profile = data.values.ToDictionary(v => v.key);
            paused = data.attempt;
            if (paused != null && (paused.ids == null || paused.ids.Length == 0 ||
                                   paused.ids.Any(id => !items.ContainsKey(id))))
                paused = null;
        }
        readyToSync = true;
        plan = null;
        muted = Get("mute") == 1;
        if (!parts.ContainsKey(ReadText("last", "dog.skeletal.scapula.L")))
            WriteText("last", "dog.skeletal.scapula.L");
        Go(0);
    }
    void Capture()
    {
        if (profile == null || scored || !(screen == 8 || screen == 9) || deck == null || deck.Count == 0)
            return;
        var now = requestedPack == null ? Time.unscaledTime : waitFrom;
        paused = new Attempt { ids = deck.Select(x => x.id).ToArray(),
                               choices = options.Select(x => string.Join("|", x)).ToArray(),
                               answers = answers.ToArray(),
                               flags = flags.ToArray(),
                               known = known,
                               index = index,
                               exam = exam,
                               feedback = !exam && (revealed || restoreFeedback),
                               remaining = Mathf.Max(0, end - now),
                               elapsed = Mathf.Max(0, now - elapsedStart) };
        nextClock = Time.unscaledTime + 15;
        dirty = true;
    }
    bool restoreFeedback;
    void Resume()
    {
        var a = paused;
        StartDeck(a.ids.Select(id => items[id]).ToList(), a.exam, a);
    }
    void LateUpdate()
    {
        if (profile == null || !readyToSync)
            return;
        if (screen == 8 || screen == 9)
        {
            if (paused == null || paused.index != index ||
                paused.feedback != (!exam && (revealed || restoreFeedback)) ||
                paused.flags[index] != flags[index] ||
                (paused.answers[index] ?? "") != (answers[index] ?? "") || Time.unscaledTime >= nextClock ||
                dirty)
                Capture();
        }
        if (!dirty)
            return;
        dirty = false;
        ClinicSave(JsonUtility.ToJson(new Profile { values = profile.Values.ToArray(), attempt = paused }));
    }
    void OnApplicationPause(bool pause)
    {
        if (pause && profile != null)
        {
            Capture();
            LateUpdate();
        }
    }
}
