// ARPanelController.cs
// Menjaga PlanetLabel & PlanetPreview di ARPanel selalu sesuai planet yang lagi di-track.
// Pasang di object ARPanel. Drag PlanetLabel (TMP_Text) dan PlanetPreview (Image) ke slot Inspector.

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ARPanelController : MonoBehaviour
{
    [Header("Referensi UI ARPanel")]
    public TMP_Text planetLabel;
    public Image planetPreview;

    private PlanetData lastShown;

    void OnEnable()
    {
        lastShown = null; // paksa refresh begitu panel dibuka
        Refresh();
    }

    void Update()
    {
        // Terus dicek selama ARPanel aktif, supaya kalau planet berubah
        // (ganti marker) saat panel masih terbuka, label & gambar ikut update.
        Refresh();
    }

    void Refresh()
    {
        var p = PlanetState.Current;
        if (p == null || p == lastShown) return;

        lastShown = p;

        if (planetLabel) planetLabel.text = p.planetName;
        if (planetPreview && p.thumbnail) planetPreview.sprite = p.thumbnail;
    }
}