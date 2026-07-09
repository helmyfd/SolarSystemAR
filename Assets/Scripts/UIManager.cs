using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Panel (urutan: Splash, Home, Tutorial, Scan, AR, Info, Gallery, Report, Marker)")]
    public GameObject[] panels;

    void Start()
    {
        ShowPanel(panels[0]);              // mulai dari Splash
        Invoke(nameof(GoHome), 2.5f);      // 2,5 detik, lalu ke Home
    }

    void GoHome()
    {
        ShowPanel(panels[1]);
    }

    public void ShowPanel(GameObject target)
    {
        foreach (var p in panels)
            p.SetActive(p == target);
    }
}