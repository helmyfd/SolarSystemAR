// ReportController.cs
// Mengisi halaman laporan lengkap dengan seluruh data planet aktif.
// Pasang di ReportPanel. Drag semua elemen Text (TextMeshPro) dan Image ke slot Inspector.

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReportController : MonoBehaviour
{
    [Header("Header")]
    public TMP_Text nameText;
    public TMP_Text subText;
    public Image planetIcon;

    [Header("Deskripsi")]
    public TMP_Text overviewText;
    public TMP_Text atmosphereText;

    [Header("Karakteristik fisik")]
    public TMP_Text diameterText;
    public TMP_Text distanceText;
    public TMP_Text gravityText;
    public TMP_Text tempText;
    public TMP_Text dayText;
    public TMP_Text orbitText;
    public TMP_Text moonsText;
    public TMP_Text typeText;

    [Header("Fakta")]
    public TMP_Text factsText;

    void OnEnable()
    {
        var p = PlanetState.Current;
        if (p == null) return;

        if (nameText)       nameText.text = p.planetName;
        if (subText)        subText.text = p.subtitle;
        if (overviewText)   overviewText.text = p.overview;
        if (atmosphereText) atmosphereText.text = p.atmosphere;

        if (diameterText) diameterText.text = p.diameter;
        if (distanceText) distanceText.text = p.distance;
        if (gravityText)  gravityText.text = p.gravity;
        if (tempText)     tempText.text = p.temperature;
        if (dayText)      dayText.text = p.dayLength;
        if (orbitText)    orbitText.text = p.orbitPeriod;
        if (moonsText)    moonsText.text = p.moons;
        if (typeText)     typeText.text = p.type;

        if (factsText)
        {
            string f = "";
            if (p.facts != null)
                foreach (var fact in p.facts)
                    f += "\u2022 " + fact + "\n"; // bullet point
            factsText.text = f;
        }

        if (planetIcon && p.thumbnail)
            planetIcon.sprite = p.thumbnail;
    }
}
