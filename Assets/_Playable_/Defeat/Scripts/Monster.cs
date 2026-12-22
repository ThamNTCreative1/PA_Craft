using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>
    /// Sprunki ragdoll standing on the plank.
    /// Standing: hip_mid is pinned to the plank, every limb balances back to its authored angle (wobbles when hit).
    /// Knocked: pin released, limp ragdoll pushed off the plank. Anchored monsters (the middle one) never get
    /// knocked by the weapon - only the bomb can take them down.
    /// Acid: skin removed (white skeleton left), body sinks slowly.
    /// </summary>
    public class Monster : MonoBehaviour
    {
        public enum State
        {
            Standing,
            Knocked,
            Dissolved
        }

        [SerializeField] private bool _anchored;
        [SerializeField] private Rigidbody2D[] _parts;
        [SerializeField] private float[] _balanceForce;
        [Tooltip("Pose offset (degrees) added to each part's authored angle - chest leans like in the reference.")]
        [SerializeField] private float[] _balanceAngle;
        [SerializeField] private HingeJoint2D _pin;
        [SerializeField] private GameObject[] _skins;
        [SerializeField] private GameObject[] _meats;
        [Tooltip("Anchored monsters do not collide with the weapon (it would shove them around); they only wobble.")]
        [SerializeField] private Weapon _weapon;
        [SerializeField] private float _wobbleRadius = 0.2f;

        [Header("Balance")] [SerializeField] private float _balanceGain = 25f;
        [SerializeField] [Range(0f, 1f)] private float _balanceBlend = 0.2f;
        [SerializeField] private float _anchoredBalanceBlend = 0.85f;
        [SerializeField] private float _maxSpin = 900f;

        [Header("Hits")] [SerializeField] private float _minHitSpeed = 0.8f;
        [SerializeField] private float _knockImpulse = 2.2f;
        [SerializeField] private float _knockLift = 0.3f;
        [SerializeField] private float _anchoredWobbleImpulse = 0.15f;

        [Header("Explosion")] [SerializeField] private float _explodeJointBreakForce = 250f;

        [Header("Acid")] [SerializeField] private float _acidDamping = 7f;
        [SerializeField] private float _acidGravity = 0.35f;

        private float[] _upright;
        private State _state = State.Standing;
        private float _lastWobble;

        public State CurrentState => _state;
        public bool IsAnchored => _anchored;
        public bool IsStanding => _state == State.Standing;

        public Vector2 Center
        {
            get
            {
                if (_pin != null) return _pin.attachedRigidbody.position;
                return transform.position;
            }
        }

        private void Awake()
        {
            MatchJointAnchorsToPose();
            IgnoreSelfCollisions();

            _upright = new float[_parts.Length];
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null) continue;
                _upright[i] = _parts[i].rotation;
                if (_balanceAngle != null && i < _balanceAngle.Length) _upright[i] += _balanceAngle[i];
            }

            SetLimits(true);
        }

        /// <summary>Call after the weapon is (re)activated: disabling a collider resets IgnoreCollision.</summary>
        public void IgnoreWeapon()
        {
            if (!_anchored || _weapon == null) return;
            Collider2D[] mine = GetComponentsInChildren<Collider2D>(true);
            Collider2D[] blade = _weapon.GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < mine.Length; i++)
            {
                for (int j = 0; j < blade.Length; j++) Physics2D.IgnoreCollision(mine[i], blade[j], true);
            }
        }

        private void MatchJointAnchorsToPose()
        {
            HingeJoint2D[] joints = GetComponentsInChildren<HingeJoint2D>(true);
            for (int i = 0; i < joints.Length; i++)
            {
                HingeJoint2D j = joints[i];
                Vector3 world = j.transform.TransformPoint(j.anchor);
                j.autoConfigureConnectedAnchor = false;
                j.connectedAnchor = j.connectedBody != null ? (Vector2)j.connectedBody.transform.InverseTransformPoint(world) : (Vector2)world;
            }
        }

        private void IgnoreSelfCollisions()
        {
            Collider2D[] cols = GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                for (int j = i + 1; j < cols.Length; j++) Physics2D.IgnoreCollision(cols[i], cols[j], true);
            }
        }

        private void SetLimits(bool on)
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null) continue;
                HingeJoint2D[] joints = _parts[i].GetComponents<HingeJoint2D>();
                for (int j = 0; j < joints.Length; j++)
                {
                    if (joints[j] != _pin) joints[j].useLimits = on;
                }
            }
        }

        private void FixedUpdate()
        {
            if (_state != State.Standing) return;
            if (_anchored) CheckWobble();
            float blend = _anchored ? _anchoredBalanceBlend : _balanceBlend;
            for (int i = 0; i < _parts.Length; i++)
            {
                Rigidbody2D rb = _parts[i];
                if (rb == null) continue;
                float strength = _balanceForce != null && i < _balanceForce.Length ? _balanceForce[i] / 500f : 1f;
                float error = Mathf.DeltaAngle(rb.rotation, _upright[i]);
                float wanted = Mathf.Clamp(error * _balanceGain * Mathf.Max(0.2f, strength), -_maxSpin, _maxSpin);
                rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, wanted, blend);
            }
        }

        private void CheckWobble()
        {
            if (_weapon == null || !_weapon.gameObject.activeInHierarchy || _weapon.IsGhost) return;
            float r2 = _wobbleRadius * _wobbleRadius;
            for (int b = 0; b <= 4; b++)
            {
                Vector2 p = _weapon.GetBladePoint(b / 4f);
                for (int i = 0; i < _parts.Length; i++)
                {
                    if (_parts[i] != null && (_parts[i].position - p).sqrMagnitude < r2)
                    {
                        OnWeaponHit(_weapon.Velocity, _parts[i]);
                        return;
                    }
                }
            }
        }

        // ------------------------------------------------------------ gameplay

        /// <summary>The weapon touched one of the limbs.</summary>
        public void OnWeaponHit(Vector2 weaponVelocity, Rigidbody2D part)
        {
            if (_state != State.Standing) return;
            float speed = weaponVelocity.magnitude;
            if (speed < _minHitSpeed) return;

            if (_anchored)
            {
                // the middle one only sways
                if (Time.time - _lastWobble < 0.35f) return;
                _lastWobble = Time.time;
                if (part != null) part.AddForce(weaponVelocity.normalized * _anchoredWobbleImpulse * part.mass, ForceMode2D.Impulse);
                DefeatGame game = DefeatGame.Instance;
                if (game != null) game.OnMonsterHit(this, part != null ? part.position : Center, false);
                return;
            }

            float side = Mathf.Sign(Center.x - (DefeatGame.Instance != null ? DefeatGame.Instance.PlankCenterX : 0f));
            if (side == 0f) side = 1f;
            Vector2 dir = weaponVelocity.normalized;
            // always carry the monster away from the plank centre so it actually falls off
            dir = new Vector2(Mathf.Abs(dir.x) < 0.3f ? side : dir.x, 0f).normalized + Vector2.up * _knockLift;
            Knock(dir.normalized, part != null ? part.position : Center);
        }

        /// <summary>The plank tilted too far: slide off its lower end.</summary>
        public void SlideOff(float direction)
        {
            if (_state != State.Standing || _anchored) return;
            Knock(new Vector2(direction, _knockLift * 0.5f).normalized, Center);
        }

        public void Knock(Vector2 direction, Vector2 point)
        {
            if (_state != State.Standing || _anchored) return;
            _state = State.Knocked;
            if (_pin != null) _pin.enabled = false;
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null) _parts[i].AddForce(direction * _knockImpulse * _parts[i].mass, ForceMode2D.Impulse);
            }

            DefeatGame game = DefeatGame.Instance;
            if (game != null) game.OnMonsterHit(this, point, true);
        }

        /// <summary>Bomb: everybody - anchored or not - is blown apart.</summary>
        public void Explode(Vector2 center, float force, float radius)
        {
            if (_state == State.Dissolved) return;
            _state = State.Knocked;
            if (_pin != null) _pin.enabled = false;

            HingeJoint2D[] joints = GetComponentsInChildren<HingeJoint2D>();
            for (int i = 0; i < joints.Length; i++) joints[i].breakForce = _explodeJointBreakForce;

            for (int i = 0; i < _parts.Length; i++)
            {
                Rigidbody2D rb = _parts[i];
                if (rb == null) continue;
                Vector2 d = rb.position - center;
                float falloff = Mathf.Clamp01(1f - d.magnitude / radius) * 0.6f + 0.4f;
                Vector2 dir = (d.normalized + Vector2.up * 0.8f).normalized;
                rb.AddForce(dir * force * falloff * rb.mass, ForceMode2D.Impulse);
                rb.AddTorque(Random.Range(-1f, 1f) * force * 0.02f * rb.mass, ForceMode2D.Impulse);
            }
        }

        public void OnAcid(Vector2 point)
        {
            if (_state == State.Dissolved) return;
            if (_state == State.Standing && _anchored) return; // safety: cannot happen while pinned
            _state = State.Dissolved;
            if (_pin != null) _pin.enabled = false;

            for (int i = 0; i < _skins.Length; i++)
            {
                if (_skins[i] != null) _skins[i].SetActive(false);
            }

            for (int i = 0; i < _meats.Length; i++)
            {
                if (_meats[i] != null) _meats[i].SetActive(false);
            }

            for (int i = 0; i < _parts.Length; i++)
            {
                Rigidbody2D rb = _parts[i];
                if (rb == null) continue;
                rb.linearDamping = _acidDamping;
                rb.angularDamping = 2f;
                rb.gravityScale = _acidGravity;
            }

            DefeatGame game = DefeatGame.Instance;
            if (game != null) game.OnMonsterDissolved(this, point);
        }
    }
}
