// Spinner.cs
// Memutar gambar loading di splash screen.
// Pasang di Image spinner.

using UnityEngine;

public class Spinner : MonoBehaviour
{
    [Tooltip("Kecepatan putar (derajat per detik)")]
    public float speed = 200f;

    void Update()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}
