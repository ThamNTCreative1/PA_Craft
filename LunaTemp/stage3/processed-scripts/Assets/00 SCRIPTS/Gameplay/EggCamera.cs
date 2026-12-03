using UnityEngine;

namespace Saeeh
{
    [RequireComponent(typeof(Camera), typeof(CameraObstacleAvoider))]
    public class EggCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 5, pitch = 18, yaw = 20;
        private PortableLookArea lookArea;
        [SerializeField] private EggHud hud;
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private CameraObstacleAvoider obstacles;
        // Inner faces of the safe-zone mountains and the three-map corridor.
        [SerializeField] private Rect safeArea = new Rect(-47f, -55.5f, 94f, 81f);
        [SerializeField] private Rect mapArea = new Rect(-20f, 25.5f, 40f, 125f);
        private Vector3 pivot;
        private float desiredPitch;

        private bool safeZoneShown;
        private float focusTime, focusYaw, focusPitch;
        internal bool ShowingSafeZone { get; private set; }

        internal void ShowSafeZone([Bridge.Ref] Vector3 point)
        {
            if (safeZoneShown) return;
            safeZoneShown = true;
            ShowingSafeZone = true;
            focusTime = 0f;
            Vector3 delta = point + Vector3.up * 0.3f - (target.position + Vector3.up * 3.45f);
            focusYaw = Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg;
            focusPitch = Mathf.Clamp(-Mathf.Atan2(delta.y, new Vector2(delta.x, delta.z).magnitude) * Mathf.Rad2Deg, -7f, 80f);
        }

        private void Start()
        {
            sceneCamera.depthTextureMode |= DepthTextureMode.Depth;
            if (hud) lookArea = hud.LookArea;
            distance = Mathf.Clamp(distance, 1f, 25f);
            desiredPitch = pitch;
            if (target) pivot = target.position + Vector3.up * 1.45f;
        }

        private void LateUpdate()
        {
            if (!target) return;
            Vector2 look = lookArea ? lookArea.ConsumeDelta() : Vector2.zero;
            if (!ShowingSafeZone && (!hud || !hud.MenuOpen))
            {
                if (Input.GetMouseButton(1))
                    look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 3f;
                yaw += look.x;
                if (look.y != 0f) desiredPitch = Mathf.Clamp(pitch - look.y, -12f, 80f);
            }

            float dt = Time.deltaTime;
            float minPitch = Mathf.Lerp(-12f, -7f, Mathf.InverseLerp(1f, 25f, distance));
            float focus = 0f;
            if (ShowingSafeZone)
            {
                focusTime += dt;
                if (focusTime >= 2.5f) yaw = focusYaw;
                focus = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(focusTime, 3.5f - focusTime)));
                if (focusTime >= 3.5f) ShowingSafeZone = false;
            }
            pitch = Mathf.Clamp(desiredPitch, minPitch, 80f);
            pivot = Vector3.Lerp(pivot, target.position + Vector3.up * (1.45f + 2f * focus), 1f - Mathf.Exp(-18f * dt));
            // Keep the near plane inside too, including in landscape.
            float halfHeight = sceneCamera.nearClipPlane * Mathf.Tan(sceneCamera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float margin = Mathf.Max(0.25f, sceneCamera.nearClipPlane + halfHeight * Mathf.Max(1f, sceneCamera.aspect));
            float entrance = safeArea.yMax - margin;
            float left = mapArea.xMin + margin, right = mapArea.xMax - margin;
            pivot.z = Mathf.Clamp(pivot.z, safeArea.yMin + margin, mapArea.yMax - margin);
            pivot.x = Mathf.Clamp(pivot.x, safeArea.xMin + margin, safeArea.xMax - margin);
            if (pivot.z > entrance)
            {
                float corridorX = Mathf.Clamp(pivot.x, left, right);
                if (Mathf.Abs(pivot.x - corridorX) <= pivot.z - entrance) pivot.x = corridorX;
                else pivot.z = entrance;
            }
            Quaternion rotation = Quaternion.Euler(Mathf.Lerp(pitch, focusPitch, focus), Mathf.LerpAngle(yaw, focusYaw, focus), 0f);
            Vector3 back = rotation * Vector3.back;
            float radius = Mathf.Lerp(distance, Mathf.Max(12f, distance), focus);
            if (back.y < -0.0001f && pivot.y > 0.3f)
                radius = Mathf.Clamp((pivot.y - 0.3f) / -back.y, 0.6f, radius);
            radius = LimitAxis(pivot.z, back.z, safeArea.yMin + margin, mapArea.yMax - margin, radius);
            radius = LimitAxis(pivot.x, back.x, safeArea.xMin + margin, safeArea.xMax - margin, radius);
            // Only the part of the orbit beyond the entrance uses the narrower walls.
            float endZ = pivot.z + back.z * radius;
            if (pivot.z > entrance || endZ > entrance)
            {
                float start = pivot.z < entrance ? (entrance - pivot.z) / back.z : 0f;
                float end = endZ < entrance ? (entrance - pivot.z) / back.z : radius;
                float x = pivot.x + back.x * start;
                if (x < left || x > right) radius = start;
                else
                {
                    float allowed = LimitAxis(x, back.x, left, right, end - start);
                    if (allowed < end - start) radius = start + allowed;
                }
            }
            radius = obstacles.Resolve(pivot, back, radius, target);
            transform.SetPositionAndRotation(pivot + back * radius, rotation);
        }
        private static float LimitAxis(float origin, float direction, float min, float max, float distance)
        {
            if (direction > 0.000001f) return Mathf.Min(distance, (max - origin) / direction);
            if (direction < -0.000001f) return Mathf.Min(distance, (min - origin) / direction);
            return distance;
        }
    }
}
