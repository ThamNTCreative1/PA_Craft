using UnityEngine;

// Screen-space "EXIT" marker that sits above the exit gate (overlay canvas) and bobs.
// Clamped to the screen edge when the gate is off screen; hidden when it is behind the camera.
public class ExitMarker : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Transform target;
    [SerializeField] Vector3 worldOffset = new Vector3(0f, 5.5f, 0f);
    [SerializeField] RectTransform marker;

    void LateUpdate()
    {
        if (cam == null || target == null || marker == null) return;
        Vector3 sp = cam.WorldToScreenPoint(target.position + worldOffset);
        bool show = sp.z > 0f;
        if (marker.gameObject.activeSelf != show) marker.gameObject.SetActive(show);
        if (!show) return;
        float m = Screen.height * 0.08f;
        float x = sp.x;
        float y = sp.y + Mathf.Sin(Time.time * 4f) * Screen.height * 0.008f;
        if (x < m) x = m;
        if (x > Screen.width - m) x = Screen.width - m;
        if (y < m * 2f) y = m * 2f;
        if (y > Screen.height - m * 3.8f) y = Screen.height - m * 3.8f; // stay below the timer / counter
        marker.position = new Vector3(x, y, 0f);
    }
}
