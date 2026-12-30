using UnityEngine;

namespace CherryGame
{
    /// <summary>
    /// Di chuyển nhân vật bằng Transform trên VoxelWorld (không dùng CharacterController/Physics – tương thích Luna).
    /// Tự bước lên bậc 1 block (kể cả khối người chơi đặt), trượt dọc tường, rơi theo trọng lực.
    /// </summary>
    public class ThirdPersonController : MonoBehaviour
    {
        public Transform cameraTransform;
        public VirtualJoystick joystick;
        public BlockCharacter character;
        public VoxelWorld world;

        public float moveSpeed = 4.3f;
        public float turnSpeed = 720f;
        public float gravity = -28f;
        public float radius = 0.28f;
        public float bodyHeight = 1.8f;
        public float stepHeight = 1.05f;
        public float stepUpSpeed = 9f;
        public float fallRespawnY = -10f;

        float verticalVelocity;
        Vector3 spawnPos;
        Quaternion spawnRot;
        bool inputEnabled = true;

        public void SetInputEnabled(bool on) { inputEnabled = on; }

        void Awake()
        {
            spawnPos = transform.position;
            spawnRot = transform.rotation;
        }

        void Start()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            if (world == null) world = VoxelWorld.Instance;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector2 input = joystick != null ? joystick.Value : Vector2.zero;
#if !UNITY_LUNA
            Vector2 kb = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (kb.sqrMagnitude > 0.01f) input = kb;
#endif
            if (!inputEnabled) input = Vector2.zero;
            if (input.sqrMagnitude > 1f) input.Normalize();

            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cameraTransform != null)
            {
                fwd = cameraTransform.forward; fwd.y = 0f; fwd.Normalize();
                right = cameraTransform.right; right.y = 0f; right.Normalize();
            }
            Vector3 move = fwd * input.y + right * input.x;
            float moveAmount = move.magnitude;

            // nhân vật quay mặt theo hướng di chuyển (kể cả khi kéo xuống: quay người đi về phía camera);
            // camera không bám theo khi nhân vật quay mặt về camera nên không bị quay vòng
            if (moveAmount > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(move / moveAmount, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * dt);
            }

            Vector3 pos = transform.position;
            if (world != null)
            {
                Vector3 delta = move * (moveSpeed * dt);
                if (delta.x != 0f)
                {
                    Vector3 t = new Vector3(pos.x + delta.x, pos.y, pos.z);
                    if (world.MaxSupport(t, radius, stepHeight, bodyHeight) - pos.y <= stepHeight) pos.x = t.x;
                }
                if (delta.z != 0f)
                {
                    Vector3 t = new Vector3(pos.x, pos.y, pos.z + delta.z);
                    if (world.MaxSupport(t, radius, stepHeight, bodyHeight) - pos.y <= stepHeight) pos.z = t.z;
                }

                float ground = world.MaxSupport(pos, radius, stepHeight, bodyHeight);
                if (ground >= VoxelWorld.OutsideHeight) ground = pos.y;
                if (pos.y > ground + 0.001f)
                {
                    verticalVelocity += gravity * dt;
                    pos.y += verticalVelocity * dt;
                    if (pos.y <= ground) { pos.y = ground; verticalVelocity = 0f; }
                }
                else
                {
                    verticalVelocity = 0f;
                    pos.y = Mathf.MoveTowards(pos.y, ground, stepUpSpeed * dt);
                }
            }
            else
            {
                pos += move * (moveSpeed * dt);
            }
            transform.position = pos;

            if (character != null) character.SetMoveSpeed(moveAmount);
            if (pos.y < fallRespawnY) Respawn();
        }

        public void Respawn()
        {
            transform.position = spawnPos;
            transform.rotation = spawnRot;
            verticalVelocity = 0f;
        }
    }
}
