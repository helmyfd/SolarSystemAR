// ScreenshotController.cs
// Mengambil screenshot layar (tombol "Foto" di AR view).
// Pasang di objek mana saja, lalu hubungkan tombol Foto ke fungsi Capture().

using UnityEngine;
using System.IO;
using System.Collections;

public class ScreenshotController : MonoBehaviour
{
    [Tooltip("(Opsional) objek flash putih yang berkedip saat memotret")]
    public GameObject flashObject;

    // Hubungkan tombol Foto ke fungsi ini
    public void Capture()
    {
        StartCoroutine(CaptureRoutine());
    }

    IEnumerator CaptureRoutine()
    {
        // Sembunyikan UI flash dulu kalau ada, tampilkan efek
        if (flashObject) flashObject.SetActive(true);

        // Tunggu sampai frame selesai digambar
        yield return new WaitForEndOfFrame();

        Texture2D tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        tex.Apply();

        byte[] png = tex.EncodeToPNG();
        string fileName = "solar-ar-" + System.DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png";
        string path = Path.Combine(Application.persistentDataPath, fileName);
        File.WriteAllBytes(path, png);
        Debug.Log("Screenshot disimpan: " + path);

        Destroy(tex);

        // Kedip flash sebentar lalu matikan
        yield return new WaitForSeconds(0.15f);
        if (flashObject) flashObject.SetActive(false);

        // Untuk menyimpan ke Galeri foto HP, gunakan plugin NativeGallery.
    }
}
