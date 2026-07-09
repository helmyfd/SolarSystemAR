// GalleryController.cs
// Membuat daftar kartu planet di galeri. Ketuk kartu untuk membuka laporan lengkap.
// Pasang di GalleryPanel. Isi array planets (8 PlanetData), cardPrefab, dan grid (parent).
//
// Struktur cardPrefab yang diharapkan (nama child harus sama):
//   Card (punya Button)
//   ├── Icon  (Image)
//   └── Name  (TMP_Text)

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GalleryController : MonoBehaviour
{
    [Tooltip("Isi dengan 8 PlanetData")]
    public PlanetData[] planets;

    [Tooltip("Prefab kartu planet")]
    public GameObject cardPrefab;

    [Tooltip("Parent tempat kartu dibuat (punya Grid Layout Group)")]
    public Transform grid;

    private bool built = false;

    void Start()
    {
        Build();
    }

    void Build()
    {
        if (built) return;
        built = true;

        foreach (var p in planets)
        {
            var card = Instantiate(cardPrefab, grid);

            var icon = card.transform.Find("Icon");
            if (icon && p.thumbnail)
                icon.GetComponent<Image>().sprite = p.thumbnail;

            var nameT = card.transform.Find("Name");
            if (nameT)
                nameT.GetComponent<TMP_Text>().text = p.planetName;

            var captured = p; // penting: kunci variabel loop
            var btn = card.GetComponent<Button>();
            if (btn)
            {
                btn.onClick.AddListener(() =>
                {
                    PlanetState.Current = captured;
                    if (ScreenManager.Instance != null)
                        ScreenManager.Instance.GoReport();
                });
            }
        }
    }
}
