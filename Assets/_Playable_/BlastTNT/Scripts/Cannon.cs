using UnityEngine;

namespace BlastTNT
{
    /// <summary>Cannon at the bottom of the screen: turns towards the tap target, recoils on fire.
    /// The barrel model points along the local +Z axis of <see cref="_pitch"/>.</summary>
    public class Cannon : MonoBehaviour
    {
        [SerializeField] private Transform _yaw;
        [SerializeField] private Transform _pitch;
        [SerializeField] private Transform _recoil;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _aimSharpness = 18f;
        [SerializeField] private float _recoilDistance = 0.35f;
        [SerializeField] private float _recoilReturn = 7f;
        [SerializeField] private float _minPitch = -10f;
        [SerializeField] private float _maxPitch = 45f;
        [SerializeField] private float _maxYaw = 50f;

        private float _yawAngle;
        private float _pitchAngle;
        private float _targetYaw;
        private float _targetPitch;
        private float _kick;
        private Vector3 _recoilBase;
        private Vector3 _yawBase;
        private Vector3 _pitchBase;
        private bool _paused;

        public Vector3 MuzzlePosition { get { return _muzzle != null ? _muzzle.position : transform.position; } }
        public Vector3 MuzzleForward { get { return _muzzle != null ? _muzzle.forward : transform.forward; } }

        private void Awake()
        {
            if (_recoil != null) _recoilBase = _recoil.localPosition;
            if (_yaw != null) _yawBase = _yaw.localEulerAngles;
            if (_pitch != null) _pitchBase = _pitch.localEulerAngles;
        }

        public void SetPaused(bool paused)
        {
            _paused = paused;
        }

        public void AimAt(Vector3 world, bool instant)
        {
            Transform pivot = _pitch != null ? _pitch : transform;
            Vector3 d = world - pivot.position;
            Vector3 local = transform.InverseTransformDirection(d);
            float flat = Mathf.Sqrt(local.x * local.x + local.z * local.z);
            _targetYaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -_maxYaw, _maxYaw);
            _targetPitch = Mathf.Clamp(Mathf.Atan2(local.y, flat) * Mathf.Rad2Deg, _minPitch, _maxPitch);
            if (instant)
            {
                _yawAngle = _targetYaw;
                _pitchAngle = _targetPitch;
                Apply();
            }
        }

        public void Fire()
        {
            _kick = 1f;
            // snap to the target so the ball leaves along the barrel
            _yawAngle = _targetYaw;
            _pitchAngle = _targetPitch;
            Apply();
        }

        private void Update()
        {
            if (_paused) return;
            float k = 1f - Mathf.Exp(-_aimSharpness * Time.deltaTime);
            _yawAngle = Mathf.Lerp(_yawAngle, _targetYaw, k);
            _pitchAngle = Mathf.Lerp(_pitchAngle, _targetPitch, k);
            _kick = Mathf.MoveTowards(_kick, 0f, Time.deltaTime * _recoilReturn);
            Apply();
        }

        private void Apply()
        {
            if (_yaw != null) _yaw.localEulerAngles = new Vector3(_yawBase.x, _yawBase.y + _yawAngle, _yawBase.z);
            if (_pitch != null) _pitch.localEulerAngles = new Vector3(_pitchBase.x - _pitchAngle, _pitchBase.y, _pitchBase.z);
            if (_recoil != null)
            {
                // ease-out kick back along the barrel
                float e = _kick * _kick;
                _recoil.localPosition = _recoilBase - Vector3.forward * (_recoilDistance * e);
            }
        }
    }
}
