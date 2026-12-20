using UnityEngine;
using System;
using System.Linq;
public partial class VetPins
{
    bool external;
    int libraryFrom;
    string research;
    readonly string[] publications = { "PubMed", "Canine MRI Atlas", "Canine Planar Anatomy",
                                       "MSD Veterinary Manual" };
    readonly string[] descriptions = { "Search veterinary literature", "University of Minnesota  ·  MRI",
                                       "University of Minnesota  ·  Sections",
                                       "Musculoskeletal system in animals" };
    readonly string[] links = {
        "https://pubmed.ncbi.nlm.nih.gov/?term=", "https://vanat.ahc.umn.edu/mriK9Atlas/",
        "https://vanat.ahc.umn.edu/cadavSlabs/",
        "https://www.msdvetmanual.com/musculoskeletal-system/musculoskeletal-system-introduction/" +
        "overview-of-the-musculoskeletal-system-in-animals"
    };
    void OpenLibrary()
    {
        external = false;
        libraryFrom = screen;
        research = screen == 10 && question.layer > 0 ? question.nav : screen == 7 ? query : "";
        Go(15);
    }
    void ReturnLibrary()
    {
        Go(libraryFrom);
        if (screen == 10)
            Show(index);
        if (screen == 7)
            query = research;
    }
    void LibraryPage()
    {
        Header();
        if (screen != 15)
            return;
        Panel(new(390, 190, 970, 515));
        Title("Veterinary Library", 0, 580, 139, 595);
        if (Btn(430, 235, 235, 57, external ? "Web sources ›" : "Study notes ›", 3, 19))
        {
            external = !external;
            scroll = Vector2.zero;
        }
        research = Field(new(681, 235, 628, 57), research);
        if (!external)
        {
            var entries =
                facts.Values
                    .Where(r => (speciesHe[parts[r[0]].animal] + " " + parts[r[0]].nav + " " + r[1] + " " +
                                 parts[r[0]].region)
                                    .IndexOf(research.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            if (entries.Count == 0)
                T(new(450, 368, 830, 83), "No matches. Clear the search or switch to web sources.", 21);
            Part open = null;
            inList = true;
            scroll = GUI.BeginScrollView(new Rect(425, 306, 897, 308), scroll,
                                         new Rect(0, 0, 862, entries.Count * 102));
            for (int i = 0; i < entries.Count; i++)
            {
                var row = entries[i];
                var p = parts[row[0]];
                int y = i * 102;
                Box(new(0, y, 857, 96), "FFFAEF", 20);
                T(new(13, y + 4, 275, 53), p.nav, 18, dark, true);
                T(new(13, y + 58, 275, 30), speciesHe[p.animal] + " • " + row[2], 14, green, true);
                T(new(293, y, 415, 96), row[1], 17, dark, true);
                if (Btn(724, y + 21, 113, 52, "3D", 1, 20))
                    open = p;
            }
            GUI.EndScrollView();
            inList = false;
            if (open != null)
            {
                Go(1, open);
                return;
            }
        }
        else
            for (int i = 0; i < 4; i++)
            {
                int y = 310 + i * 78;
                Box(new(424, y, 900, 70), "FFFAEF", 26);
                T(new(443, y, 355, 70), publications[i], 22, dark, true);
                T(new(796, y, 370, 70), descriptions[i], 17, dark, true);
                if (Btn(1175, y + 10, 131, 50, i == 0 ? "Search" : "Open", 3, 19))
                    Application.OpenURL(
                        links[i] +
                        (i == 0 ? Uri.EscapeDataString("veterinary anatomy " + research.Trim()) : ""));
            }
        T(new(436, 631, 538, 52),
          external ? "External resources open in your browser."
                   : "Offline • Comparative anatomy • Search by term or function",
          17);
        if (Btn(1010, 627, 286, 56, libraryFrom == 10 ? "Back to review" : "Back", 1, 21))
            ReturnLibrary();
    }
    void ReviewPage()
    {
        bool ok = Right(index), blank = string.IsNullOrWhiteSpace(answers[index]);
        Face(new(1035, 216, 361, 60), ok ? 1 : 3, 30);
        T(new(1035, 216, 361, 60), ok ? "Correct" : blank ? "Unanswered" : "Incorrect", 26, white);
        T(new(1030, 290, 368, 38), "Correct answer", 17, green, true);
        T(new(1030, 328, 368, 67), question.nav, 26, dark, true);
        Box(new(1034, 403, 361, 2), "D9C4AA");
        T(new(1030, 413, 368, 37), "Your answer", 17, dark, true);
        T(new(1030, 451, 368, 58), blank ? "Skipped" : answers[index], 22, ok ? green : "8A3F2B", true);
        Box(new(1034, 514, 361, 2), "D9C4AA");
        T(new(1030, 526, 368, 37), "Explanation", 19, dark, true);
        T(new(1030, 562, 368, 123), ExplainPin() + "\n" + Clue(question), 17, dark, true);
        if (Btn(412, 722, 205, 61, "Results", 0, 23))
        {
            Go(11);
            return;
        }
        if (ActionCard(new(633, 722, 245, 61), 0, "Library", 0, 22))
        {
            OpenLibrary();
            return;
        }
        if (index > 0 && Btn(894, 722, 192, 61, "‹  Back", 0, 23))
        {
            Show(index - 1);
            return;
        }
        if (Btn(1102, 719, 299, 67, index + 1 < deck.Count ? "Next question  ›" : "Finish review", 1, 24))
        {
            if (index + 1 < deck.Count)
                Show(index + 1);
            else
                Go(11);
        }
    }
}
