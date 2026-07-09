using UnityEngine;
using TMPro;

public class PlanetInfoController : MonoBehaviour
{
    [System.Serializable]
    public class PlanetData
    {
        public string name;
        public string category;
        public string diameter;
        public string distance;
        public string moons;
        public string fact;
        public Sprite planetSprite;
    }

    [Header("Data 8 Planet (urut: Merkurius..Neptunus)")]
    public PlanetData[] planets;

    [Header("Referensi UI InfoPanel")]
    public TMP_Text nameText;
    public TMP_Text subText;
    public TMP_Text diameterText;
    public TMP_Text distanceText;
    public TMP_Text moonsText;
    public TMP_Text factText;
    public UnityEngine.UI.Image planetImage;

    public void ShowPlanet(int index)
    {
        if (index < 0 || index >= planets.Length) return;
        PlanetData p = planets[index];

        nameText.text = p.name;
        subText.text = p.category;
        diameterText.text = p.diameter;
        distanceText.text = p.distance;
        moonsText.text = p.moons;
        factText.text = p.fact;
        if (p.planetSprite != null) planetImage.sprite = p.planetSprite;
    }
}