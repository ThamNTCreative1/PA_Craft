using UnityEngine;

namespace BlastTNT
{
    public enum MobKind
    {
        Zombie,
        Creeper,
        Skeleton,
    }

    /// <summary>
    /// Blocky mob (zombie / creeper / skeleton). Parts are built by the scene builder; the walk cycle
    /// is a few rotations in code (no Animator, no blend trees). Death = red flash, knock back,
    /// tip over, then the game spawns a smoke puff and the mob goes back to the pool.
    /// </summary>
    public class Mob : MonoBehaviour
    {
        public static bool Frozen;

        [SerializeField] private MobKind _kind;
        [SerializeField] private Transform _visual;
        [SerializeField] private Transform _head;
        [SerializeField] private Transform _armL;
        [SerializeField] private Transform _armR;
        [SerializeField] private Transform _legL;
        [SerializeField] private Transform _legR;
        [Tooltip("Creeper back legs")]
        [SerializeField] private Transform _legL2;
        [SerializeField] private Transform _legR2;
        [SerializeField] private Renderer[] _renderers;
        [SerializeField] private Material _normal;
        [SerializeField] private Material _hurt;
        [SerializeField] private float _legSwing = 38f;
        [SerializeField] private float _stepRate = 7f;
        [SerializeField] private float _deathTime = 0.9f;

        public MobKind Kind { get { return _kind; } }
        public bool Alive { get; private set; }
        public bool Walking { get; private set; }
        public bool Dying { get; private set; }
        public int Claims;

        private Vector3 _target;
        private float _speed;
        private float _phase;
        private float _deathT;
        private float _spawnT;
        private Vector3 _knock;
        private float _fallSide;
        private float _attackT = -1f;

        public void Spawn(Vector3 position, Vector3 target, float speed)
        {
            transform.position = position;
            _target = target;
            _speed = speed;
            _phase = Random.Range(0f, 6f);
            Alive = true;
            Walking = true;
            Dying = false;
            Claims = 0;
            _spawnT = 0f;
            _attackT = -1f;
            if (_visual != null)
            {
                _visual.localRotation = Quaternion.identity;
                _visual.localPosition = Vector3.zero;
                _visual.localScale = Vector3.one * 0.01f;
            }

            SetMaterial(_normal);
            Face(target - position);
            gameObject.SetActive(true);
        }

        /// <summary>Static decoration (e.g. skeleton on the watch tower).</summary>
        public void Idle()
        {
            Alive = false;
            Walking = false;
        }

        public void StopWalking()
        {
            Walking = false;
        }

        /// <summary>Start (or resume) walking towards a target without replaying the spawn pop.</summary>
        public void Walk(Vector3 target, float speed)
        {
            if (!Alive) return;
            _target = target;
            _speed = speed;
            Walking = true;
        }

        /// <summary>Reached the cannon: stop and swing arms.</summary>
        public void Attack()
        {
            Walking = false;
            _attackT = 0f;
        }

        public void Kill(Vector3 explosion, float force)
        {
            if (!Alive) return;
            Alive = false;
            Walking = false;
            Dying = true;
            _deathT = 0f;
            Vector3 away = transform.position - explosion;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = new Vector3(Random.Range(-1f, 1f), 0f, 1f);
            _knock = away.normalized * force + Vector3.up * force * 0.9f;
            _fallSide = Random.value < 0.5f ? -1f : 1f;
            SetMaterial(_hurt);
        }

        /// <summary>True once the death animation is over (game spawns the puff then hides it).</summary>
        public bool DeathFinished { get { return Dying && _deathT >= _deathTime; } }

        public void Hide()
        {
            Dying = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Frozen) return;
            float dt = Time.deltaTime;
            if (Dying)
            {
                UpdateDeath(dt);
                return;
            }

            if (_spawnT < 1f && _visual != null)
            {
                _spawnT = Mathf.Min(1f, _spawnT + dt * 4f);
                float s = _spawnT < 0.7f ? _spawnT / 0.7f * 1.1f : Mathf.Lerp(1.1f, 1f, (_spawnT - 0.7f) / 0.3f);
                _visual.localScale = new Vector3(s, s, s);
            }

            if (Walking)
            {
                Vector3 to = _target - transform.position;
                to.y = 0f;
                float dist = to.magnitude;
                if (dist > 0.05f)
                {
                    Vector3 step = to / dist * Mathf.Min(dist, _speed * dt);
                    transform.position += step;
                    Face(to);
                }

                _phase += dt * _stepRate * Mathf.Clamp(_speed, 0.4f, 2f);
                Pose(Mathf.Sin(_phase), dt);
            }
            else if (_attackT >= 0f)
            {
                _attackT += dt;
                float swing = Mathf.Sin(_attackT * 14f);
                Pose(0f, dt);
                if (_kind != MobKind.Creeper)
                {
                    SetRot(_armL, -90f + swing * 35f);
                    SetRot(_armR, -90f - swing * 35f);
                }
                else if (_visual != null)
                {
                    float s = 1f + Mathf.Abs(swing) * 0.12f;
                    _visual.localScale = new Vector3(s, s, s);
                }
            }
            else
            {
                Pose(Mathf.Sin(Time.time * 1.5f) * 0.08f, dt);
            }
        }

        private void Pose(float s, float dt)
        {
            float a = s * _legSwing;
            SetRot(_legL, a);
            SetRot(_legR, -a);
            SetRot(_legL2, -a);
            SetRot(_legR2, a);
            if (_kind == MobKind.Zombie)
            {
                // arms stretched forward, slight sway
                SetRot(_armL, -88f + s * 6f);
                SetRot(_armR, -88f - s * 6f);
            }
            else if (_kind == MobKind.Skeleton)
            {
                SetRot(_armL, -a * 0.8f);
                SetRot(_armR, -80f + s * 4f); // bow arm
            }

            if (_head != null) _head.localRotation = Quaternion.Euler(0f, Mathf.Sin(_phase * 0.37f) * 12f, 0f);
        }

        private void UpdateDeath(float dt)
        {
            _deathT += dt;
            _knock.y -= 18f * dt;
            Vector3 p = transform.position + _knock * dt;
            if (p.y < 0f)
            {
                p.y = 0f;
                _knock = new Vector3(_knock.x * 0.6f, 0f, _knock.z * 0.6f);
            }

            transform.position = p;
            if (_visual != null)
            {
                // Minecraft death: tip over sideways
                float t = Mathf.Clamp01(_deathT / 0.4f);
                _visual.localRotation = Quaternion.Euler(0f, 0f, 90f * t * _fallSide);
            }

            // stay red while dying
            if (_deathT > _deathTime * 0.75f && _visual != null)
            {
                float s = Mathf.Lerp(1f, 0.2f, (_deathT - _deathTime * 0.75f) / (_deathTime * 0.25f));
                _visual.localScale = new Vector3(s, s, s);
            }
        }

        private void Face(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }

        private static void SetRot(Transform t, float xDegrees)
        {
            if (t != null) t.localRotation = Quaternion.Euler(xDegrees, 0f, 0f);
        }

        private void SetMaterial(Material m)
        {
            if (m == null || _renderers == null) return;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null) _renderers[i].sharedMaterial = m;
            }
        }
    }
}
