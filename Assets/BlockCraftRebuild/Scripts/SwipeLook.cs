using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlockCraft
{
    // Drag anywhere outside the joystick and buttons to look around.
    // Sits on the player: yaw turns the player, pitch tilts the camera.
    public class SwipeLook : MonoBehaviour
    {
        public Transform playerCamera;
        [Tooltip("Degrees turned when dragging across the full screen width.")]
        public float degreesPerScreenWidth = 150f;
        public float minPitch = -35f;
        public float maxPitch = 50f;
        public bool invertX;
        public bool invertY;

        private const int None = -1000;
        private const int Mouse = -1;

        private readonly List<RaycastResult> hits = new List<RaycastResult>();
        private int activePointer = None;
        private Vector2 lastPosition;
        private float pitch;

        private void Start()
        {
            if (playerCamera == null) { enabled = false; return; }
            pitch = Mathf.DeltaAngle(0f, playerCamera.localEulerAngles.x);
        }

        private void OnDisable() { activePointer = None; }

        private void Update()
        {
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began) Press(touch.fingerId, touch.position);
                    else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) Release(touch.fingerId);
                    else Move(touch.fingerId, touch.position);
                }
                return;
            }

            Vector2 mouse = Input.mousePosition;
            if (Input.GetMouseButtonDown(0)) Press(Mouse, mouse);
            else if (Input.GetMouseButton(0)) Move(Mouse, mouse);
            else activePointer = None;
        }

        public void Press(int pointer, Vector2 position)
        {
            if (activePointer != None || IsOverControl(position)) return;
            activePointer = pointer;
            lastPosition = position;
        }

        public void Move(int pointer, Vector2 position)
        {
            if (pointer != activePointer) return;
            Vector2 delta = (position - lastPosition) * (degreesPerScreenWidth / Screen.width);
            lastPosition = position;
            transform.Rotate(0f, invertX ? -delta.x : delta.x, 0f);
            pitch = Mathf.Clamp(pitch + (invertY ? delta.y : -delta.y), minPitch, maxPitch);
            playerCamera.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        public void Release(int pointer)
        {
            if (pointer == activePointer) activePointer = None;
        }

        // Only real controls block looking; texts and the floating hint hands do not.
        private bool IsOverControl(Vector2 position)
        {
            EventSystem system = EventSystem.current;
            if (system == null) return false;
            PointerEventData data = new PointerEventData(system);
            data.position = position;
            hits.Clear();
            system.RaycastAll(data, hits);
            foreach (RaycastResult hit in hits)
                if (hit.gameObject.GetComponentInParent<Selectable>() != null || hit.gameObject.GetComponentInParent<Joystick>() != null)
                    return true;
            return false;
        }
    }
}
