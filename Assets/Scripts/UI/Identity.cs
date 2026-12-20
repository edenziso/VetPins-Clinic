using UnityEngine;
public partial class VetPins
{
    const string DoctorName = "Dr Chis";
    void Badge(Rect r)
    {
        Box(new(r.x, r.y + 2, r.width, r.height), "854919", 6);
        Box(r, "FFF2C7", 6);
        GUI.DrawTexture(new Rect(r.x + 2, r.y + 2, r.width - 4, r.height - 4), tones[0],
                        ScaleMode.StretchToFill, true, 0, new Color(1, .92f, .75f), 0, 4);
        T(r, DoctorName, Mathf.RoundToInt(r.height * .57f), "2F2315");
    }
    void ClinicSigns()
    {
        Badge(new(154, 569, 89, 34));
        Panel(new(1122, 194, 284, 105), "FFEBD2", 18);
        T(new(1130, 198, 268, 49), DoctorName, 33);
        T(new(1127, 245, 274, 45), "Veterinary Clinic", 24);
        Sprite(brand, new(484, 3, 479, 224), 630, 140, 612, 332);
        Box(new(600, 93, 237, 43), "FFE9C5", 14);
        T(new(600, 93, 237, 42), DoctorName, 30);
    }
}
