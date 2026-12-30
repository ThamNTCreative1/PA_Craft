using UnityEngine;
using UnityEngine.EventSystems;

namespace RapidFire
{
    public sealed class RapidFireHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private RapidFireGame game;
        private int activePointer;
        private bool pressed;

        public void OnPointerDown(PointerEventData data)
        {
            if (pressed || game == null || data.button != PointerEventData.InputButton.Left) return;
            if (!game.TryBeginFire()) return;
            pressed = true;
            activePointer = data.pointerId;
        }

        public void OnPointerUp(PointerEventData data) { ReleasePointer(data.pointerId); }
        public void OnPointerExit(PointerEventData data) { ReleasePointer(data.pointerId); }
        private void OnDisable() { Release(); }
        private void OnApplicationFocus(bool focused) { if (!focused) Release(); }
        private void OnApplicationPause(bool paused) { if (paused) Release(); }

        private void ReleasePointer(int pointer)
        {
            if (pressed && activePointer == pointer) Release();
        }

        private void Release()
        {
            if (!pressed) return;
            pressed = false;
            if (game != null) game.StopFire();
        }
    }
}
