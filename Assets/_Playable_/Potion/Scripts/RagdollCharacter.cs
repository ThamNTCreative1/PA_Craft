using DG.Tweening;
using UnityEngine;

namespace PotionPlayable
{
    /// <summary>
    /// 2D ragdoll character, behaviour copied from the reference playable:
    /// - Standing (enemies, and the player before the potion): limbs rotation-locked, hip pinned to the kinematic Hip.
    /// - Player after the potion: free "active ragdoll". While dragged its HEAD is pulled to the finger by a
    ///   TargetJoint2D (10000 / freq 5 / damping 1, the reference values) and the body dangles; released, it keeps
    ///   itself upright and floats down onto whatever is below.
    /// - Enemies when killed: limp ragdoll whose joints can break (dismemberment).
    /// </summary>
    public class RagdollCharacter : MonoBehaviour
    {
        [SerializeField] private bool _isPlayer;
        [SerializeField] private Rigidbody2D _hip;
        [SerializeField] private HingeJoint2D _pin;
        [SerializeField] private Rigidbody2D[] _parts;
        [SerializeField] private SpriteRenderer[] _skins;
        [SerializeField] private Sprite[] _powerSkins;
        [SerializeField] private GameObject _hint;
        [SerializeField] private Transform _head;

        [Tooltip("Torso + legs: joint limits are off while standing; these are kept upright by the active-ragdoll balance.")]
        [SerializeField] private Rigidbody2D[] _torso;

        [Header("Enemy")] [SerializeField] private float _health = 6f;
        [SerializeField] private float _minHitSpeed = 1.5f;
        [SerializeField] private float _deathImpulse = 6f;
        [SerializeField] private float _deathJointBreakForce = 1000f;

        [Header("Player (active ragdoll)")] [SerializeField] private string _grabPartName = "head_mid";
        [SerializeField] private float _dragFrequency = 5f;
        [SerializeField] private float _dragDamping = 1f;
        [SerializeField] private float _dragMaxForce = 10000f;
        [SerializeField] private float _airDamping = 2f;
        [SerializeField] private float _balanceGain = 20f;
        [SerializeField] private float _balanceMaxSpin = 900f;

        [Header("Enemy wobble (alive)")]
        [Tooltip("How hard an alive enemy pulls itself back upright (lower = floppier).")]
        [SerializeField] private float _enemyBalanceGain = 80f;
        [Tooltip("0..1 - how much of the corrective spin is applied each physics step (lower = keeps more momentum = more wobble).")]
        [SerializeField] [Range(0f, 1f)] private float _enemyBalanceBlend = 0.12f;

        private float[] _upright;
        private TargetJoint2D _dragJoint;
        private Rigidbody2D _grabBody;
        private bool _active;
        private bool _dragging;
        private bool _dead;
        private bool _powered;

        public bool IsPlayer => _isPlayer;
        public bool IsDead => _dead;
        public bool IsPowered => _powered;
        public bool IsDragging => _dragging;
        public Transform Head => _head;

        private void Awake()
        {
            MatchJointAnchorsToPose();
            IgnoreSelfCollisions();
            SnapToGround();

            _upright = new float[_torso != null ? _torso.Length : 0];
            for (int i = 0; i < _upright.Length; i++)
            {
                if (_torso[i] != null) _upright[i] = _torso[i].rotation;
            }

            if (_hint != null) _hint.SetActive(false);

            if (_isPlayer)
            {
                // player stands stiff until the potion turns it into an active ragdoll
                SetLimits(false);
                SetFrozen(true);
                CreateDragJoint();
            }
            else
            {
                // enemies: hip pinned, natural joint limits, soft balance -> they wobble when hit
                SetLimits(true);
                SetFrozen(false);
            }
        }

        private System.Collections.IEnumerator Start()
        {
            // joints pull the limbs a bit on the first physics steps; settle, then put the feet on the floor
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            SettleOnGround();
            for (int i = 0; i < 15; i++) yield return new WaitForFixedUpdate();
            SettleOnGround();
        }

        // ---------------------------------------------------------------- setup helpers

        /// <summary>Recompute every joint's connected anchor from the authored pose so joints hold that pose exactly.</summary>
        private void MatchJointAnchorsToPose()
        {
            HingeJoint2D[] joints = GetComponentsInChildren<HingeJoint2D>(true);
            for (int i = 0; i < joints.Length; i++)
            {
                HingeJoint2D j = joints[i];
                if (j.connectedBody == null) continue;
                Vector3 world = j.transform.TransformPoint(j.anchor);
                j.autoConfigureConnectedAnchor = false;
                j.connectedAnchor = j.connectedBody.transform.InverseTransformPoint(world);
            }
        }

        private void IgnoreSelfCollisions()
        {
            Collider2D[] cols = GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < cols.Length; i++)
            {
                for (int j = i + 1; j < cols.Length; j++)
                {
                    Physics2D.IgnoreCollision(cols[i], cols[j], true);
                }
            }
        }

        private float LowestPoint()
        {
            float lowest = float.MaxValue;
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null) continue;
                Collider2D[] cols = _parts[i].GetComponents<Collider2D>();
                for (int c = 0; c < cols.Length; c++)
                {
                    if (!cols[c].isTrigger && cols[c].enabled) lowest = Mathf.Min(lowest, cols[c].bounds.min.y);
                }
            }

            return lowest;
        }

        /// <summary>Lower the whole character so its lowest limb rests on the floor under it.</summary>
        /// <remarks>
        /// Runs in Awake, before physics has synced the transforms, so it measures sprite bounds (always current)
        /// instead of collider bounds. Physics2D.SyncTransforms is not available in Luna; the physics bodies pick up
        /// the moved transforms on the next simulation step, and SettleOnGround refines the result with colliders.
        /// </remarks>
        private void SnapToGround()
        {
            if (_hip == null || _parts == null) return;
            float lowest = float.MaxValue;
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr.enabled && sr.sprite != null && sr.GetComponentInParent<Rigidbody2D>() != _hip)
                {
                    lowest = Mathf.Min(lowest, sr.bounds.min.y);
                }
            }

            float groundY;
            if (lowest == float.MaxValue || !FindGround(_hip.transform.position, out groundY)) return;
            float gap = lowest - groundY;
            if (Mathf.Abs(gap) < 0.001f) return;
            transform.position -= new Vector3(0f, gap, 0f);
        }

        private void SettleOnGround()
        {
            if (_hip == null || _parts == null || _dead || _active) return;
            float lowest = LowestPoint();
            float groundY;
            if (lowest == float.MaxValue || !FindGround(_hip.position, out groundY)) return;
            float gap = lowest - groundY;
            if (Mathf.Abs(gap) < 0.002f) return;

            Vector2 offset = new Vector2(0f, -gap);
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null) _parts[i].position += offset;
            }

            _hip.position += offset;
        }

        private bool FindGround(Vector2 from, out float groundY)
        {
            groundY = 0f;
            RaycastHit2D[] hits = Physics2D.RaycastAll(from + Vector2.up * 0.5f, Vector2.down, 40f);
            float best = float.MinValue;
            bool found = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D c = hits[i].collider;
                if (c == null || c.isTrigger) continue;
                Rigidbody2D rb = c.attachedRigidbody;
                if (rb != null && rb.bodyType != RigidbodyType2D.Static) continue;
                if (hits[i].point.y > best)
                {
                    best = hits[i].point.y;
                    found = true;
                }
            }

            if (found) groundY = best;
            return found;
        }

        private void CreateDragJoint()
        {
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null && _parts[i].name == _grabPartName) _grabBody = _parts[i];
            }

            if (_grabBody == null && _parts.Length > 0) _grabBody = _parts[0];
            if (_grabBody == null) return;

            _dragJoint = _grabBody.GetComponent<TargetJoint2D>();
            if (_dragJoint == null) _dragJoint = _grabBody.gameObject.AddComponent<TargetJoint2D>();
            _dragJoint.autoConfigureTarget = false;
            _dragJoint.anchor = Vector2.zero;
            _dragJoint.frequency = _dragFrequency;
            _dragJoint.dampingRatio = _dragDamping;
            _dragJoint.maxForce = _dragMaxForce;
            _dragJoint.enabled = false;
        }

        private void SetLimits(bool useLimits)
        {
            if (_torso != null)
            {
                for (int i = 0; i < _torso.Length; i++)
                {
                    if (_torso[i] == null) continue;
                    HingeJoint2D joint = _torso[i].GetComponent<HingeJoint2D>();
                    if (joint != null) joint.useLimits = useLimits;
                }
            }

            if (_pin != null) _pin.useLimits = useLimits;
        }

        /// <summary>Lock the rotation of every limb: standing characters stay perfectly straight.</summary>
        private void SetFrozen(bool frozen)
        {
            if (_parts == null) return;
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] == null) continue;
                _parts[i].constraints = frozen ? RigidbodyConstraints2D.FreezeRotation : RigidbodyConstraints2D.None;
                if (frozen) _parts[i].angularVelocity = 0f;
            }
        }

        /// <summary>Standing statue -> free ragdoll.</summary>
        private void BecomeRagdoll()
        {
            SetFrozen(false);
            SetLimits(true);
            if (_pin != null) _pin.enabled = false;
        }

        // ---------------------------------------------------------------- player

        public void ShowHint(bool show)
        {
            if (_hint != null) _hint.SetActive(show && !_dead);
        }

        public void PowerUp()
        {
            if (_powered) return;
            _powered = true;

            int count = Mathf.Min(_skins.Length, _powerSkins.Length);
            for (int i = 0; i < count; i++)
            {
                if (_skins[i] != null && _powerSkins[i] != null) _skins[i].sprite = _powerSkins[i];
            }

            for (int i = 0; i < _skins.Length; i++)
            {
                if (_skins[i] == null) continue;
                SpriteRenderer sr = _skins[i];
                sr.DOKill();
                sr.color = new Color(1f, 0.4f, 0.4f, 1f);
                sr.DOColor(Color.white, 0.5f).SetLink(sr.gameObject);
            }

            if (_isPlayer) ActivateRagdoll();
        }

        /// <summary>From now on the player is a free ragdoll that balances itself upright when not dragged.</summary>
        private void ActivateRagdoll()
        {
            if (_active || _dead) return;
            _active = true;
            BecomeRagdoll();
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null) _parts[i].linearDamping = _airDamping;
            }
        }

        public void BeginDrag(Vector2 fingerWorld)
        {
            if (!_isPlayer || !_active || _dead || _dragJoint == null) return;
            _dragging = true;
            _dragJoint.target = fingerWorld;
            _dragJoint.enabled = true;
        }

        /// <summary>The head is pulled to the finger; the body dangles below it.</summary>
        public void DragTo(Vector2 fingerWorld)
        {
            if (_dragging && _dragJoint != null) _dragJoint.target = fingerWorld;
        }

        public void EndDrag()
        {
            _dragging = false;
            if (_dragJoint != null) _dragJoint.enabled = false;
        }

        private void FixedUpdate()
        {
            if (_dead) return;
            if (!_isPlayer)
            {
                Balance(_enemyBalanceGain, _enemyBalanceBlend);
                return;
            }

            if (!_active || _dragging) return;
            Balance(_balanceGain, 1f);
        }

        /// <summary>Velocity-based balance: torso and legs turn back to their authored (upright) angle.</summary>
        private void Balance(float gain, float blend)
        {
            for (int i = 0; i < _upright.Length; i++)
            {
                Rigidbody2D rb = _torso[i];
                if (rb == null) continue;
                float error = Mathf.DeltaAngle(rb.rotation, _upright[i]);
                float wanted = Mathf.Clamp(error * gain, -_balanceMaxSpin, _balanceMaxSpin);
                rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, wanted, blend);
            }
        }

        // ---------------------------------------------------------------- enemy

        public void TakeHit(float speed, Vector2 point, Vector2 direction, RagdollPart part)
        {
            if (_isPlayer || _dead || speed < _minHitSpeed) return;

            _health -= speed;
            PotionGame game = PotionGame.Instance;
            if (game != null) game.OnEnemyHit(point, speed);

            if (_health <= 0f) Kill(point, direction, part);
        }

        public void Kill(Vector2 point, Vector2 direction, RagdollPart part)
        {
            if (_dead) return;
            _dead = true;

            BecomeRagdoll();
            if (_hint != null) _hint.SetActive(false);
            if (part != null) part.ShowWound();

            // dead ragdolls can be torn apart, like in the reference
            HingeJoint2D[] joints = GetComponentsInChildren<HingeJoint2D>();
            for (int i = 0; i < joints.Length; i++)
            {
                if (joints[i] != _pin) joints[i].breakForce = _deathJointBreakForce;
            }

            Vector2 dir = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.up;
            dir = (dir + Vector2.up * 0.5f).normalized;
            for (int i = 0; i < _parts.Length; i++)
            {
                if (_parts[i] != null) _parts[i].AddForce(dir * _deathImpulse * _parts[i].mass, ForceMode2D.Impulse);
            }

            PotionGame game = PotionGame.Instance;
            if (game != null) game.OnEnemyKilled(this, point);
        }
    }
}
