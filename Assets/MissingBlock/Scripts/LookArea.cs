using UnityEngine;
using UnityEngine.EventSystems;

namespace MissingBlock
{
    /// Full-screen invisible UI target behind the HUD. Swipes and taps on it come from the EventSystem
    /// (pointer events) and are forwarded to MBInput: drag = look around, quick tap = interact.
    public class LookArea : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
    {
        public MBInput input;

        public void OnPointerDown(PointerEventData e) { if (input != null) input.LookDown(e.pointerId, e.position); }

        // start moving at the first pixel instead of waiting for the EventSystem drag threshold
        public void OnInitializePotentialDrag(PointerEventData e) { e.useDragThreshold = false; }

        public void OnBeginDrag(PointerEventData e) { if (input != null) input.LookDrag(e.pointerId, e.position); }
        public void OnDrag(PointerEventData e) { if (input != null) input.LookDrag(e.pointerId, e.position); }
        public void OnEndDrag(PointerEventData e) { if (input != null) input.LookDrag(e.pointerId, e.position); }

        public void OnPointerUp(PointerEventData e) { if (input != null) input.LookUp(e.pointerId, e.position); }
    }
}
