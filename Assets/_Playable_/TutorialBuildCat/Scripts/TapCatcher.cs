using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Vùng chạm toàn màn hình nằm dưới HUD: chạm nhanh = đặt block, kéo = xoay góc nhìn.
public class TapCatcher : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public event Action<Vector2> OnTap;
    public event Action<Vector2> OnLook;    // độ dịch ngón tay, tính theo cạnh ngắn màn hình
    public float dragThreshold = 0.03f;

    int pointer = int.MinValue;
    bool dragging;

    static float Side { get { return Mathf.Max(1, Mathf.Min(Screen.width, Screen.height)); } }

    public void OnPointerDown(PointerEventData e) { if (pointer != int.MinValue) return; pointer = e.pointerId; dragging = false; }

    public void OnDrag(PointerEventData e)
    {
        if (e.pointerId != pointer) return;
        if (!dragging && (e.position - e.pressPosition).magnitude < dragThreshold * Side) return;
        dragging = true;
        if (OnLook != null) OnLook(e.delta / Side);
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId != pointer) return;
        pointer = int.MinValue;
        if (!dragging && OnTap != null) OnTap(e.position);
    }

    void OnDisable() { pointer = int.MinValue; dragging = false; }
}
