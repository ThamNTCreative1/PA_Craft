using UnityEngine;
using UnityEngine.EventSystems;
namespace Saeeh
{
    public class VirtualStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform knob;
        public Vector2 Value { get; private set; }
        private int pointer = int.MinValue;
        public void OnPointerDown(PointerEventData e) { if (pointer != int.MinValue) return; pointer = e.pointerId; OnDrag(e); }
        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != pointer) return;
            Vector2 local; RectTransform rt = (RectTransform)transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out local);
            Value = Vector2.ClampMagnitude((local - rt.rect.center) / 55, 1); knob.anchoredPosition = Value * 48;
        }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId == pointer) ResetStick(); }
        private void OnDisable() { ResetStick(); }
        private void ResetStick() { pointer = int.MinValue; Value = Vector2.zero; if (knob != null) knob.anchoredPosition = Vector2.zero; }
    }
}
