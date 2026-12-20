using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class VetPins
{
    void MixedSession(bool timed)
    {
        // Draw from every question type, then cover species missing from the first pass.
        var pool = items.Values.Where(p => !PendingIdentification.Contains(p.id))
                       .OrderBy(_ => UnityEngine.Random.value)
                       .ToList();
        var mixed = new List<Part>();
        void TakeOne(Func<Part, bool> match)
        {
            var candidate = pool.Where(match)
                                .OrderBy(p => mixed.Any(q => q.nav == p.nav))
                                .ThenBy(p => mixed.Count(q => q.animal == p.animal))
                                .ThenBy(p => mixed.Count(q => Group(q) == Group(p)))
                                .FirstOrDefault();
            if (candidate != null)
            {
                mixed.Add(candidate);
                pool.Remove(candidate);
            }
        }
        TakeOne(p => Group(p) == 1);
        TakeOne(p => Group(p) == 3 && p.animal == 6);
        TakeOne(p => Group(p) == 4);
        TakeOne(p => Detail(p));
        TakeOne(p => Group(p) == 2);
        TakeOne(p => Group(p) == 0 && !Detail(p));
        foreach (int species in new[] { 0, 2, 3, 6, 4, 5, 7, 1 })
            if (mixed.Count < 10 && !mixed.Any(p => p.animal == species))
                TakeOne(p => p.animal == species);
        while (mixed.Count < 10 && pool.Count > 0)
            TakeOne(p => true);
        minutes = 10;
        var random = mixed
                         .OrderBy(
                             _ => UnityEngine.Random.value)
                         .ToList();
        Debug.Log("Mixed session " + string.Join(", ", random.Select(p => p.id)));
        StartDeck(random, timed);
    }
}
