// PlanetRotator.cs
// Memutar planet dengan menggeser jari (touch) atau mouse (di editor).
// Saat tidak disentuh, planet berputar pelan sendiri.
// Pasang di objek model planet (bola), bukan di pivot.

using UnityEngine;

public class PlanetRotator : MonoBehaviour
{
    [Tooltip("Sensitivitas putaran saat digeser")]
    public float dragSpeed = 0.3f;

    [Tooltip("Kecepatan putar otomatis saat idle (derajat per detik)")]
    public float idleSpeed = 8f;

    private bool dragging = false;
    private Vector2 lastPos;

    void Update()
    {
        // Putar pelan sendiri saat tidak disentuh
        if (!dragging)
            transform.Rotate(Vector3.up, idleSpeed * Time.deltaTime, Space.World);

        // Input sentuh (HP)
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                dragging = true;
                lastPos = t.position;
            }
            else if (t.phase == TouchPhase.Moved)
            {
                float dx = t.position.x - lastPos.x;
                transform.Rotate(Vector3.up, -dx * dragSpeed, Space.World);
                lastPos = t.position;
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                dragging = false;
            }
            return; // kalau ada sentuhan, abaikan mouse
        }

        // Input mouse (untuk tes di editor)
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            lastPos = Input.mousePosition;
        }
        if (Input.GetMouseButton(0) && dragging)
        {
            float dx = Input.mousePosition.x - lastPos.x;
            transform.Rotate(Vector3.up, -dx * dragSpeed, Space.World);
            lastPos = Input.mousePosition;
        }
        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }
    }
}
