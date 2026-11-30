using UnityEngine;

namespace Playable.BladeCut
{
    /// <summary>
    /// Camera sau lưng nhân vật, nhìn về phía trước (+Z). Độ lùi / độ cao / FOV nội suy giữa bộ dọc và bộ ngang
    /// theo tỉ lệ màn hình. Mỗi level có thể đổi bộ khung (Level 3 lùi xa để thấy trọn quái khổng lồ). Có rung.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Framing
        {
            [Tooltip("Vị trí camera so với nhân vật (màn dọc).")]
            public Vector3 PortraitOffset = new Vector3(0f, 4.6f, -6.2f);
            [Tooltip("Vị trí camera so với nhân vật (màn ngang).")]
            public Vector3 LandscapeOffset = new Vector3(0f, 4.2f, -7.2f);
            [Tooltip("Điểm nhìn so với nhân vật.")]
            public Vector3 LookOffset = new Vector3(0f, 1f, 5f);
            public float PortraitFov = 60f;
            public float LandscapeFov = 42f;
        }

        [SerializeField] private Transform _target;
        [SerializeField] private float _follow = 6f;
        [SerializeField] private Vector2 _aspectRange = new Vector2(0.6f, 1.5f);

        private Camera _camera;
        private Framing _framing;
        private Vector3 _focus;
        private float _shakeTime;
        private float _shakeDuration;
        private float _shakeStrength;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        public void SetFraming(Framing framing, bool snap)
        {
            _framing = framing;
            if (snap && _target != null) _focus = _target.position;
            if (snap) LateUpdate();
        }

        public void Shake(float strength, float duration)
        {
            if (strength < _shakeStrength && _shakeTime > 0f) return;
            _shakeStrength = strength;
            _shakeDuration = duration;
            _shakeTime = duration;
        }

        private void LateUpdate()
        {
            if (_target == null || _framing == null || Screen.height <= 0) return;
            float aspect = (float)Screen.width / Screen.height;
            float t = Mathf.InverseLerp(_aspectRange.x, _aspectRange.y, aspect);

            _focus = Vector3.Lerp(_focus, _target.position, 1f - Mathf.Exp(-_follow * Time.deltaTime));
            Vector3 offset = Vector3.Lerp(_framing.PortraitOffset, _framing.LandscapeOffset, t);
            Vector3 position = _focus + offset;
            Vector3 look = _focus + _framing.LookOffset;
            Quaternion rotation = Quaternion.LookRotation(look - position);
            _camera.fieldOfView = Mathf.Lerp(_framing.PortraitFov, _framing.LandscapeFov, t);

            Vector3 shake = Vector3.zero;
            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.deltaTime;
                float s = Mathf.Clamp01(_shakeTime / _shakeDuration) * _shakeStrength;
                shake = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f) * s;
            }
            transform.position = position + rotation * shake;
            transform.rotation = rotation;
        }
    }
}
