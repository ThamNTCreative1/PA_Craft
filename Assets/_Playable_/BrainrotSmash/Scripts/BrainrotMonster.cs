using DG.Tweening;
using UnityEngine;

namespace Playable.BrainrotSmash
{
    /// <summary>
    /// Quái Brainrot: đi lang thang; người chơi lại gần thì chạy trốn (chậm hơn người chơi, bị dồn vào mép bãi là kẹt).
    /// Mỗi cú đập: choáng ngắn + bật lùi + nháy đỏ + mất 1 máu. Hết máu → ngã lăn ra, máu chảy loang.
    /// Panic (quái còn lại sau khi đồng bọn chết): chạy vòng quanh bãi kể cả khi người chơi ở xa.
    /// </summary>
    public sealed class BrainrotMonster : MonoBehaviour
    {
        private enum State { Wander, Flee, Stunned, Dead }

        [SerializeField] private Transform _model;
        [SerializeField] private Animator _animator;
        [Tooltip("Tên state Animator khi đứng / đi chậm (để trống nếu không có).")]
        [SerializeField] private string _idleState = "idle";
        [SerializeField] private string _moveState = "walk";
        [SerializeField] private int _maxHp = 5;
        [Tooltip("Bán kính thân (m) — dùng cho tầm đập và va chạm.")]
        [SerializeField] private float _radius = 1f;
        [SerializeField] private float _height = 2f;
        [SerializeField] private float _wanderSpeed = 1.4f;
        [SerializeField] private float _fleeSpeed = 3.6f;
        [SerializeField] private float _panicSpeed = 4.1f;
        [SerializeField] private float _alertRadius = 5f;
        [SerializeField] private float _stunTime = 0.55f;
        [SerializeField] private float _turnSpeed = 8f;
        [SerializeField] private float _animSpeedScale = 0.6f;

        [Header("Health bar")]
        [SerializeField] private Transform _healthBar;
        [SerializeField] private Transform _healthFill;
        [SerializeField] private SpriteRenderer _healthFillRenderer;
        [SerializeField] private float _healthBarWidth = 1.4f;
        [SerializeField] private GameObject _shadow;

        private State _state = State.Wander;
        private int _hp;
        private Vector4 _arena;
        private Transform _player;
        private Vector3 _wanderTarget;
        private float _wanderTimer;
        private float _stunTimer;
        private float _speed;
        private bool _panic;
        private float _orbitSign = 1f;
        private Vector3 _modelScale;
        private Renderer[] _renderers;
        private Color[][] _baseColors;
        private float _flash;
        private string _playing;

        public bool IsDead => _state == State.Dead;
        public float Radius => _radius;
        public float Height => _height;
        public int Hp => _hp;

        private void Awake()
        {
            _hp = _maxHp;
            _modelScale = _model != null ? _model.localScale : Vector3.one;
            _renderers = _model != null ? _model.GetComponentsInChildren<Renderer>(true) : new Renderer[0];
            _baseColors = new Color[_renderers.Length][];
            for (int i = 0; i < _renderers.Length; i++)
            {
                // Bản sao material riêng để nháy đỏ không ảnh hưởng asset gốc.
                Material[] mats = _renderers[i].materials;
                _baseColors[i] = new Color[mats.Length];
                for (int j = 0; j < mats.Length; j++)
                    _baseColors[i][j] = mats[j].HasProperty("_Color") ? mats[j].color : Color.white;
            }
            _orbitSign = Random.value < 0.5f ? -1f : 1f;
            UpdateHealthBar();
        }

        public void Init(Transform player, Vector4 arena)
        {
            _player = player;
            _arena = arena;
            PickWanderTarget();
        }

        /// <summary>Đồng bọn đã chết → chạy vòng quanh bãi liên tục.</summary>
        public void Panic()
        {
            if (_state == State.Dead) return;
            _panic = true;
        }

        private void OnDestroy()
        {
            transform.DOKill();
            if (_model != null) _model.DOKill();
        }

        // ------------------------------------------------------------------ update

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_state != State.Dead)
            {
                Think(dt);
                Move(dt);
            }
            Flash(dt);
            Animate();
        }

        private void LateUpdate()
        {
            Billboard();
        }

        private void Think(float dt)
        {
            if (_state == State.Stunned)
            {
                _stunTimer -= dt;
                if (_stunTimer > 0f) return;
                _state = State.Flee;
            }
            float dist = PlayerDistance();
            _state = _panic || dist < _alertRadius ? State.Flee : State.Wander;
            if (_state == State.Wander)
            {
                _wanderTimer -= dt;
                Vector3 to = _wanderTarget - transform.position;
                to.y = 0f;
                if (_wanderTimer <= 0f || to.sqrMagnitude < 0.25f) PickWanderTarget();
            }
        }

        private void Move(float dt)
        {
            if (_state == State.Stunned)
            {
                _speed = 0f;
                return;
            }
            Vector3 pos = transform.position;
            Vector3 dir;
            float speed;
            if (_state == State.Flee)
            {
                dir = FleeDirection(pos);
                speed = _panic ? _panicSpeed : _fleeSpeed;
            }
            else
            {
                dir = _wanderTarget - pos;
                dir.y = 0f;
                speed = _wanderSpeed;
            }
            if (dir.sqrMagnitude < 0.0001f)
            {
                _speed = 0f;
                return;
            }
            dir.Normalize();
            Quaternion want = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, want, Mathf.Clamp01(_turnSpeed * dt));
            // Đi theo hướng đang nhìn để quay đầu mượt (không trượt ngang).
            Vector3 step = transform.forward * (speed * dt);
            Vector3 next = pos + step;
            next.x = Mathf.Clamp(next.x, _arena.x + _radius, _arena.y - _radius);
            next.z = Mathf.Clamp(next.z, _arena.z + _radius, _arena.w - _radius);
            next.y = pos.y;
            transform.position = next;
            _speed = speed;
        }

        /// <summary>
        /// Chạy ra xa người chơi; gần mép bãi thì bẻ hướng dọc theo mép (vẫn bị dồn vào góc được).
        /// Panic: cộng thêm thành phần tiếp tuyến để chạy vòng quanh.
        /// </summary>
        private Vector3 FleeDirection(Vector3 pos)
        {
            Vector3 away = Vector3.zero;
            if (_player != null)
            {
                away = pos - _player.position;
                away.y = 0f;
            }
            float dist = away.magnitude;
            away = dist > 0.001f ? away / dist : transform.forward;

            Vector3 dir = away;
            if (_panic)
            {
                Vector3 tangent = new Vector3(-away.z, 0f, away.x) * _orbitSign;
                float near = Mathf.InverseLerp(_alertRadius * 1.6f, _alertRadius * 0.6f, dist);
                dir = Vector3.Lerp(tangent, (away + tangent * 0.6f).normalized, near);
            }

            // Lực đẩy khỏi mép bãi.
            const float margin = 2.2f;
            Vector3 wall = Vector3.zero;
            wall.x += Mathf.Clamp01((_arena.x + margin - pos.x) / margin);
            wall.x -= Mathf.Clamp01((pos.x - (_arena.y - margin)) / margin);
            wall.z += Mathf.Clamp01((_arena.z + margin - pos.z) / margin);
            wall.z -= Mathf.Clamp01((pos.z - (_arena.w - margin)) / margin);
            if (wall.sqrMagnitude > 0.0001f)
            {
                dir += wall * 1.4f;
                // Kẹt mép: đổi chiều chạy vòng cho đỡ cắm đầu vào tường.
                if (_panic && Vector3.Dot(dir, wall) < -0.2f) _orbitSign = -_orbitSign;
            }
            return dir;
        }

        private void PickWanderTarget()
        {
            _wanderTarget = new Vector3(Random.Range(_arena.x + 2f, _arena.y - 2f), transform.position.y,
                Random.Range(_arena.z + 2f, _arena.w - 2f));
            _wanderTimer = Random.Range(2f, 3.5f);
        }

        private float PlayerDistance()
        {
            if (_player == null) return float.MaxValue;
            Vector3 d = transform.position - _player.position;
            d.y = 0f;
            return d.magnitude;
        }

        // ------------------------------------------------------------------ hit / die

        /// <summary>Trúng 1 cú vợt. Trả về true nếu cú này giết quái.</summary>
        public bool Hit(Vector3 from)
        {
            if (_state == State.Dead) return false;
            _hp = Mathf.Max(0, _hp - 1);
            _flash = 1f;
            UpdateHealthBar();
            Punch();
            if (_hp <= 0)
            {
                Die(from);
                return true;
            }
            _state = State.Stunned;
            _stunTimer = _stunTime;
            Vector3 away = transform.position - from;
            away.y = 0f;
            if (away.sqrMagnitude > 0.0001f)
            {
                Vector3 end = transform.position + away.normalized * 0.35f;
                end.x = Mathf.Clamp(end.x, _arena.x + _radius, _arena.y - _radius);
                end.z = Mathf.Clamp(end.z, _arena.z + _radius, _arena.w - _radius);
                transform.DOKill();
                transform.DOMove(end, 0.18f).SetEase(Ease.OutQuad);
            }
            return false;
        }

        private void Punch()
        {
            if (_model == null) return;
            _model.DOKill();
            _model.localScale = new Vector3(_modelScale.x * 1.25f, _modelScale.y * 0.7f, _modelScale.z * 1.25f);
            _model.DOScale(_modelScale, 0.35f).SetEase(Ease.OutElastic);
        }

        /// <summary>Ngã lăn ra một bên, bẹp xuống. Máu chảy do controller sinh FX.</summary>
        private void Die(Vector3 from)
        {
            _state = State.Dead;
            _speed = 0f;
            if (_healthBar != null) _healthBar.gameObject.SetActive(false);
            if (_animator != null) _animator.speed = 0f;
            Vector3 away = transform.position - from;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f) away = -transform.forward;
            away.Normalize();
            transform.DOKill();
            transform.DOMove(transform.position + away * 0.6f, 0.4f).SetEase(Ease.OutQuad);
            // Lật nghiêng 90° quanh trục thân → nằm ngửa một bên.
            transform.DORotate(new Vector3(0f, transform.eulerAngles.y, 90f), 0.45f).SetEase(Ease.OutBounce);
            if (_model != null)
            {
                _model.DOKill();
                _model.localScale = _modelScale;
                _model.DOScale(new Vector3(_modelScale.x, _modelScale.y * 0.85f, _modelScale.z), 0.4f);
            }
            if (_shadow != null) _shadow.SetActive(false);
        }

        // ------------------------------------------------------------------ visuals

        private void Flash(float dt)
        {
            if (_flash <= 0f) return;
            _flash = Mathf.Max(0f, _flash - dt * 5f);
            Color red = new Color(1f, 0.25f, 0.25f);
            for (int i = 0; i < _renderers.Length; i++)
            {
                Material[] mats = _renderers[i].materials;
                for (int j = 0; j < mats.Length; j++)
                    if (mats[j].HasProperty("_Color")) mats[j].color = Color.Lerp(_baseColors[i][j], red, _flash);
            }
        }

        private void Animate()
        {
            if (_animator == null || _state == State.Dead) return;
            bool moving = _speed > 0.05f;
            string want = moving || string.IsNullOrEmpty(_idleState) ? _moveState : _idleState;
            if (!string.IsNullOrEmpty(want) && want != _playing)
            {
                _playing = want;
                _animator.CrossFade(want, 0.15f);
            }
            _animator.speed = moving ? Mathf.Max(0.6f, _speed * _animSpeedScale) : (string.IsNullOrEmpty(_idleState) ? 0.25f : 1f);
        }

        private void UpdateHealthBar()
        {
            if (_healthFill == null) return;
            float r = _maxHp > 0 ? (float)_hp / _maxHp : 0f;
            float w = _healthBarWidth * r;
            _healthFill.localScale = new Vector3(Mathf.Max(0.0001f, w), _healthFill.localScale.y, 1f);
            _healthFill.localPosition = new Vector3(-_healthBarWidth * 0.5f + w * 0.5f, 0f, -0.01f);
            if (_healthFillRenderer != null)
                _healthFillRenderer.color = Color.Lerp(new Color(1f, 0.2f, 0.15f), new Color(0.35f, 0.95f, 0.3f), r);
            if (_healthBar != null)
            {
                _healthBar.DOKill();
                _healthBar.localScale = Vector3.one * 1.25f;
                _healthBar.DOScale(Vector3.one, 0.2f);
            }
        }

        private void Billboard()
        {
            if (_healthBar == null || !_healthBar.gameObject.activeSelf) return;
            Camera cam = Camera.main;
            if (cam == null) return;
            _healthBar.position = transform.position + Vector3.up * (_height + 0.35f);
            _healthBar.rotation = cam.transform.rotation;
        }
    }
}
