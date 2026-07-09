// MarkerController.cs
// Menampilkan daftar marker tiap planet dan menyimpannya sebagai PNG.
// Pasang di MarkerPanel. Isi array planets, rowPrefab, dan list (parent).
//
// Struktur rowPrefab yang diharapkan (nama child harus sama):
//   Row
//   ├── Preview     (Image)
//   ├── Name        (TMP_Text)
//   ├── Id          (TMP_Text)
//   └── DownloadBtn (Button)
//
// PENTING: pada tiap sprite markerImage, centang Read/Write Enabled di Inspector
// (klik gambar > Advanced > Read/Write) agar EncodeToPNG berfungsi.

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class MarkerController : MonoBehaviour
{
    [Tooltip("Isi dengan 8 PlanetData")]
    public PlanetData[] planets;

    [Tooltip("Prefab baris marker")]
    public GameObject rowPrefab;

    [Tooltip("Parent tempat baris dibuat")]
    public Transform list;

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
            var row = Instantiate(rowPrefab, list);

            var prev = row.transform.Find("Preview");
            if (prev && p.markerImage)
                prev.GetComponent<Image>().sprite = p.markerImage;

            var nameT = row.transform.Find("Name");
            if (nameT) nameT.GetComponent<TMP_Text>().text = p.planetName;

            var idT = row.transform.Find("Id");
            if (idT) idT.GetComponent<TMP_Text>().text = p.markerId;

            var captured = p;
            var btn = row.transform.Find("DownloadBtn");
            if (btn)
                btn.GetComponent<Button>().onClick.AddListener(() => SaveMarker(captured));
        }
    }

    void SaveMarker(PlanetData p)
    {
        if (p.markerImage == null)
        {
            Debug.LogWarning("Marker image kosong untuk " + p.planetName);
            return;
        }

        Texture2D tex = p.markerImage.texture;
        byte[] png = tex.EncodeToPNG();
        string path = Path.Combine(Application.persistentDataPath,
                                   "marker-" + p.planetName + ".png");
        File.WriteAllBytes(path, png);
        Debug.Log("Marker disimpan ke: " + path);

        // Untuk menyimpan langsung ke Galeri foto HP atau membuka menu Share,
        // gunakan plugin gratis NativeGallery / NativeShare dari GitHub.
    }
}
