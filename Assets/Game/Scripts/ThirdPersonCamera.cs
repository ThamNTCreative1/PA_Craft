using UnityEngine;
using UnityEngine.EventSystems;

namespace CherryGame
{
    /// <summary>
    /// Camera góc nhìn thứ 3 sau lưng. Vuốt màn hình / kéo chuột (ngoài UI) để xoay; tự quay về sau lưng khi di chuyển.
    /// Chống xuyên địa hình bằng heightmap voxel (không dùng Physics – tương thích Luna).
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public VoxelWorld world;
        public Vector3 pivotOffset = new Vector3(0f, 1.55f, 0f);
        [Tooltip("Lệch camera sang phải (qua vai) để tâm ngắm không bị nhân vật che")] public float shoulderOffset = 0.85f;
        public float distance = 4.5f;
        [Header("Màn hình dọc")]
        [Tooltip("Nhân khoảng cách camera khi màn hình dọc (nhìn rộng hơn)")] public float portraitDistanceMul = 1.3f;
        public float landscapeFov = 70f;
        public float portraitFov = 82f;
        public float portraitShoulderMul = 0.6f;
        Camera camComp;
        public float minDistance = 0.8f;
        public float pitch = 18f;
        public float minPitch = -10f;
        public float maxPitch = 65f;
        public float dragSensitivity = 0.18f;
        [Tooltip("Tốc độ tự quay camera về sau lưng khi đang di chuyển")] public float autoFollow = 2.5f;
        public float autoFollowDelay = 1.2f;
        public float groundClearance = 0.35f;
        public int collisionSteps = 12;

        /// <summary>Tổng quãng kéo xoay camera (px) – dùng cho tutorial.</summary>
        public float DragAccum { get; private set; }
        public bool inputEnabled = true;

        float yaw;
        float currentDistance;
        float lastDragTime = -99f;
        int dragFinger = -1;
        bool mouseDrag;
        Vector2 lastPos;
        Vector3 lastTargetPos;

        void Start()
        {
            if (world == null) world = VoxelWorld.Instance;
            if (target != null) { yaw = target.eulerAngles.y; lastTargetPos = target.position; }
            currentDistance = distance;
        }

        void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.deltaTime;
            HandleDrag();

            Vector3 tp = target.position;
            bool moving = (tp - lastTargetPos).sqrMagnitude > 0.00001f;
            lastTargetPos = tp;
            if (moving && Time.time - lastDragTime > autoFollowDelay)
            {
                // chỉ bám theo khi nhân vật quay lưng về camera; đi lùi / đi ngang không xoay camera (tránh quay vòng)
                float delta = Mathf.DeltaAngle(yaw, target.eulerAngles.y);
                float w = Mathf.Cos(delta * Mathf.Deg2Rad);
                if (w > 0.25f) yaw += delta * (1f - Mathf.Exp(-autoFollow * w * dt));
            }

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            bool portrait = Screen.height > Screen.width;
            if (camComp == null) camComp = GetComponent<Camera>();
            if (camComp != null) camComp.fieldOfView = portrait ? portraitFov : landscapeFov;
            float distance = this.distance * (portrait ? portraitDistanceMul : 1f);
            float shoulderOffset = this.shoulderOffset * (portrait ? portraitShoulderMul : 1f);
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = tp + pivotOffset + (rot * Vector3.right) * shoulderOffset;
            Vector3 dir = rot * Vector3.back;

            float want = distance;
            if (world != null && collisionSteps > 0)
            {
                float step = distance / collisionSteps;
                for (int i = 1; i <= collisionSteps; i++)
                {
                    float d = step * i;
                    Vector3 p = pivot + dir * d;
                    if (p.y < world.SurfaceAt(p.x, p.z) + groundClearance || world.IsSolid(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z))) { want = Mathf.Max(minDistance, d - step); break; }
                }
            }
            currentDistance = want < currentDistance ? want : Mathf.Lerp(currentDistance, want, 1f - Mathf.Exp(-6f * dt));

            transform.position = pivot + dir * currentDistance;
            transform.rotation = rot;
        }

        void HandleDrag()
        {
            EventSystem es = EventSystem.current;
            Vector2 delta = Vector2.zero;
            int touchCount = Input.touchCount;
            if (touchCount > 0)
            {
                for (int i = 0; i < touchCount; i++)
                {
                    Touch t = Input.GetTouch(i);
                    if (t.phase == TouchPhase.Began)
                    {
                        if (dragFinger < 0 && (es == null || !es.IsPointerOverGameObject(t.fingerId)))
                        {
                            dragFinger = t.fingerId; lastPos = t.position;
                        }
                    }
                    else if (t.fingerId == dragFinger)
                    {
                        if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) dragFinger = -1;
                        else { delta = t.position - lastPos; lastPos = t.position; }
                    }
                }
            }
            else
            {
                dragFinger = -1;
                Vector2 mp = Input.mousePosition;
                if (Input.GetMouseButtonDown(0) && (es == null || !es.IsPointerOverGameObject())) { mouseDrag = true; lastPos = mp; }
                if (Input.GetMouseButtonUp(0)) mouseDrag = false;
                if (mouseDrag) { delta = mp - lastPos; lastPos = mp; }
            }

            if (!inputEnabled) delta = Vector2.zero;
            if (delta.x != 0f || delta.y != 0f)
            {
                DragAccum += delta.magnitude;
                yaw += delta.x * dragSensitivity;
                pitch -= delta.y * dragSensitivity;
                lastDragTime = Time.time;
            }
        }
    }
}
