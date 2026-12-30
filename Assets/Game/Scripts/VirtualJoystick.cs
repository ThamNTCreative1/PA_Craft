using UnityEngine;
using UnityEngine.EventSystems;

namespace CherryGame
{
    /// <summary>Nút di chuyển dạng joystick ảo (chuột hoặc cảm ứng).</summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform background;
        public RectTransform knob;
        [Range(0f, 0.5f)] public float deadZone = 0.12f;

        public Vector2 Value { get; private set; }
        public bool IsPressed { get; private set; }

        void Awake() { if (background == null) background = (RectTransform)transform; }

        public void OnPointerDown(PointerEventData e) { IsPressed = true; OnDrag(e); }

        public void OnDrag(PointerEventData e)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(background, e.position, e.pressEventCamera, out var local)) return;
            float radius = background.rect.width * 0.5f;
            var v = Vector2.ClampMagnitude((local - background.rect.center) / radius, 1f);
            if (knob) knob.anchoredPosition = v * radius;
            Value = v.magnitude < deadZone ? Vector2.zero : v;
        }

        public void OnPointerUp(PointerEventData e)
        {
            IsPressed = false; Value = Vector2.zero;
            if (knob) knob.anchoredPosition = Vector2.zero;
        }

        void OnDisable() { IsPressed = false; Value = Vector2.zero; if (knob) knob.anchoredPosition = Vector2.zero; }
    }
}
