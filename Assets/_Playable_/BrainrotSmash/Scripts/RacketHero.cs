using System;
using UnityEngine;

namespace Playable.BrainrotSmash
{
    /// <summary>
    /// Animation dựng bằng code cho nhân vật BaconHair (không có Animator): đứng / chạy / đập vợt từ trên xuống.
    /// Góc xương tính trong không gian gốc nhân vật (X phải, Y lên, Z trước) rồi quy về khung xương lúc nghỉ.
    /// Vợt là con của xương bàn tay phải nên đi theo mọi động tác.
    /// </summary>
    public sealed class RacketHero : MonoBehaviour
    {
        private enum Bone { Spine, Chest, Head, RArm, RFore, LArm, LFore, RUpLeg, RLeg, LUpLeg, LLeg, Count }

        [SerializeField] private Transform _model;
        [SerializeField] private Transform _spine;
        [SerializeField] private Transform _chest;
        [SerializeField] private Transform _head;
        [SerializeField] private Transform _rightArm;
        [SerializeField] private Transform _rightForeArm;
        [SerializeField] private Transform _leftArm;
        [SerializeField] private Transform _leftForeArm;
        [SerializeField] private Transform _rightUpLeg;
        [SerializeField] private Transform _rightLeg;
        [SerializeField] private Transform _leftUpLeg;
        [SerializeField] private Transform _leftLeg;
        [SerializeField] private float _runCycle = 9f;
        [SerializeField] private float _smashDuration = 0.36f;
        [Tooltip("Thời điểm (0..1) mặt vợt chạm quái.")]
        [SerializeField] private float _hitMoment = 0.5f;
        [Tooltip("Tư thế giơ vợt cao nhất (góc tay phải).")]
        [SerializeField] private Vector3 _raisedArm = new Vector3(-165f, 0f, 20f);
        [Tooltip("Tư thế vợt đập xuống trước mặt (góc tay phải).")]
        [SerializeField] private Vector3 _strikeArm = new Vector3(-25f, 0f, 10f);

        private Transform[] _bones;
        private Quaternion[] _restLocal;
        private Quaternion[] _restRel;
        private Vector3 _modelRest;
        private Vector3[] _pose;

        private float _speed;
        private float _phase;
        private float _clock;
        private float _smash = -1f;
        private bool _hitSent;
        private Action _onHit;
        private float _celebrate;

        public bool IsSmashing => _smash >= 0f;

        private void Awake()
        {
            _bones = new Transform[(int)Bone.Count];
            _bones[(int)Bone.Spine] = _spine;
            _bones[(int)Bone.Chest] = _chest;
            _bones[(int)Bone.Head] = _head;
            _bones[(int)Bone.RArm] = _rightArm;
            _bones[(int)Bone.RFore] = _rightForeArm;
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
        }

        /// <summary>0 = đứng yên, 1 = chạy hết tốc.</summary>
        public void SetSpeed(float speed01)
        {
            _speed = Mathf.Clamp01(speed01);
        }

        /// <summary>Giơ vợt qua đầu rồi đập mạnh xuống. onHit gọi đúng lúc mặt vợt chạm quái.</summary>
        public bool Smash(Action onHit)
        {
            if (_smash >= 0f) return false;
            _smash = 0f;
            _hitSent = false;
            _onHit = onHit;
            return true;
        }

        /// <summary>Ăn mừng: giơ vợt lên trời, nhún nhảy.</summary>
        public void Celebrate()
        {
            _celebrate = 0.0001f;
            _smash = -1f;
        }

        private void LateUpdate()
        {
            if (_bones == null) return;
            float dt = Time.deltaTime;
            _clock += dt;
            _phase += dt * _runCycle * _speed;

            for (int i = 0; i < _pose.Length; i++) _pose[i] = Vector3.zero;
            BasePose();
            Run();
            SmashPose(dt);
            CelebratePose(dt);

            for (int i = 0; i < _bones.Length; i++)
            {
                Transform b = _bones[i];
                if (b == null) continue;
                Quaternion q = Quaternion.Euler(_pose[i]);
                b.localRotation = _restLocal[i] * (Quaternion.Inverse(_restRel[i]) * q * _restRel[i]);
            }
        }

        // ------------------------------------------------------------------ poses

        /// <summary>Cầm vợt tay phải dựng trước vai, mặt vợt hướng lên.</summary>
        private void BasePose()
        {
            float breathe = Mathf.Sin(_clock * 2.2f);
            Add(Bone.Spine, 4f + breathe, 0f, 0f);
            Add(Bone.RArm, -40f, 0f, 14f);
            Add(Bone.RFore, -55f, 0f, 0f);
            Add(Bone.LArm, 0f, 0f, -12f);
            Add(Bone.LFore, -15f, 0f, 0f);
        }

        private void Run()
        {
            float s = _speed;
            float sin = Mathf.Sin(_phase);
            float cos = Mathf.Cos(_phase);
            Add(Bone.RUpLeg, -sin * 42f * s, 0f, 0f);
            Add(Bone.LUpLeg, sin * 42f * s, 0f, 0f);
            Add(Bone.RLeg, Mathf.Max(0f, cos) * 60f * s, 0f, 0f);
            Add(Bone.LLeg, Mathf.Max(0f, -cos) * 60f * s, 0f, 0f);
            Add(Bone.LArm, sin * 40f * s, 0f, 0f);
            Add(Bone.RArm, -sin * 10f * s, 0f, 0f);
            Add(Bone.Spine, 12f * s, sin * 6f * s, 0f);
            if (_model != null)
            {
                float bob = Mathf.Abs(Mathf.Sin(_phase)) * 0.08f * s;
                _model.localPosition = _modelRest + new Vector3(0f, bob, 0f);
            }
        }

        /// <summary>0 → 0.4: giơ vợt qua đầu (ngả người ra sau); 0.4 → 0.55: đập xuống; 0.55 → 1: thu về.</summary>
        private void SmashPose(float dt)
        {
            if (_smash < 0f) return;
            _smash += dt / Mathf.Max(0.05f, _smashDuration);
            float t = Mathf.Clamp01(_smash);
            float raise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.4f));
            float strike = Mathf.Clamp01((t - 0.4f) / 0.15f);
            strike = strike * strike;
            float recover = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.62f) / 0.38f));
            float amount = raise * (1f - recover);

            Vector3 arm = Vector3.Lerp(_raisedArm, _strikeArm, strike);
            _pose[(int)Bone.RArm] = Vector3.Lerp(_pose[(int)Bone.RArm], arm, amount);
            _pose[(int)Bone.RFore] = Vector3.Lerp(_pose[(int)Bone.RFore], new Vector3(Mathf.Lerp(-30f, 0f, strike), 0f, 0f), amount);
            // Ngả người ra sau khi giơ, gập mạnh tới khi đập; tay trái vung ra sau cân bằng.
            Add(Bone.Spine, Mathf.Lerp(-12f, 26f, strike) * amount, 0f, 0f);
            Add(Bone.Chest, Mathf.Lerp(-6f, 12f, strike) * amount, 0f, 0f);
            Add(Bone.LArm, Mathf.Lerp(-30f, 35f, strike) * amount, 0f, -10f * amount);
            Add(Bone.RUpLeg, -18f * amount, 0f, 0f);
            Add(Bone.RLeg, 22f * amount, 0f, 0f);

            if (!_hitSent && t >= _hitMoment)
            {
                _hitSent = true;
                Action cb = _onHit;
                _onHit = null;
                if (cb != null) cb();
            }
            if (_smash >= 1f) _smash = -1f;
        }

        private void CelebratePose(float dt)
        {
            if (_celebrate <= 0f) return;
            _celebrate += dt;
            float a = Mathf.Clamp01(_celebrate / 0.25f);
            float wave = Mathf.Sin(_celebrate * 9f);
            _pose[(int)Bone.RArm] = Vector3.Lerp(_pose[(int)Bone.RArm], new Vector3(-175f, 0f, 10f + wave * 12f), a);
            _pose[(int)Bone.RFore] = Vector3.Lerp(_pose[(int)Bone.RFore], Vector3.zero, a);
            _pose[(int)Bone.LArm] = Vector3.Lerp(_pose[(int)Bone.LArm], new Vector3(-160f, 0f, -20f - wave * 12f), a);
            if (_model != null)
                _model.localPosition = _modelRest + new Vector3(0f, Mathf.Abs(Mathf.Sin(_celebrate * 7f)) * 0.25f * a, 0f);
        }

        private void Add(Bone bone, float x, float y, float z)
        {
            _pose[(int)bone] += new Vector3(x, y, z);
        }
    }
}
