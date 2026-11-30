using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Playable.TowerShoot
{
    /// <summary>
    /// Tháp Jenga cầu vồng.
    ///  - Hit(): khối gần điểm nổ bị đẩy lùi ra sau, mảnh vụn văng ra, tháp rung + nghiêng dần theo tiến độ.
    ///  - Collapse(): toàn bộ khối đổ nhào về phía sau rồi rơi, nảy, nằm yên trên đất.
    /// Tự mô phỏng (không dùng Rigidbody) để chạy giống hệt nhau trong Editor và trên Luna.
    /// </summary>
    public sealed class JengaTower : MonoBehaviour
    {
        private sealed class Body
        {
            public Transform T;
            public Vector3 Velocity;
            public Vector3 Spin;
            public bool Resting;
        }

        [Tooltip("Gốc xoay nghiêng của tháp (đặt ở chân tháp). Các khối là con của pivot này.")]
        [SerializeField] private Transform _pivot;
        [SerializeField] private Transform[] _blocks;
        [Tooltip("Tắt khi tháp đổ (tâm ngắm, bóng dưới chân tháp...).")]
        [SerializeField] private GameObject[] _hideOnCollapse;
        [Tooltip("Mảnh vụn mẫu (inactive) — nhân bản khi trúng đạn.")]
        [SerializeField] private Transform _debrisTemplate;

        [Header("Hit")]
        [SerializeField] private float _hitRadius = 0.95f;
        [SerializeField] private float _pushPerHit = 0.22f;
        [SerializeField] private float _maxPush = 0.75f;
        [SerializeField] private int _debrisPerHit = 5;
        [Tooltip("Góc nghiêng (độ) khi đạt tiến độ 100% mà chưa đổ.")]
        [SerializeField] private float _maxLean = 7f;
        [SerializeField] private float _wobbleKick = 55f;

        [Header("Target area (local của pivot)")]
        [SerializeField] private Vector2 _targetX = new Vector2(-0.55f, 0.55f);
        [SerializeField] private Vector2 _targetY = new Vector2(1.1f, 5.4f);
        [SerializeField] private float _finalTargetY = 1.8f;

        [Header("Simulation")]
        [Tooltip("Tốc độ đổ nhào về phía sau (m/s trên mỗi mét chiều cao).")]
        [SerializeField] private float _toppleSpeed = 2.8f;
        [SerializeField] private float _gravity = 20f;
        [SerializeField] private float _groundY;

        private readonly List<Body> _bodies = new List<Body>();
        private Vector3[] _rest;
        private float _push;
        private float _lean;
        private float _leanVelocity;
        private float _leanTarget;
        private float _roll;
        private float _rollVelocity;
        private bool _collapsed;
        private float _frontZ;

        public bool Collapsed => _collapsed;

        private void Awake()
        {
            _rest = new Vector3[_blocks.Length];
            float minZ = float.MaxValue;
            for (int i = 0; i < _blocks.Length; i++)
            {
                _rest[i] = _blocks[i].localPosition;
                Quaternion r = _blocks[i].localRotation;
                Vector3 s = _blocks[i].localScale;
                float halfZ = 0.5f * (Mathf.Abs((r * Vector3.right).z) * s.x + Mathf.Abs((r * Vector3.up).z) * s.y +
                                      Mathf.Abs((r * Vector3.forward).z) * s.z);
                float z = _blocks[i].localPosition.z - halfZ;
                if (z < minZ) minZ = z;
            }
            _frontZ = minZ;
            if (_debrisTemplate != null) _debrisTemplate.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_blocks == null) return;
            for (int i = 0; i < _blocks.Length; i++)
                if (_blocks[i] != null) _blocks[i].DOKill();
        }

        /// <summary>Điểm ngắm ngẫu nhiên trên mặt trước tháp (toạ độ thế giới).</summary>
        public Vector3 RandomTarget(bool final)
        {
            float x = final ? 0f : Random.Range(_targetX.x, _targetX.y);
            float y = final ? _finalTargetY : Random.Range(_targetY.x, _targetY.y);
            return _pivot.TransformPoint(new Vector3(x, y, _frontZ));
        }

        /// <summary>Trúng đạn thường. progress = tỉ lệ số phát đã trúng (0..1).</summary>
        public void Hit(Vector3 impact, float progress)
        {
            if (_collapsed) return;
            Vector3 local = _pivot.InverseTransformPoint(impact);
            _push = Mathf.Min(_push + _pushPerHit, _maxPush);
            int pushed = 0;
            for (int i = 0; i < _blocks.Length; i++)
            {
                Vector3 p = _rest[i];
                float dx = p.x - local.x, dy = (p.y - local.y) * 1.6f;
                if (dx * dx + dy * dy > _hitRadius * _hitRadius) continue;
                // Khối ở tâm vụ nổ lùi nhiều nhất, khối rìa lùi ít.
                float k = 1f - Mathf.Sqrt(dx * dx + dy * dy) / _hitRadius;
                Vector3 target = _rest[i] + new Vector3(0f, 0f, Mathf.Min(_maxPush, _push * (0.5f + k)) * Random.Range(0.8f, 1.2f));
                _rest[i] = new Vector3(_rest[i].x, _rest[i].y, Mathf.Max(_rest[i].z, target.z));
                Transform b = _blocks[i];
                b.DOKill(true);
                b.DOLocalMove(_rest[i], 0.18f).SetEase(Ease.OutBack);
                pushed++;
            }
            if (pushed == 0)
            {
                // Không có khối nào trong bán kính (hiếm) → vẫn rung nhẹ khối gần nhất.
                int nearest = Nearest(local);
                if (nearest >= 0) _blocks[nearest].DOPunchPosition(new Vector3(0f, 0f, 0.15f), 0.25f, 6, 0.5f);
            }

            _leanTarget = Mathf.Clamp01(progress) * _maxLean;
            _leanVelocity += _wobbleKick * (0.6f + progress);
            _rollVelocity += (local.x >= 0f ? -1f : 1f) * _wobbleKick * 0.5f;
            SpawnDebris(impact, _debrisPerHit, 6f);
        }

        /// <summary>Phát cuối: tháp đổ nhào về phía sau, khối gần vụ nổ văng mạnh.</summary>
        public void Collapse(Vector3 impact, float force)
        {
            if (_collapsed) return;
            _collapsed = true;
            if (_hideOnCollapse != null)
                for (int i = 0; i < _hideOnCollapse.Length; i++)
                    if (_hideOnCollapse[i] != null) _hideOnCollapse[i].SetActive(false);
            Vector3 up = _pivot.up;
            Vector3 back = _pivot.forward;
            Vector3 basePoint = _pivot.position;
            for (int i = 0; i < _blocks.Length; i++)
            {
                Transform t = _blocks[i];
                t.DOKill();
                t.SetParent(transform, true);
                Vector3 p = t.position;
                float h = Vector3.Dot(p - basePoint, up);
                // Đổ như một thân cứng xoay quanh chân tháp, cộng lực nổ cho khối gần điểm trúng.
                Vector3 v = back * (h * _toppleSpeed) + up * Random.Range(0.5f, 2f);
                Vector3 away = p - impact;
                float d = away.magnitude;
                float k = Mathf.Clamp01(1.6f - d / 2.2f);
                if (d > 0.001f) v += (away / d + back * 0.6f + up * 0.4f).normalized * force * k;
                v += new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-0.5f, 1f));
                var body = new Body
                {
                    T = t,
                    Velocity = v,
                    Spin = new Vector3(Random.Range(90f, 360f), Random.Range(-160f, 160f), Random.Range(-220f, 220f)) * (0.5f + k)
                };
                _bodies.Add(body);
            }
            SpawnDebris(impact, _debrisPerHit * 3, 10f);
        }

        private int Nearest(Vector3 local)
        {
            int best = -1;
            float bestD = float.MaxValue;
            for (int i = 0; i < _rest.Length; i++)
            {
                float d = (_rest[i] - local).sqrMagnitude;
                if (d < bestD) { bestD = d; best = i; }
            }
            return best;
        }

        private void SpawnDebris(Vector3 at, int count, float speed)
        {
            if (_debrisTemplate == null) return;
            for (int i = 0; i < count; i++)
            {
                GameObject go = Object.Instantiate(_debrisTemplate.gameObject, at, Random.rotation, transform);
                go.SetActive(true);
                Renderer r = go.GetComponent<Renderer>();
                if (r != null && _blocks.Length > 0)
                {
                    Renderer src = _blocks[Random.Range(0, _blocks.Length)].GetComponent<Renderer>();
                    if (src != null) r.sharedMaterial = src.sharedMaterial;
                }
                float s = Random.Range(0.12f, 0.24f);
                go.transform.localScale = new Vector3(s * Random.Range(1f, 2.2f), s, s);
                // Văng ra phía trước (về phía người chơi), lên trên và sang hai bên.
                Vector3 dir = new Vector3(Random.Range(-1f, 1f), Random.Range(0.3f, 1.2f), Random.Range(-1.4f, -0.3f)).normalized;
                _bodies.Add(new Body
                {
                    T = go.transform,
                    Velocity = dir * speed * Random.Range(0.6f, 1.1f),
                    Spin = new Vector3(Random.Range(-720f, 720f), Random.Range(-720f, 720f), Random.Range(-720f, 720f))
                });
            }
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
            if (!_collapsed) Wobble(dt);
            Simulate(dt);
        }

        private void Wobble(float dt)
        {
            // Lò xo tắt dần: nghiêng ra sau (trục X) + lắc ngang (trục Z).
            _leanVelocity += ((_leanTarget - _lean) * 120f - _leanVelocity * 9f) * dt;
            _lean += _leanVelocity * dt;
            _rollVelocity += (-_roll * 140f - _rollVelocity * 8f) * dt;
            _roll += _rollVelocity * dt;
            _pivot.localRotation = Quaternion.Euler(_lean, 0f, _roll);
        }

        private void Simulate(float dt)
        {
            for (int i = 0; i < _bodies.Count; i++)
            {
                Body b = _bodies[i];
                if (b.Resting) continue;
                Transform t = b.T;
                Vector3 v = b.Velocity;
                v.y -= _gravity * dt;
                Vector3 p = t.position + v * dt;
                t.Rotate(b.Spin * dt, Space.World);
                float floor = _groundY + HalfHeight(t);
                if (p.y < floor)
                {
                    p.y = floor;
                    if (v.y < -2.5f)
                    {
                        v.y = -v.y * 0.28f;
                        v.x *= 0.55f;
                        v.z *= 0.55f;
                        b.Spin *= 0.45f;
                    }
                    else
                    {
                        v = Vector3.zero;
                        b.Resting = true;
                        // Nằm phẳng theo trục gần nhất, giữ hướng xoay ngang.
                        Vector3 e = t.eulerAngles;
                        t.rotation = Quaternion.Euler(Mathf.Round(e.x / 90f) * 90f, e.y, Mathf.Round(e.z / 90f) * 90f);
                        p.y = _groundY + HalfHeight(t);
                    }
                }
                b.Velocity = v;
                t.position = p;
            }
        }

        /// <summary>Nửa chiều cao (theo trục Y thế giới) của khối hộp với hướng xoay hiện tại.</summary>
        private static float HalfHeight(Transform t)
        {
            Vector3 s = t.lossyScale;
            return 0.5f * (Mathf.Abs(t.right.y) * s.x + Mathf.Abs(t.up.y) * s.y + Mathf.Abs(t.forward.y) * s.z);
        }
    }
}
