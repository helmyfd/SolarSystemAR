// InfoPanelController.cs
// Mengisi halaman Info ringkas (dibuka dari AR view) dengan data planet aktif.
// Pasang di InfoPanel. Drag elemen Text (TextMeshPro) dan Image ke slot Inspector.
// Membutuhkan paket TextMeshPro (Window > TextMeshPro > Import TMP Essentials).

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanelController : MonoBehaviour
{
    [Header("Teks")]
    public TMP_Text nameText;
    public TMP_Text subText;
    public TMP_Text diameterText;
    public TMP_Text distanceText;
    public TMP_Text moonsText;
    public TMP_Text factText;

    [Header("Gambar")]
    public Image planetIcon;

    // Dipanggil otomatis setiap panel dinyalakan
    void OnEnable()
    {
        var p = PlanetState.Current;
        if (p == null) return;

        if (nameText)     nameText.text = p.planetName;
        if (subText)      subText.text = p.subtitle;
        if (diameterText) diameterText.text = p.diameter;
        if (distanceText) distanceText.text = p.distance;
        if (moonsText)    moonsText.text = p.moons;
        if (factText)     factText.text = (p.facts != null && p.facts.Length > 0) ? p.facts[0] : "";
        if (planetIcon && p.thumbnail) planetIcon.sprite = p.thumbnail;
    }
}
