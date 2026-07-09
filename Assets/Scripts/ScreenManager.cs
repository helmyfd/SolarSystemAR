// ScreenManager.cs
// Mengatur perpindahan antar halaman (panel). Hanya satu panel aktif dalam satu waktu.
// Pasang di GameObject kosong bernama "GameManager", lalu drag semua panel ke slot Inspector.
// Hubungkan tombol UI ke fungsi GoXxx() lewat On Click.

using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager Instance;

    [Header("Semua panel")]
    public GameObject splashPanel;
    public GameObject homePanel;
    public GameObject tutorialPanel;
    public GameObject scanPanel;
    public GameObject arPanel;
    public GameObject infoPanel;
    public GameObject galleryPanel;
    public GameObject reportPanel;
    public GameObject markerPanel;

    [Header("Pengaturan")]
    [Tooltip("Lama tampil splash sebelum pindah ke home (detik)")]
    public float splashDuration = 2.6f;

    private GameObject[] all;

    void Awake()
    {
        Instance = this;
        all = new GameObject[]
        {
            splashPanel, homePanel, tutorialPanel, scanPanel,
            arPanel, infoPanel, galleryPanel, reportPanel, markerPanel
        };
    }

    void Start()
    {
        Show(splashPanel);
        Invoke(nameof(GoHome), splashDuration);
    }

    // Menyalakan satu panel, mematikan yang lain
    public void Show(GameObject target)
    {
        foreach (var p in all)
            if (p != null) p.SetActive(p == target);
    }

    // Fungsi yang dipanggil tombol UI (nama harus sesuai kontrak tim)
    public void GoHome()     => Show(homePanel);
    public void GoTutorial() => Show(tutorialPanel);
    public void GoScan()     => Show(scanPanel);
    public void GoAR()       => Show(arPanel);
    public void GoInfo()     => Show(infoPanel);
    public void GoGallery()  => Show(galleryPanel);
    public void GoReport()   => Show(reportPanel);
    public void GoMarker()   => Show(markerPanel);
}
