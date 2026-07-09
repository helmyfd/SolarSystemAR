// OrbitLine.cs
// Menggambar garis lingkaran orbit di sekeliling Matahari.
// Buat objek kosong di pusat (Position 0,0,0), pasang script ini, atur radius sesuai jarak planet.
// Line Renderer akan otomatis ditambahkan.

using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OrbitLine : MonoBehaviour
{
    [Tooltip("Jari-jari lingkaran, samakan dengan jarak planet dari Matahari")]
    public float radius = 3.6f;

    [Tooltip("Jumlah titik lingkaran, makin banyak makin halus")]
    public int segments = 100;

    [Tooltip("Ketebalan garis")]
    public float width = 0.02f;

    void Start()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.positionCount = segments;
        lr.startWidth = width;
        lr.endWidth = width;

        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            lr.SetPosition(i, new Vector3(x, 0f, z));
        }
    }
}
