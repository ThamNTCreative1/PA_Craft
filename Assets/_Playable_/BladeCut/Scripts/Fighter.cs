using System;
using DG.Tweening;
using UnityEngine;

namespace Playable.BladeCut
{
    /// <summary>
    /// Animation dựng bằng code cho nhân vật obby (BaconHair không có Animator):
    /// đứng / chạy / thủ thế / chém ngang / ngã chết. Góc xương tính trong không gian gốc nhân vật
    /// (X phải, Y lên, Z trước) rồi quy về khung xương lúc nghỉ (A-pose) — xương con cộng dồn theo xương cha.
    /// Kiếm là con của xương bàn tay phải nên đi theo mọi động tác.
    /// </summary>
    public sealed class Fighter : MonoBehaviour
    {
        private enum Bone { Hips, Spine, Chest, Head, RArm, RFore, RHand, LArm, LFore, RUpLeg, RLeg, LUpLeg, LLeg, Count }

        [SerializeField] private Transform _model;
        [SerializeField] private Transform _hips;
        [SerializeField] private Transform _spine;
        [SerializeField] private Transform _chest;
        [SerializeField] private Transform _head;
        [SerializeField] private Transform _rightArm;
        [SerializeField] private Transform _rightForeArm;
        [SerializeField] private Transform _rightHand;
        [SerializeField] private Transform _leftArm;
        [SerializeField] private Transform _leftForeArm;
        [SerializeField] private Transform _leftHand;
        [SerializeField] private Transform _rightUpLeg;
        [SerializeField] private Transform _rightLeg;
        [SerializeField] private Transform _leftUpLeg;
        [SerializeField] private Transform _leftLeg;
        [SerializeField] private Transform _sword;
        [SerializeField] private GameObject _shadow;
        [Tooltip("Thủ thế (quái): khuỵu gối, 2 tay đưa kiếm ra trước.")]
        [SerializeField] private bool _guard;
        [SerializeField] private float _runCycle = 9f;
        [SerializeField] private float _slashDuration = 0.3f;
        [SerializeField] private float _hitMoment = 0.45f;
        [Tooltip("Thủ thế: điểm 2 tay nắm chuôi kiếm (toạ độ local của nhân vật, trước ngực).")]
        [SerializeField] private Vector3 _gripPoint = new Vector3(0.02f, 0.98f, 0.38f);
        [Tooltip("Thủ thế: góc chĩa kiếm (X âm = hếch mũi lên, Y = nghiêng sang bên).")]
        [SerializeField] private Vector2 _guardSwordAngle = new Vector2(-72f, -28f);

        private Transform[] _bones;
        private Quaternion[] _restLocal;
        private Quaternion[] _restRel;
        private Vector3 _modelRest;
        private Vector3[] _pose;

        private float _speed;
        private float _phase;
        private float _clock;
        private float _slash = -1f;
        private bool _hitSent;
        private Action _onHit;
        private bool _dead;
        private float _deathBlend;

        public bool IsDead => _dead;
        public bool IsSlashing => _slash >= 0f;
        public Transform Sword => _sword;

        private void Awake()
        {
            _bones = new Transform[(int)Bone.Count];
            _bones[(int)Bone.Hips] = _hips;
            _bones[(int)Bone.Spine] = _spine;
            _bones[(int)Bone.Chest] = _chest;
            _bones[(int)Bone.Head] = _head;
            _bones[(int)Bone.RArm] = _rightArm;
            _bones[(int)Bone.RFore] = _rightForeArm;
            _bones[(int)Bone.RHand] = _rightHand;
            _bones[(int)Bone.LArm] = _leftArm;
            _bones[(int)Bone.LFore] = _leftForeArm;
            _bones[(int)Bone.RUpLeg] = _rightUpLeg;
            _bones[(int)Bone.RLeg] = _rightLeg;
            _bones[(int)Bone.LUpLeg] = _leftUpLeg;
            _bones[(int)Bone.LLeg] = _leftLeg;
            _restLocal = new Quaternion[_bones.Length];
            _restRel = new Quaternion[_bones.Length];
            _pose = new Vector3[_bones.Length];
            Quaternion inv = Quaternion.Inverse(transform.rotation);
            for (int i = 0; i < _bones.Length; i++)
            {
                if (_bones[i] == null) continue;
                _restLocal[i] = _bones[i].localRotation;
                _restRel[i] = inv * _bones[i].rotation;
            }
            if (_model != null) _modelRest = _model.localPosition;
            if (_leftHand == null && _leftForeArm != null)
                foreach (Transform c in _leftForeArm)
                    if (c.name.Contains("Hand")) { _leftHand = c; break; }
            _clock = UnityEngine.Random.value * 10f;
        }

        /// <summary>0 = đứng yên, 1 = chạy hết tốc.</summary>
        public void SetSpeed(float speed01)
        {
            _speed = Mathf.Clamp01(speed01);
        }

        /// <summary>Chém ngang. onHit gọi đúng lúc lưỡi kiếm quét qua trước mặt.</summary>
        public bool Slash(Action onHit)
        {
            if (_dead || _slash >= 0f) return false;
            _slash = 0f;
            _hitSent = false;
            _onHit = onHit;
            return true;
        }

        /// <summary>Ngã ngửa ra sau (theo hướng bị chém), tay chân buông thõng.</summary>
        public void Die(Vector3 fromPosition, float fallDuration, float knockback)
        {
            if (_dead) return;
            _dead = true;
            _slash = -1f;
            if (_shadow != null) _shadow.SetActive(false);
            Vector3 away = transform.position - fromPosition;
            away.y = 0f;
            if (away.sqrMagnitude < 0.0001f) away = -transform.forward;
            away.Normalize();
            // Quay lưng về hướng ngã rồi ngả ra sau quanh gót chân.
            transform.rotation = Quaternion.LookRotation(-away);
            Vector3 end = transform.position + away * knockback;
            transform.DOMove(end, fallDuration).SetEase(Ease.OutQuad);
            transform.DORotate(new Vector3(-88f, transform.eulerAngles.y, 0f), fallDuration).SetEase(Ease.OutBounce);
            DOTween.To(() => _deathBlend, v => _deathBlend = v, 1f, fallDuration * 0.6f);
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        private void LateUpdate()
        {
            if (_bones == null) return;
            float dt = Time.deltaTime;
            _clock += dt;
            _phase += dt * _runCycle * _speed;

            for (int i = 0; i < _pose.Length; i++) _pose[i] = Vector3.zero;
            float crouch = BasePose();
            Run(crouch);
            SlashPose(dt);
            DeathPose();

            for (int i = 0; i < _bones.Length; i++)
            {
                Transform b = _bones[i];
                if (b == null) continue;
                Quaternion q = Quaternion.Euler(_pose[i]);
                b.localRotation = _restLocal[i] * (Quaternion.Inverse(_restRel[i]) * q * _restRel[i]);
            }
            if (_guard && !_dead) GuardGrip();
        }

        // ------------------------------------------------------------------ guard idle (2 tay cầm kiếm)

        /// <summary>
        /// Idle thủ thế: 2 tay nắm chuôi trước ngực (IK 2 khớp, khuỷu tay chĩa ra ngoài-xuống),
        /// kiếm chĩa chéo lên phía trước; thở + mũi kiếm lắc nhẹ như đang canh đối thủ.
        /// </summary>
        private void GuardGrip()
        {
            float breathe = Mathf.Sin(_clock * 2.2f);
            float sway = Mathf.Sin(_clock * 1.3f);
            float wobble = Mathf.Sin(_clock * 3.1f + 0.7f);
            Quaternion swordRot = transform.rotation *
                Quaternion.Euler(_guardSwordAngle.x + wobble * 4f + breathe * 2f, _guardSwordAngle.y + sway * 7f, sway * 4f);
            Vector3 swordDir = swordRot * Vector3.forward;
            Vector3 grip = transform.TransformPoint(_gripPoint + new Vector3(sway * 0.03f, breathe * 0.025f, 0f));
            float s = transform.lossyScale.y;

            Vector3 rightPole = transform.TransformPoint(new Vector3(0.9f, 0.55f, -0.1f));
            Vector3 leftPole = transform.TransformPoint(new Vector3(-0.9f, 0.55f, -0.1f));
            TwoBone(_rightArm, _rightForeArm, _rightHand, grip, rightPole);
            // Tay trái nắm dưới tay phải (phía chuôi).
            TwoBone(_leftArm, _leftForeArm, _leftHand, grip - swordDir * (0.13f * s), leftPole);
            if (_sword != null)
            {
                _sword.rotation = swordRot;
                _sword.position = _rightHand.position + swordDir * (0.02f * s);
            }
        }

        /// <summary>IK 2 khớp (định lý cos): gốc a, khớp b, đầu c tới target; khuỷu tay lệch về phía pole.</summary>
        private static void TwoBone(Transform a, Transform b, Transform c, Vector3 target, Vector3 pole)
        {
            if (a == null || b == null || c == null) return;
            float la = Vector3.Distance(a.position, b.position);
            float lb = Vector3.Distance(b.position, c.position);
            Vector3 toTarget = target - a.position;
            float d = Mathf.Clamp(toTarget.magnitude, Mathf.Abs(la - lb) + 0.001f, la + lb - 0.001f);
            Vector3 dir = toTarget.normalized;
            float cosA = Mathf.Clamp((la * la + d * d - lb * lb) / (2f * la * d), -1f, 1f);
            float sinA = Mathf.Sqrt(1f - cosA * cosA);
            Vector3 toPole = pole - a.position;
            Vector3 perp = toPole - dir * Vector3.Dot(toPole, dir);
            if (perp.sqrMagnitude < 0.000001f) perp = Vector3.down;
            perp.Normalize();
            Vector3 elbow = a.position + dir * (cosA * la) + perp * (sinA * la);
            a.rotation = Quaternion.FromToRotation(b.position - a.position, elbow - a.position) * a.rotation;
            b.rotation = Quaternion.FromToRotation(c.position - b.position, target - b.position) * b.rotation;
        }

        // ------------------------------------------------------------------ poses

        /// <summary>Tư thế nền: cầm kiếm (người chơi) hoặc thủ thế khuỵu gối (quái). Trả về độ hạ hông.</summary>
        private float BasePose()
        {
            float breathe = Mathf.Sin(_clock * 2.2f);
            if (_guard)
            {
                // Khuỵu gối, nghiêng người tới, 2 tay ôm kiếm dựng đứng trước ngực. Lắc lư nhẹ cảnh giác.
                float sway = Mathf.Sin(_clock * 1.7f) * 4f;
                Add(Bone.Spine, 14f + breathe * 1.5f, sway, 0f);
                Add(Bone.RUpLeg, -38f, 0f, 6f);
                Add(Bone.LUpLeg, -12f, 0f, -6f);
                Add(Bone.RLeg, 55f, 0f, 0f);
                Add(Bone.LLeg, 30f, 0f, 0f);
                Add(Bone.RArm, -48f, -10f, 28f);
                Add(Bone.RFore, -55f, 0f, 0f);
                Add(Bone.LArm, -52f, 22f, -34f);
                Add(Bone.LFore, -60f, 0f, 0f);
                Add(Bone.Head, -10f, -sway, 0f);
                return 0.09f;
            }
            // Cầm kiếm tay phải, mũi kiếm chĩa lên trước.
            Add(Bone.Spine, 4f + breathe * 1f, 0f, 0f);
            Add(Bone.RArm, -30f, 0f, 14f);
            Add(Bone.RFore, -50f, 0f, 0f);
            Add(Bone.LArm, 0f, 0f, -12f);
            Add(Bone.LFore, -15f, 0f, 0f);
            return 0f;
        }

        private void Run(float crouch)
        {
            float s = _speed;
            float sin = Mathf.Sin(_phase);
            float cos = Mathf.Cos(_phase);
            Add(Bone.RUpLeg, -sin * 42f * s, 0f, 0f);
            Add(Bone.LUpLeg, sin * 42f * s, 0f, 0f);
            Add(Bone.RLeg, Mathf.Max(0f, cos) * 60f * s, 0f, 0f);
            Add(Bone.LLeg, Mathf.Max(0f, -cos) * 60f * s, 0f, 0f);
            Add(Bone.LArm, sin * 40f * s, 0f, 0f);
            Add(Bone.RArm, -sin * 12f * s, 0f, 0f);
            Add(Bone.Spine, 12f * s, sin * 6f * s, 0f);
            if (_model != null)
            {
                float bob = Mathf.Abs(Mathf.Sin(_phase)) * 0.08f * s;
                _model.localPosition = _modelRest + new Vector3(0f, bob - crouch, 0f);
            }
        }

        /// <summary>Giơ tay phải ngang vai, kiếm chĩa trước; xoay vai + thân quét ngang từ phải sang trái.</summary>
        private void SlashPose(float dt)
        {
            if (_slash < 0f) return;
            _slash += dt / Mathf.Max(0.05f, _slashDuration);
            float t = Mathf.Clamp01(_slash);
            // 0 → 0.25: vung kiếm ra sau phải; 0.25 → 0.6: quét mạnh sang trái; 0.6 → 1: thu về.
            float windup = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.25f));
            float sweep = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.25f) / 0.35f));
            float recover = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.6f) / 0.4f));
            float amount = windup * (1f - recover);
            float yaw = Mathf.Lerp(35f, -110f, sweep);

            // Bỏ tư thế cầm kiếm nền để tay duỗi ngang.
            _pose[(int)Bone.RArm] = Vector3.Lerp(_pose[(int)Bone.RArm], new Vector3(0f, yaw, 55f), amount);
            _pose[(int)Bone.RFore] = Vector3.Lerp(_pose[(int)Bone.RFore], Vector3.zero, amount);
            Add(Bone.Spine, 0f, Mathf.Lerp(30f, -35f, sweep) * amount, 0f);
            Add(Bone.Chest, 0f, Mathf.Lerp(10f, -20f, sweep) * amount, 0f);

            if (!_hitSent && t >= _hitMoment)
            {
                _hitSent = true;
                Action cb = _onHit;
                _onHit = null;
                if (cb != null) cb();
            }
            if (_slash >= 1f) _slash = -1f;
        }

        private void DeathPose()
        {
            if (_deathBlend <= 0f) return;
            float d = _deathBlend;
            for (int i = 0; i < _pose.Length; i++) _pose[i] *= 1f - d;
            Add(Bone.RArm, -20f * d, 0f, 60f * d);
            Add(Bone.LArm, -20f * d, 0f, -60f * d);
            Add(Bone.Head, -25f * d, 0f, 0f);
            Add(Bone.RUpLeg, -25f * d, 0f, 10f * d);
            Add(Bone.LUpLeg, -5f * d, 0f, -10f * d);
            if (_model != null) _model.localPosition = Vector3.Lerp(_model.localPosition, _modelRest, d);
        }

        private void Add(Bone bone, float x, float y, float z)
        {
            _pose[(int)bone] += new Vector3(x, y, z);
        }
    }
}
