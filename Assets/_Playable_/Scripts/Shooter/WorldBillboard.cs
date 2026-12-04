using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// World-space UI (thanh máu trên đầu boss): luôn quay mặt về camera, và phóng to theo khoảng cách
    /// để kích thước trên màn hình gần như không đổi - boss ở xa vẫn đọc được số máu.
    /// </summary>
    public class WorldBillboard : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        [Tooltip("Giữ kích thước trên màn hình gần như cố định khi boss ở xa/gần")] [SerializeField]
        private bool _keepScreenSize = true;

        [Tooltip("Ở khoảng cách này scale = Base Scale")] [SerializeField]
        private float _referenceDistance = 8f;

        [SerializeField] private float _minScaleMultiplier = 0.6f;
        [SerializeField] private float _maxScaleMultiplier = 2.5f;

        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;

            if (_camera == null)
            {
                _camera = Camera.main;
            }
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                return;
            }

            Transform cam = _camera.transform;
            transform.rotation = cam.rotation;

            if (!_keepScreenSize || _referenceDistance <= 0f)
            {
                return;
            }

            float distance = Vector3.Distance(cam.position, transform.position);
            float multiplier = Mathf.Clamp(distance / _referenceDistance, _minScaleMultiplier, _maxScaleMultiplier);
            transform.localScale = _baseScale * multiplier;
        }
    }
}
