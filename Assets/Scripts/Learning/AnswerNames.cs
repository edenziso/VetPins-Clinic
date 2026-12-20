using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public partial class VetPins
{
    // The source STL labels do not unambiguously identify these subdivisions
    // or disagree with their assignment in greyhound-hindlimb.ts.
    static readonly HashSet<string> PendingIdentification =
        new() { "dog.muscular.adductor.L",
                "dog.muscular.sartorius.cranial.L",
                "dog.muscular.sartorius.caudal.L",
                "dog.muscular.flexor-digitorum-profundus-pelvic.lateral.L",
                "dog.muscular.flexor-digitorum-profundus-pelvic.medial.L",
                "dog.muscular.extensor-digitorum-longus.L",
                "dog.muscular.fibularis-longus.L" };
    static readonly Dictionary<string, HashSet<string>> acceptedNames = new();
    static readonly Dictionary<string, string> canonical = new();
    static string AnswerKey(string s)
    {
        s = Regex.Replace((s ?? "").Trim().ToLowerInvariant(), @"[()\s,]+", " ").Trim();
        s = Regex.Replace(s, @"\b(mm|m|art|aa|vv)\.\s*", "$1 ").Trim();
        return Regex.Replace(s, @"^([ctl])[\s-]+([1-7])$", "$1$2");
    }
    static void LoadAnswerNames(IEnumerable<Part> bank)
    {
        acceptedNames.Clear();
        canonical.Clear();
        foreach (var p in bank)
        {
            var key = AnswerKey(p.nav);
            canonical[p.nav] = key;
            if (!acceptedNames.ContainsKey(key))
                acceptedNames.Add(key, new() { key });
        }
        foreach (var row in Resources.Load<TextAsset>("AnswerNames").text.Trim().Split('\n'))
        {
            var names = row.Split('|');
            if (acceptedNames.TryGetValue(AnswerKey(names[0]), out var set))
                foreach (var name in names)
                    set.Add(AnswerKey(name));
        }
    }
    static bool Match(string input, string term)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;
        if (string.Equals(input, term, StringComparison.OrdinalIgnoreCase))
            return true;
        string key = AnswerKey(term), value = AnswerKey(input);
        if (!acceptedNames.TryGetValue(key, out var set))
            return value == key;
        if (set.Contains(value))
            return true;
        if (key.StartsWith("art "))
            return value == "articulatio " + key.Substring(4);
        bool plural = key.StartsWith("mm ");
        if (!plural && !key.StartsWith("m "))
            return false;
        var shortForm = plural ? "mm " : "m ";
        var full = plural ? "musculi " : "musculus ";
        if (value.StartsWith(full))
            value = value.Substring(full.Length);
        else if (value.StartsWith(shortForm))
            value = value.Substring(shortForm.Length);
        return shortForm + value == key || (value != key && set.Contains(value));
    }
}
