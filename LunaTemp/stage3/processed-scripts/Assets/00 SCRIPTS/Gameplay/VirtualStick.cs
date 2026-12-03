using UnityEngine;
using UnityEngine.EventSystems;
namespace Saeeh
{
    public class VirtualStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform knob;
        [SerializeField] private HandTutMoveJoyStick moveGuide;
        public Vector2 Value { get; private set; }
        private int pointer = int.MinValue;
        internal bool GuideMovement { get; set; }
        private Vector2 dragOrigin;
        private bool guidedDrag;

        public void OnPointerDown(PointerEventData e)
        {
            if (pointer != int.MinValue) return;
            RectTransform rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out dragOrigin)) return;
            pointer = e.pointerId;
            guidedDrag = GuideMovement;
            OnDrag(e);
        }
        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != pointer) return;
            RectTransform rt = (RectTransform)transform;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out local)) return;
            if (guidedDrag)
            {
                Vector2 half = rt.rect.size * 0.5f;
                if (half.x <= 0f || half.y <= 0f) return;
                Vector2 delta = local - dragOrigin;
                Value = Vector2.ClampMagnitude(new Vector2(delta.x / half.x, delta.y / half.y), 1f);
            }
            else Value = Vector2.ClampMagnitude((local - rt.rect.center) / 55f, 1f);
            knob.anchoredPosition = Vector2.ClampMagnitude(local - rt.rect.center, moveGuide.OrbitRadius(rt.rect.width));
        }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId == pointer) ResetStick(); }
        private void OnDisable() { ResetStick(); }
        private void ResetStick() { pointer = int.MinValue; Value = Vector2.zero; if (knob != null) knob.anchoredPosition = Vector2.zero; }
    }
}
