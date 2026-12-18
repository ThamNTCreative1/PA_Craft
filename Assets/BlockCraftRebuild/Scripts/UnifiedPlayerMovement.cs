using UnityEngine;

namespace BlockCraft
{
    public class UnifiedPlayerMovement : MonoBehaviour
    {
        public Joystick joystick;
        public float moveSpeed = 5f;
        public Transform playerCamera;
        public float rotationSensitivity = 5f;
        public float jumpForce = 10f;
        public LayerMask wallLayer;
        public Animator animator;
        public float groundDistance = 1.1f;
        public LayerMask groundLayer;
        public GameObject player;
        public Transform startingPoint;

        private Rigidbody rb;
        private bool isGrounded;

        private void Start() { rb = GetComponent<Rigidbody>(); }

        private void Update()
        {
            isGrounded = Physics.Raycast(transform.position, Vector3.down, groundDistance, groundLayer);
            HandleMovement();
        }

        private void HandleMovement()
        {
            float h = joystick.Horizontal;
            float v = joystick.Vertical;
            bool turning = Mathf.Abs(h) > 0.1f;
            bool moving = Mathf.Abs(v) > 0.1f;

            if (turning || moving) SoundManager.Instance.PlayLoop(SoundManager.Instance.moveLoopSound);
            else SoundManager.Instance.StopLoop();

            if (turning) transform.Rotate(0f, h * rotationSensitivity * Time.deltaTime, 0f);
            if (moving)
            {
                Vector3 move = transform.forward * v * moveSpeed * Time.deltaTime;
                rb.MovePosition(transform.position + move);
                PreventWallPenetration(move);
            }
            if (HasParameter("MoveSpeed")) animator.SetFloat("MoveSpeed", Mathf.Abs(v));
        }

        private void PreventWallPenetration(Vector3 direction)
        {
            RaycastHit hit;
            if (!Physics.Raycast(transform.position, direction, out hit, 0.5f, wallLayer)) return;
            StopBody();
            SoundManager.Instance.PlaySFX(SoundManager.Instance.wallHitSound);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Teleport") || startingPoint == null) return;
            StopBody();
            transform.position = startingPoint.position;
        }

        public void Jump()
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                if (HasParameter("Jump")) animator.SetTrigger("Jump");
            }
            SoundManager.Instance.PlaySFX(SoundManager.Instance.jumpSound);
        }

        private void StopBody()
        {
#pragma warning disable 618
            rb.velocity = Vector3.zero;
#pragma warning restore 618
        }

        private bool HasParameter(string parameterName)
        {
            if (animator == null || !animator.isActiveAndEnabled) return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == parameterName) return true;
            return false;
        }
    }
}
