using System;
using UnityEngine;

namespace PlantDefenders
{
    /// <summary>Drives one garden pest: walking, attack / spit, optional leap, optional breakable shell, death.</summary>
    public class GardenPest : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float speed = 0.4f;
        [Tooltip("Seconds from Attack() to the impact / shot")]
        [SerializeField] private float impactTime = 0.4f;
        [SerializeField] private float attackLength = 0.8f;
        [SerializeField] private float dieLength = 1f;

        [Header("Projectile (optional)")]
        [SerializeField] private ArcProjectile projectile;
        [SerializeField] private Transform muzzle;
        [SerializeField] private float flightTime = 0.9f;
        [SerializeField] private float arcHeight = 1.5f;

        [Header("Leap (optional)")]
        [SerializeField] private bool canLeap;
        [SerializeField] private float leapStart = 0.25f;
        [SerializeField] private float leapEnd = 0.8f;
        [SerializeField] private float leapLength = 1f;

        [Header("Shell (optional)")]
        [SerializeField] private GameObject[] shellParts;
        [SerializeField] private GameObject[] enragedParts;
        [SerializeField] private ArcProjectile shellBurst;
        [SerializeField] private float enragedFactor = 2f;

        private const int Free = 0, Attacking = 1, Leaping = 2, Dead = 3;
        private int _state;
        private float _time;
        private bool _walking, _fired, _enraged;
        private Vector3 _start, _target;

        // authored pose of every bone: the Die clip shrinks the rig, and a re-enabled Animator would keep that as its default
        private Transform[] _bones;
        private Vector3[] _restPosition, _restScale;
        private Quaternion[] _restRotation;

        /// <summary>Attack landed (projectile null) or shot fired.</summary>
        public event Action<GardenPest, ArcProjectile> Impact;
        public event Action<GardenPest> Died;

        public bool IsBusy { get { return _state != Free; } }
        public bool IsEnraged { get { return _enraged; } }

        /// <summary>0 when a game script moves the pest itself.</summary>
        public void SetSpeed(float value) { speed = value; }

        private void Awake()
        {
            _bones = transform.GetChild(0).GetComponentsInChildren<Transform>(true);
            _restPosition = new Vector3[_bones.Length];
            _restScale = new Vector3[_bones.Length];
            _restRotation = new Quaternion[_bones.Length];
            for (int i = 0; i < _bones.Length; i++)
            {
                _restPosition[i] = _bones[i].localPosition;
                _restScale[i] = _bones[i].localScale;
                _restRotation[i] = _bones[i].localRotation;
            }
        }

        public void SetWalking(bool walking)
        {
            _walking = walking;
            if (_state != Dead) animator.SetBool("Walking", walking);
        }

        public void Attack(Vector3 target)
        {
            if (_state != Free) return;
            Begin(Attacking, "Attack");
            _target = target;
        }

        /// <summary>Jump forward over an obstacle.</summary>
        public void Leap(float distance)
        {
            if (_state != Free || !canLeap) return;
            Begin(Leaping, "Leap");
            _target = _start + transform.forward * distance;
        }

        public void Hit()
        {
            if (_state == Free) animator.SetTrigger("Hit");
        }

        /// <summary>The shell bursts and the pest speeds up.</summary>
        public void BreakShell()
        {
            if (_enraged || _state == Dead || shellParts.Length == 0) return;
            SetEnraged(true);
            if (shellBurst == null) return;
            Vector3 p = shellParts[0].transform.position;
            Instantiate(shellBurst, p, transform.rotation).Launch(p, p, 0f, 0.01f);
        }

        public void Die()
        {
            if (_state == Dead) return;
            animator.speed = 1f;
            Begin(Dead, "Die");
        }

        /// <summary>Back to full health, for pooling. Works on a deactivated object.</summary>
        public void Revive()
        {
            gameObject.SetActive(false);
            for (int i = 0; i < _bones.Length; i++)
            {
                _bones[i].localPosition = _restPosition[i];
                _bones[i].localScale = _restScale[i];
                _bones[i].localRotation = _restRotation[i];
            }

            gameObject.SetActive(true);
            _state = Free;
            _walking = false;
            SetEnraged(false);
        }

        private void Begin(int state, string trigger)
        {
            _state = state;
            _time = 0f;
            _fired = false;
            _start = transform.position;
            animator.SetTrigger(trigger);
        }

        private void SetEnraged(bool value)
        {
            _enraged = value;
            animator.speed = value ? enragedFactor : 1f;
            for (int i = 0; i < shellParts.Length; i++) shellParts[i].SetActive(!value);
            for (int i = 0; i < enragedParts.Length; i++) enragedParts[i].SetActive(value);
        }

        private void Update()
        {
            float rate = _enraged && _state != Dead ? enragedFactor : 1f;
            float dt = Time.deltaTime * rate;
            if (_state == Free)
            {
                if (_walking) transform.position += transform.forward * (speed * dt);
                return;
            }

            _time += dt;
            if (_state == Attacking) UpdateAttack();
            else if (_state == Leaping) UpdateLeap();
            else if (_time >= dieLength)
            {
                if (Died != null) Died(this);
                gameObject.SetActive(false);
            }
        }

        private void UpdateAttack()
        {
            if (!_fired && _time >= impactTime)
            {
                _fired = true;
                ArcProjectile shot = null;
                if (projectile != null)
                {
                    shot = Instantiate(projectile, muzzle.position, transform.rotation);
                    shot.Launch(muzzle.position, _target, arcHeight, flightTime);
                }

                if (Impact != null) Impact(this, shot);
            }

            if (_time >= attackLength && _state == Attacking) _state = Free;
        }

        private void UpdateLeap()
        {
            float k = Mathf.Clamp01((_time - leapStart) / Mathf.Max(0.01f, leapEnd - leapStart));
            transform.position = Vector3.Lerp(_start, _target, k);
            if (_time >= leapLength) _state = Free;
        }
    }
}
