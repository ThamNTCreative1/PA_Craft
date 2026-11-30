using UnityEngine;
using UnityEngine.EventSystems;
namespace Saeeh
{
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool Held;
        public event System.Action Pressed;
        public void OnPointerDown(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left || Held) return;
            Held = true;
            if (Pressed != null) Pressed();
        }
        public void OnPointerUp(PointerEventData e) { Held = false; }
        public void OnPointerExit(PointerEventData e) { Held = false; }
        private void OnDisable() { Held = false; }
    }
}
