// OrbitPivot.cs
// Membuat planet mengorbit Matahari dengan memutar pivot.
// Pasang di objek pivot (Empty di pusat Matahari), bukan di planetnya.

using UnityEngine;

public class OrbitPivot : MonoBehaviour
{
    [Tooltip("Kecepatan orbit (derajat per detik). Planet dalam lebih cepat.")]
    public float orbitSpeed = 10f;

    void Update()
    {
        // Memutar pivot => planet anak ikut mengelilingi pusat
        transform.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
    }
}
