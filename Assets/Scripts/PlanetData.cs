// PlanetData.cs
// Struktur data satu planet berbasis ScriptableObject.
// Cara buat asset: klik kanan di Project > Create > SolarSystem > Planet.
// Buat 8 asset (Mercury sampai Neptune) dan isi datanya.

using UnityEngine;

[CreateAssetMenu(fileName = "Planet", menuName = "SolarSystem/Planet")]
public class PlanetData : ScriptableObject
{
    [Header("Identitas")]
    public string planetName;        // contoh: "Earth"
    public string subtitle;          // contoh: "Planet ke-3 - Zona layak huni"
    public string markerId;          // contoh: "EARTH-03"

    [Header("Karakteristik fisik")]
    public string diameter;          // "12.742 km"
    public string distance;          // "149,6 juta km"
    public string gravity;           // "9,8 m/s2"
    public string temperature;       // "-88 s/d 58 C"
    public string dayLength;         // "24 jam"
    public string orbitPeriod;       // "365 hari"
    public string moons;             // "1"
    public string type;              // "Terestrial"
    public string atmosphere;        // "Nitrogen 78%, Oksigen 21%"

    [Header("Deskripsi")]
    [TextArea(3, 6)] public string overview;
    [TextArea(2, 4)] public string[] facts;

    [Header("Aset visual")]
    public GameObject modelPrefab;   // model 3D planet (prefab)
    public Sprite thumbnail;         // gambar kecil untuk galeri
    public Sprite markerImage;       // gambar marker untuk dicetak
}
