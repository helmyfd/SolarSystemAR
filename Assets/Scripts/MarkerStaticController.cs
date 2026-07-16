using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class MarkerStaticController : MonoBehaviour
{
    [System.Serializable]
    public class MarkerRow
    {
        public string rowObjectName;   // contoh: "RowMarkerMerkurius"
        public PlanetData planet;
    }

    public MarkerRow[] rows;

    void Start()
    {
        foreach (var row in rows)
        {
            var rowT = transform.Find(row.rowObjectName);
            if (rowT == null) continue;

            var preview = rowT.Find("Preview");
            if (preview && row.planet.markerImage)
                preview.GetComponent<Image>().sprite = row.planet.markerImage;

            var name = rowT.Find("Name");
            if (name) name.GetComponent<TMP_Text>().text = row.planet.planetName;

            var id = rowT.Find("Id");
            if (id) id.GetComponent<TMP_Text>().text = row.planet.markerId;

            var btn = rowT.Find("DownloadBtn");
            var captured = row.planet;
            if (btn)
            {
                btn.GetComponent<Button>().onClick.AddListener(() => SaveMarker(captured));
            }
        }
    }

    void SaveMarker(PlanetData p)
    {
        if (p.markerImage == null) return;
        Texture2D tex = p.markerImage.texture;
        byte[] png = tex.EncodeToPNG();
        string path = Path.Combine(Application.persistentDataPath, "marker-" + p.planetName + ".png");
        File.WriteAllBytes(path, png);
        Debug.Log("Marker disimpan: " + path);
    }
}   