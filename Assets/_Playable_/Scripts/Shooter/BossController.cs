using System;
using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// Boss Verity: đứng xa lúc countdown, sau đó lao về phía player, dừng cách player 1 khoảng
    /// (không áp sát quá), rồi đánh. Máu không bao giờ tụt xuống dưới Min Health Ratio
    /// => player không thể giết boss kịp, kết thúc bằng fail.
    /// </summary>
    public class BossController : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private string _isRunParam = "IsRun";
        [SerializeField] private string _attackParam = "Attack";

        [Tooltip("Điểm camera ngắm vào (ngực/đầu boss)")] [SerializeField]
        private Transform _aimPoint;

        [Tooltip("Vùng random vị trí trúng đạn quanh Aim Point (local, m)")] [SerializeField]
        private Vector3 _hitSpread = new Vector3(0.6f, 0.9f, 0.2f);

        [SerializeField] private float _maxHealth = 1500f;

        [Tooltip("Máu không xuống dưới tỉ lệ này - boss luôn kịp giết player trước")] [SerializeField] [Range(0f, 1f)]
        private float _minHealthRatio = 0.2f;

        [Tooltip("Sàn máu lúc boss bắt đầu lao tới. Sàn giảm dần theo quãng đường về Min Health Ratio " +
                 "đúng lúc boss tới nơi, nên thanh máu tụt đều chứ không chạm đáy sớm rồi đứng yên")]
        [SerializeField] [Range(0f, 1f)]
        private float _startFloorRatio = 0.8f;

        [SerializeField] private float _rotationSmooth = 8f;

        [Tooltip("Tốc độ chạy của anim walk khi lao tới")] [SerializeField]
        private float _runAnimSpeed = 0.8f;

        private Transform _target;
        private float _stopDistance;
        private float _moveSpeed;
        private float _totalTravel;
        private bool _isApproaching;
        private bool _isPaused;
        private bool _arrived;
        private float _health;
        private int _isRunHash;
        private int _attackHash;

        public float MaxHealth => _maxHealth;
        public float Health => _health;
        public bool Arrived => _arrived;
        public Vector3 AimPosition => _aimPoint != null ? _aimPoint.position : transform.position + Vector3.up * 3f;

        public event Action OnArrived;
        public event Action<float, float> OnHealthChanged;

        private void Awake()
        {
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>();
            }

            _isRunHash = Animator.StringToHash(_isRunParam);
            _attackHash = Animator.StringToHash(_attackParam);
            _health = _maxHealth;
        }

        public void SetMaxHealth(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            _health = _maxHealth;
            OnHealthChanged?.Invoke(_health, _maxHealth);
        }

        public void SetMinHealthRatio(float ratio)
        {
            _minHealthRatio = Mathf.Clamp01(ratio);
        }

        /// <summary>Lao về phía target trong khoảng duration giây, dừng lại cách target stopDistance.</summary>
        public void BeginApproach(Transform target, float stopDistance, float duration)
        {
            _target = target;
            _stopDistance = stopDistance;
            float distance = FlatDistanceToTarget() - stopDistance;
            _totalTravel = Mathf.Max(0f, distance);
            _moveSpeed = distance > 0f ? distance / Mathf.Max(0.1f, duration) : 0f;
            _isApproaching = distance > 0f;
            _arrived = false;

            SetRun(_isApproaching);

            if (!_isApproaching)
            {
                Arrive();
            }
        }

        public void SetPaused(bool paused)
        {
            _isPaused = paused;

            if (_animator != null)
            {
                _animator.speed = paused ? 0f : (_isApproaching ? _runAnimSpeed : 1f);
            }
        }

        public void Attack()
        {
            if (_animator != null)
            {
                _animator.speed = 1f;
                _animator.SetTrigger(_attackHash);
            }
        }

        public Vector3 GetRandomHitPoint()
        {
            Vector3 offset = new Vector3(
                UnityEngine.Random.Range(-_hitSpread.x, _hitSpread.x),
                UnityEngine.Random.Range(-_hitSpread.y, _hitSpread.y),
                UnityEngine.Random.Range(-_hitSpread.z, _hitSpread.z));

            Transform basis = _aimPoint != null ? _aimPoint : transform;
            return basis.TransformPoint(offset);
        }

        public void TakeDamage(float damage)
        {
            float progress = _arrived ? 1f : (_totalTravel > 0f && _target != null
                ? Mathf.Clamp01(1f - (FlatDistanceToTarget() - _stopDistance) / _totalTravel)
                : 0f);
            float floorRatio = Mathf.Lerp(Mathf.Max(_startFloorRatio, _minHealthRatio), _minHealthRatio, progress);
            float minHealth = _maxHealth * floorRatio;

            if (_health <= minHealth)
            {
                return;
            }

            _health = Mathf.Max(minHealth, _health - damage);
            OnHealthChanged?.Invoke(_health, _maxHealth);
        }

        private void Update()
        {
            if (_target == null || _isPaused)
            {
                return;
            }

            FaceTarget();

            if (!_isApproaching)
            {
                return;
            }

            float remaining = FlatDistanceToTarget() - _stopDistance;

            if (remaining <= 0f)
            {
                Arrive();
                return;
            }

            Vector3 direction = _target.position - transform.position;
            direction.y = 0f;
            float step = Mathf.Min(_moveSpeed * Time.deltaTime, remaining);
            transform.position += direction.normalized * step;
        }

        private void Arrive()
        {
            _isApproaching = false;
            _arrived = true;
            SetRun(false);
            OnArrived?.Invoke();
        }

        private void SetRun(bool run)
        {
            if (_animator == null)
            {
                return;
            }

            _animator.SetBool(_isRunHash, run);
            _animator.speed = run ? _runAnimSpeed : 1f;
        }

        private void FaceTarget()
        {
            Vector3 direction = _target.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * _rotationSmooth);
        }

        private float FlatDistanceToTarget()
        {
            Vector3 delta = _target.position - transform.position;
            delta.y = 0f;
            return delta.magnitude;
        }
    }
}
