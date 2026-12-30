using UnityEngine;
using UnityEngine.EventSystems;

namespace RapidFire
{
    public sealed class RapidFireLook : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private RapidFireGame game;
        [SerializeField] private float sensitivity = 80f;
        [SerializeField] private bool holdScreenToFire;
        private bool screenFiring;
        private int pointer;
        private bool dragging;
        private float yaw;
        private float pitch;
        private Vector3 standing;
        private bool lowered;

        private void Awake()
        {
            standing = viewCamera.transform.localPosition;
            Vector3 angles = viewCamera.transform.localEulerAngles;
            yaw = Mathf.DeltaAngle(0f, angles.y);
            pitch = Mathf.DeltaAngle(0f, angles.x);
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (dragging || game.Finished || game.WaitingForCTA || data.button != PointerEventData.InputButton.Left) return;
            game.StartAudio();
            pointer = data.pointerId;
            dragging = true;
            if (holdScreenToFire && !game.WaitingForTutorial) screenFiring = game.TryBeginFire();
        }

        public void OnDrag(PointerEventData data)
        {
            if (!dragging || pointer != data.pointerId || game.Finished || game.WaitingForCTA) return;
            float scale = sensitivity / Mathf.Max(1f, Screen.height);
            yaw = Mathf.Clamp(yaw + data.delta.x * scale, -70f, 70f);
            pitch = Mathf.Clamp(pitch - data.delta.y * scale, -15f, 65f);
            viewCamera.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (pointer == data.pointerId) ReleasePointer();
        }

        public void ToggleZoom()
        {
            if (!game.Finished) viewCamera.fieldOfView = viewCamera.fieldOfView > 50f ? 40f : 60f;
        }

        public void ToggleCrouch()
        {
            if (game.Finished) return;
            lowered = !lowered;
            viewCamera.transform.localPosition = standing + Vector3.down * (lowered ? 0.65f : 0f);
        }

        public void Stand()
        {
            if (game.Finished) return;
            lowered = false;
            viewCamera.transform.localPosition = standing;
        }

        private void ReleasePointer()
        {
            dragging = false;
            if (screenFiring && game != null) game.StopFire();
            screenFiring = false;
        }
        private void OnDisable() { ReleasePointer(); }
        private void OnApplicationFocus(bool focused) { if (!focused) ReleasePointer(); }
        private void OnApplicationPause(bool paused) { if (paused) ReleasePointer(); }
    }
}
