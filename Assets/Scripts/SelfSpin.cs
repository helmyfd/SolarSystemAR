// SelfSpin.cs
// Membuat planet berputar pada porosnya sendiri (rotasi harian).
// Pasang di tiap objek planet dalam mode tata surya penuh.
// Catatan: jangan gabung dengan PlanetRotator di objek yang sama.
// PlanetRotator untuk mode marker (bisa digeser), SelfSpin untuk mode tata surya (otomatis).

using UnityEngine;

public class SelfSpin : MonoBehaviour
{
    [Tooltip("Kecepatan rotasi sendiri (derajat per detik)")]
    public float spinSpeed = 30f;

    void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
    }
}
