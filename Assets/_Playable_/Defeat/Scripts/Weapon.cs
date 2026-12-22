using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>
    /// Sword held by the finger: a kinematic body that chases the touch point, so it physically pokes the plank
    /// and the monsters. Tilts a little in the direction it moves.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private BoxCollider2D _blade;
        [SerializeField] private float _maxSpeed = 30f;
        [SerializeField] private float _baseAngle = 45f; // upright: handle at the finger, tip up
        [SerializeField] private float _swingAngle = 0f;
        [SerializeField] private float _swingPerSpeed = 3f;
        [SerializeField] private float _minY = -1.5f;
        [Tooltip("Margin around monster limbs the blade must clear before it becomes solid.")]
        [SerializeField] private float _clearMargin = 0.08f;

        private Vector2 _target;
        private Vector2 _velocity;
        private float _angle;
        private bool _ghost;
        private Collider2D[] _obstacles = new Collider2D[0];

        public Vector2 Velocity => _velocity;

        /// <summary>True right after appearing inside a monster: no collisions until the blade is clear.</summary>
        public bool IsGhost => _ghost;

        public void SetObstacles(Collider2D[] obstacles)
        {
            _obstacles = obstacles ?? new Collider2D[0];
        }

        /// <summary>Point along the blade: 0 = guard, 1 = tip (world space).</summary>
        public Vector2 GetBladePoint(float t)
        {
            if (_blade == null) return _rb.position;
            float x = Mathf.Lerp(-0.5f, 0.5f, t) * _blade.size.x + _blade.offset.x;
            return _blade.transform.TransformPoint(new Vector3(x, _blade.offset.y, 0f));
        }

        private void Awake()
        {
            _target = _rb.position;
            _angle = _baseAngle;
        }

        public void Show(Vector2 position)
        {
            gameObject.SetActive(true);
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            _rb.position = position;
            _target = position;
            _velocity = Vector2.zero;
            _angle = _baseAngle;
            _rb.rotation = _angle;
            transform.rotation = Quaternion.Euler(0f, 0f, _angle);

            // appearing inside the monsters must not fling them: stay a ghost until the blade is clear
            _ghost = true;
            if (_blade != null) _blade.enabled = false;
            TrySolidify();
        }

        private void TrySolidify()
        {
            if (!_ghost || BladeOverlapsObstacle()) return;
            _ghost = false;
            if (_blade != null) _blade.enabled = true;
            // re-enabling the collider resets IgnoreCollision (anchored monster)
            DefeatGame game = DefeatGame.Instance;
            if (game != null) game.OnWeaponSolid();
        }

        private bool BladeOverlapsObstacle()
        {
            for (int b = 0; b <= 6; b++)
            {
                Vector2 p = GetBladePoint(b / 6f);
                for (int i = 0; i < _obstacles.Length; i++)
                {
                    Collider2D c = _obstacles[i];
                    if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                    // manual AABB test: Luna translates Bounds.Expand(float) into invalid JS
                    Bounds bounds = c.bounds;
                    Vector3 min = bounds.min;
                    Vector3 max = bounds.max;
                    if (p.x >= min.x - _clearMargin && p.x <= max.x + _clearMargin &&
                        p.y >= min.y - _clearMargin && p.y <= max.y + _clearMargin) return true;
                }
            }

            return false;
        }

        public void Hide()
        {
            _velocity = Vector2.zero;
            gameObject.SetActive(false);
        }

        public void SetTarget(Vector2 target)
        {
            _target = new Vector2(target.x, Mathf.Max(_minY, target.y));
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector2 next = Vector2.MoveTowards(_rb.position, _target, _maxSpeed * dt);
            _velocity = (next - _rb.position) / dt;
            _rb.MovePosition(next);

            float wanted = _baseAngle + Mathf.Clamp(-_velocity.x * _swingPerSpeed, -_swingAngle, _swingAngle);
            _angle = Mathf.LerpAngle(_angle, wanted, 0.25f);
            _rb.MoveRotation(_angle);

            if (_ghost) TrySolidify();
        }
    }
}
