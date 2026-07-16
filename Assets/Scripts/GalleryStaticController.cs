using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GalleryStaticController : MonoBehaviour
{
    public PlanetData[] planets;      // isi 8, urutan Mercury..Neptune
    public Transform[] cards;         // isi 8, drag CardPlanet, CardPlanet (1)..(7), urutan SAMA dgn planets

    void Start()
    {
        for (int i = 0; i < cards.Length && i < planets.Length; i++)
        {
            var card = cards[i];
            var p = planets[i];

            var icon = card.Find("Icon");
            if (icon && p.thumbnail) icon.GetComponent<Image>().sprite = p.thumbnail;

            var name = card.Find("Name");
            if (name) name.GetComponent<TMP_Text>().text = p.planetName;

            var type = card.Find("TypeText");
            if (type) type.GetComponent<TMP_Text>().text = p.type;

            var btn = card.GetComponent<Button>();
            var captured = p;
            if (btn)
            {
                btn.onClick.AddListener(() =>
                {
                    PlanetState.Current = captured;
                    if (UIManager.Instance != null) UIManager.Instance.GoReport();
                });
            }
        }
    }
}