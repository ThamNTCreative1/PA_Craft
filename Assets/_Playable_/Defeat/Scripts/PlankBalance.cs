using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>
    /// The plank on top of the pillar. Kinematic (the pinned monsters cannot tip it over by their weight):
    /// - the sword blade pressing on it rotates it so its surface follows the blade;
    /// - a spring brings it back to level;
    /// - past _slideAngle the monsters on the lower half slide off (handled by DefeatGame).
    /// </summary>
    public class PlankBalance : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private Weapon _weapon;
        [SerializeField] private float _halfLength = 1.68f;
        [SerializeField] private float _halfThickness = 0.14f;
        [SerializeField] private float _maxAngle = 14f;
        [SerializeField] private float _slideAngle = 8f;
        [SerializeField] private float _spring = 18f;
        [SerializeField] private float _damping = 5f;
        [SerializeField] private float _pushGain = 1f;
        [Tooltip("Max tilt the sword can add per physics step (degrees) - no sudden snaps.")]
        [SerializeField] private float _maxPushPerStep = 3f;
        [Tooltip("How far past the plank surface the sword can be and still drag the plank with it.")]
        [SerializeField] private float _followDepth = 1.2f;

        private float _angle;
        private float _angularVelocity;
        private Vector2 _pivot;
        private bool _engaged;
        private bool _pressDown = true;

        public Rigidbody2D Body => _rb;
        public float Angle => _angle;
        public float SlideAngle => _slideAngle;
        public bool Free { get; set; }

        private void Awake()
        {
            _pivot = _rb.position;
            _angle = Mathf.DeltaAngle(0f, _rb.rotation);
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            // spring back to level
            _angularVelocity += (-_angle * _spring - _angularVelocity * _damping) * dt;
            _angle += _angularVelocity * dt;

            // the blade pushes the surface. A freshly appeared (ghost) or resting sword does not start a push;
            // once a moving sword has engaged the plank, holding it still keeps the plank pressed.
            bool usable = !Free && _weapon != null && _weapon.gameObject.activeInHierarchy && !_weapon.IsGhost;
            if (!usable) _engaged = false;
            Vector2 v = usable ? _weapon.Velocity : Vector2.zero;
            bool moving = v.sqrMagnitude > 0.09f;
            if (moving && Mathf.Abs(v.y) > 0.05f) _pressDown = v.y < 0f;
            if (usable && (moving || _engaged))
            {
                float before = _angle;
                bool touched = false;
                for (int i = 0; i <= 4; i++) touched |= Push(_weapon.GetBladePoint(i / 4f), _pressDown);
                float pushed = Mathf.Clamp(_angle - before, -_maxPushPerStep, _maxPushPerStep);
                _angle = before + pushed;
                if (pushed != 0f) _angularVelocity = Mathf.Lerp(_angularVelocity, pushed / dt, 0.5f);
                else if (touched) _angularVelocity = 0f; // held in place: no spring-back
                _engaged = touched;
            }

            if (_angle > _maxAngle)
            {
                _angle = _maxAngle;
                if (_angularVelocity > 0f) _angularVelocity = 0f;
            }
            else if (_angle < -_maxAngle)
            {
                _angle = -_maxAngle;
                if (_angularVelocity < 0f) _angularVelocity = 0f;
            }

            _rb.MovePosition(_pivot);
            _rb.MoveRotation(_angle);
        }

        /// <returns>true if this blade point is in contact (inside the follow region).</returns>
        private bool Push(Vector2 point, bool down)
        {
            Vector2 d = point - _pivot;
            float rad = -_angle * Mathf.Deg2Rad;
            float cs = Mathf.Cos(rad), sn = Mathf.Sin(rad);
            float lx = d.x * cs - d.y * sn;
            float ly = d.x * sn + d.y * cs;
            if (Mathf.Abs(lx) > _halfLength || Mathf.Abs(lx) < 0.2f) return false;

            // pressing down -> the surface follows the sword down (even if it got ahead of the plank);
            // pushing up -> the underside follows it up
            if (down && (ly > _halfThickness || ly < -_halfThickness - _followDepth)) return false;
            if (!down && (ly < -_halfThickness || ly > _halfThickness + _followDepth)) return false;
            float surface = down ? _halfThickness : -_halfThickness;
            float delta = Mathf.Atan2(ly - surface, Mathf.Abs(lx)) * Mathf.Rad2Deg * Mathf.Sign(lx) * _pushGain;
            _angle += delta;
            return true;
        }
    }
}
