using UnityEngine;
using UnityEngine.EventSystems;

    public sealed class LookAreaPassthrough : MonoBehaviour,
        IPointerDownHandler, IBeginDragHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private PortableLookArea lookArea;

        private int forwardedPointerId = int.MinValue;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (lookArea == null) return;
            forwardedPointerId = eventData.pointerId;
            lookArea.OnPointerDown(eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            eventData.eligibleForClick = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (lookArea != null) lookArea.OnDrag(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == forwardedPointerId) forwardedPointerId = int.MinValue;
            if (lookArea != null) lookArea.OnPointerUp(eventData);
        }

        // Disabled mid-press (e.g. the interact button hides): PointerUp will not reach this object anymore.
        private void OnDisable()
        {
            if (forwardedPointerId == int.MinValue) return;
            if (lookArea != null) lookArea.CancelPointer(forwardedPointerId);
            forwardedPointerId = int.MinValue;
        }
    }
