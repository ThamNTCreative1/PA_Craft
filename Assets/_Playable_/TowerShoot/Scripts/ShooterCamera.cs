using UnityEngine;

namespace Playable.TowerShoot
{
    /// <summary>
    /// Camera sau lưng nhân vật. Vị trí / FOV nội suy giữa 2 điểm đặt sẵn trong scene (dọc / ngang) theo
    /// tỉ lệ màn hình, cộng rung khi bắn / nổ.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class ShooterCamera : MonoBehaviour
    {
        [SerializeField] private Transform _portraitHome;
        [SerializeField] private Transform _landscapeHome;
        [SerializeField] private float _portraitFov = 60f;
        [SerializeField] private float _landscapeFov = 44f;
        [Tooltip("Tỉ lệ rộng/cao coi là dọc hoàn toàn / ngang hoàn toàn; ở giữa thì nội suy.")]
        [SerializeField] private Vector2 _aspectRange = new Vector2(0.6f, 1.5f);

        private Camera _camera;
        private float _shakeTime;
        private float _shakeDuration;
        private float _shakeStrength;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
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
            if (Screen.height <= 0 || _portraitHome == null || _landscapeHome == null) return;
            float aspect = (float)Screen.width / Screen.height;
            float t = Mathf.InverseLerp(_aspectRange.x, _aspectRange.y, aspect);
            Vector3 position = Vector3.Lerp(_portraitHome.position, _landscapeHome.position, t);
            Quaternion rotation = Quaternion.Slerp(_portraitHome.rotation, _landscapeHome.rotation, t);
            _camera.fieldOfView = Mathf.Lerp(_portraitFov, _landscapeFov, t);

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
