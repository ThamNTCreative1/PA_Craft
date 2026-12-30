using System;
using System.Collections;
using UnityEngine;

namespace MissingBlock
{
    /// First-person player: joystick move + drag look + tap raycast. Also animates the Alex arm.
    /// Movement uses plain raycasts (no CharacterController — not supported by Luna).
    public class PlayerController : MonoBehaviour
    {
        [Header("Refs")]
        public Camera cam;
        public Transform armPivot;
        public MBJoystick joystick;
        public MBInput input;

        [Header("Move")]
        public float moveSpeed = 4f;
        public float bodyRadius = 0.3f;
        public float stepHeight = 0.55f;
        public Vector2 boundsMin = new Vector2(-9f, -9f), boundsMax = new Vector2(5f, 5f);   // flat area (y = 0)

        [Header("Look")]
        [Tooltip("Degrees per pixel of a 1080-wide screen (scaled to the real screen size, so Luna/CSS pixels feel the same).")]
        public float lookSensitivity = 0.18f;
        public float lookSmoothing = 14f;
        public float minPitch = -35f, maxPitch = 50f;

        [Header("Feel")]
        public float bobAmount = 0.035f, bobSpeed = 9f;
        public float interactRange = 8f;
        [Tooltip("Aim tolerance around a chest, as a fraction of the short screen side.")]
        public float aimRadius = 0.22f;
        public Chest[] chests;

        public bool ControlEnabled { get; set; } = true;
        public event Action<Chest> OnChestTapped;
        public event Action OnMoved;

        float yaw, pitch, targetYaw, targetPitch, bobT;
        Vector3 camBase, armBase;
        [Tooltip("Extra arm offset used in landscape (narrower vertical FOV hides the arm otherwise).")]
        public Vector3 landscapeArmOffset = new Vector3(0.12f, 0.07f, 0f);
        Vector3 ArmBase => Screen.width > Screen.height ? armBase + landscapeArmOffset : armBase;
        Quaternion armBaseRot;
        Coroutine armAnim;
        bool movedOnce;

        void Awake()
        {
            if (!cam) cam = GetComponentInChildren<Camera>();
            yaw = targetYaw = transform.eulerAngles.y;
            pitch = targetPitch = cam.transform.localEulerAngles.x; if (pitch > 180f) pitch -= 360f; targetPitch = pitch;
            camBase = cam.transform.localPosition;
            groundY = transform.position.y;
            if (armPivot) { armBase = armPivot.localPosition; armBaseRot = armPivot.localRotation; }
        }

        void Start()
        {
            if (input != null) input.OnTap += OnLookTap;
        }

        void Update()
        {
            // --- look
            if (input != null && !ControlEnabled) input.ConsumeLookDelta();
            if (ControlEnabled && input != null)
            {
                Vector2 d = input.ConsumeLookDelta() / MBInput.PixelScale;
                targetYaw += d.x * lookSensitivity;
                targetPitch = Mathf.Clamp(targetPitch - d.y * lookSensitivity, minPitch, maxPitch);
            }
            float s = 1f - Mathf.Exp(-lookSmoothing * Time.deltaTime);
            yaw = Mathf.Lerp(yaw, targetYaw, s); pitch = Mathf.Lerp(pitch, targetPitch, s);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            // --- move
            Vector2 dir = (ControlEnabled && joystick != null) ? joystick.Direction : Vector2.zero;
            Vector3 planar = (transform.right * dir.x + transform.forward * dir.y) * moveSpeed;
            Vector3 delta = planar * Time.deltaTime;
            Vector3 p = transform.position;
            p = TryMove(p, new Vector3(delta.x, 0, 0));   // axis-separated so we slide along obstacles
            p = TryMove(p, new Vector3(0, 0, delta.z));
            p.x = Mathf.Clamp(p.x, boundsMin.x, boundsMax.x); p.z = Mathf.Clamp(p.z, boundsMin.y, boundsMax.y);
            p.y = GroundY(p);
            transform.position = p;
            if (planar.sqrMagnitude > 0.01f && !movedOnce) { movedOnce = true; OnMoved?.Invoke(); }

            // --- head bob + arm sway
            float speed01 = Mathf.Clamp01(planar.magnitude / moveSpeed);
            bobT += Time.deltaTime * bobSpeed * Mathf.Max(0.25f, speed01);
            float bob = Mathf.Sin(bobT) * bobAmount * speed01;
            cam.transform.localPosition = camBase + new Vector3(Mathf.Cos(bobT * 0.5f) * bobAmount * 0.5f * speed01, bob, 0);
            if (armPivot && armAnim == null)
                armPivot.localPosition = ArmBase + new Vector3(Mathf.Cos(bobT * 0.5f) * 0.02f * speed01, Mathf.Sin(bobT) * 0.02f * speed01 + Mathf.Sin(Time.time * 1.5f) * 0.004f, 0);
        }

        /// Moves unless a chest/obstacle box is in the way. Only BoxColliders block
        /// (terrain MeshCollider raycasts aren't reliable in Luna; the walk area is flat).
        Vector3 TryMove(Vector3 pos, Vector3 delta)
        {
            float dist = delta.magnitude;
            if (dist < 1e-5f) return pos;
            Vector3 dir = delta / dist;
            float[] heights = { 0.3f, 0.8f };
            for (int i = 0; i < heights.Length; i++)
            {
                RaycastHit hit;
                if (Physics.Raycast(pos + Vector3.up * heights[i], dir, out hit, dist + bodyRadius) && hit.collider is BoxCollider) return pos;
            }
            return pos + delta;
        }

        /// The playable area is flat: keep the player on its start height.
        float GroundY(Vector3 pos) { return groundY; }
        float groundY;

        void OnLookTap(Vector2 screenPos)
        {
            if (!ControlEnabled) return;
            SwingArm();
            var chest = PickChest(screenPos);
            if (chest != null && OnChestTapped != null) OnChestTapped(chest);
        }

        /// Unopened chest within reach that the crosshair is pointing at (with the same aim tolerance as tapping).
        public Chest ChestUnderCrosshair()
        {
            if (chests == null || chests.Length == 0) chests = FindObjectsOfType<Chest>();
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            float radius = Mathf.Min(Screen.width, Screen.height) * aimRadius;
            Chest best = null; float bestD = float.MaxValue;
            for (int i = 0; i < chests.Length; i++)
            {
                var c = chests[i];
                if (c == null || c.WasOpened || !InRange(c)) continue;
                Vector3 sp = cam.WorldToScreenPoint(c.transform.position + Vector3.up * 0.45f);
                if (sp.z <= 0f) continue;
                float d = (new Vector2(sp.x, sp.y) - center).magnitude;
                if (d <= radius && d < bestD) { bestD = d; best = c; }
            }
            return best;
        }

        /// A tap anywhere opens the chest the crosshair (screen centre) is aiming near,
        /// or the chest close to where the finger tapped. Opened chests are skipped.
        Chest PickChest(Vector2 tap)
        {
            if (chests == null || chests.Length == 0) chests = FindObjectsOfType<Chest>();
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            float radius = Mathf.Min(Screen.width, Screen.height) * aimRadius;
            Chest best = null; float bestD = float.MaxValue;

            RaycastHit hit;
            if (Physics.Raycast(cam.ScreenPointToRay(tap), out hit, 30f))
            {
                var c = hit.collider.GetComponentInParent<Chest>();
                if (c != null && !c.WasOpened) return c;
            }
            for (int i = 0; i < chests.Length; i++)
            {
                var c = chests[i];
                if (c == null || c.WasOpened) continue;
                Vector3 sp = cam.WorldToScreenPoint(c.transform.position + Vector3.up * 0.45f);
                if (sp.z <= 0f) continue;
                Vector2 p = new Vector2(sp.x, sp.y);
                float d = Mathf.Min((p - center).magnitude, (p - tap).magnitude);
                if (d <= radius && d < bestD) { bestD = d; best = c; }
            }
            return best;
        }

        public bool InRange(Chest c) => Vector3.Distance(transform.position, c.transform.position) <= interactRange;

        /// Minecraft-style arm swing.
        public void SwingArm()
        {
            if (!armPivot) return;
            if (armAnim != null) StopCoroutine(armAnim);
            armAnim = StartCoroutine(SwingRoutine());
        }

        IEnumerator SwingRoutine()
        {
            yield return Tween.Run(0.28f, k =>
            {
                float a = Mathf.Sin(k * Mathf.PI);
                armPivot.localRotation = armBaseRot * Quaternion.Euler(-55f * a, 10f * a, 0);
                armPivot.localPosition = ArmBase + new Vector3(-0.08f * a, 0.05f * a, 0.04f * a);
            });
            armPivot.localRotation = armBaseRot; armPivot.localPosition = ArmBase;
            armAnim = null;
        }

        /// Smoothly turn to look at a world point (used when the chest UI opens).
        public void LookAt(Vector3 world, float duration = 0.3f)
        {
            Vector3 d = world - cam.transform.position;
            float ty = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            float tp = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
            targetYaw = ty; targetPitch = Mathf.Clamp(tp, minPitch, maxPitch);
        }
    }
}
