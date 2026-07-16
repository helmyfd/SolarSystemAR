using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panel (urutan: Splash, Home, Tutorial, Scan, AR, Info, Gallery, Report, Marker)")]
    public GameObject[] panels;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowPanel(panels[0]);           // mulai dari Splash
        Invoke(nameof(GoHome), 2.5f);   // 2,5 detik, lalu ke Home
    }

    public void ShowPanel(GameObject target)
    {
        foreach (var p in panels)
            p.SetActive(p == target);
    }

    // Fungsi navigasi, dipanggil langsung dari tombol (On Click)
    public void GoSplash()   => ShowPanel(panels[0]);
    public void GoHome()     => ShowPanel(panels[1]);
    public void GoTutorial() => ShowPanel(panels[2]);
    public void GoScan()     => ShowPanel(panels[3]);
    public void GoAR()       => ShowPanel(panels[4]);
    public void GoInfo()     => ShowPanel(panels[5]);
    public void GoGallery()  => ShowPanel(panels[6]);
    public void GoReport()   => ShowPanel(panels[7]);
    public void GoMarker()   => ShowPanel(panels[8]);
}