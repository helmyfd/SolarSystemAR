// ARPlanetController.cs
// Mendeteksi saat marker terlihat kamera, lalu menandai planet aktif.
// Pasang di objek Image Target (yang punya komponen Observer Behaviour dari Vuforia).
// Isi field planet dengan PlanetData yang sesuai marker ini.

using UnityEngine;
using Vuforia;

public class ARPlanetController : MonoBehaviour
{
    [Tooltip("Data planet untuk marker ini")]
    public PlanetData planet;

    [Tooltip("(Opsional) pindah otomatis ke halaman AR saat marker terdeteksi")]
    public bool autoOpenAR = false;

    private ObserverBehaviour observer;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer != null)
            observer.OnTargetStatusChanged += OnStatusChanged;
    }

    void OnDestroy()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnStatusChanged;
    }

    void OnStatusChanged(ObserverBehaviour ob, TargetStatus status)
    {
        bool found = status.Status == Status.TRACKED
                  || status.Status == Status.EXTENDED_TRACKED;

        if (found)
        {
            // Simpan planet aktif supaya halaman Info bisa membacanya
            PlanetState.Current = planet;

            if (autoOpenAR && ScreenManager.Instance != null)
                ScreenManager.Instance.GoAR();
        }
    }
}
