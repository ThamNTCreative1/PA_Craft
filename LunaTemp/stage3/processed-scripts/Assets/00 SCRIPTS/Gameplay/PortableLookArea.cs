using UnityEngine;
using UnityEngine.EventSystems;

    public sealed class PortableLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float sensitivity = 0.12f;
        [Tooltip("Only pointers that start on the right half of the screen control camera look.")]
        [SerializeField] private bool rightHalfOnly = true;
        private Vector2 accumulatedDelta;
        private Vector2 previousPosition;
        private int activePointerId = int.MinValue;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (eventData.pointerId == activePointerId) ReleaseActivePointer();
            if (activePointerId != int.MinValue || !IsInAllowedZone(eventData.position)) return;
            activePointerId = eventData.pointerId;
            previousPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (eventData.pointerId != activePointerId) return;
            Vector2 currentPosition = eventData.position;
            accumulatedDelta += (currentPosition - previousPosition) * sensitivity;
            previousPosition = currentPosition;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            CancelPointer(eventData.pointerId);
        }

        // Releases a pointer whose PointerUp will never arrive (e.g. the forwarding UI was disabled mid-press).
        public void CancelPointer(int pointerId)
        {
            if (pointerId == activePointerId) ReleaseActivePointer();
        }

        private void ReleaseActivePointer()
        {
            activePointerId = int.MinValue;
        }

        private void OnDisable()
        {
            ReleaseActivePointer();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) ReleaseActivePointer();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) ReleaseActivePointer();
        }

        private bool IsInAllowedZone([Bridge.Ref] Vector2 screenPosition)
        {
            return !rightHalfOnly || screenPosition.x >= Screen.width * 0.5f;
        }

        public Vector2 ConsumeDelta()
        {
            Vector2 value = accumulatedDelta;
            accumulatedDelta = Vector2.zero;
            return value;
        }

    }
