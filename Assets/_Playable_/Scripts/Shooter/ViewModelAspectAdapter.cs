using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// Camera giữ FOV dọc cố định, nên màn hẹp (dọc 9:16) nhìn thấy bề ngang ít hơn nhiều so với 16:9
    /// và súng đặt lệch phải bị đẩy ra ngoài mép. Dời cả Gun Holder sang trái theo tỉ lệ màn hình để súng
    /// giữ cùng vị trí tương đối trên màn hình như lúc chỉnh ở Reference Aspect.
    /// Chỉ dời Gun Holder, không đụng vị trí từng khẩu (recoil dùng vị trí đó làm gốc).
    /// </summary>
    public class ViewModelAspectAdapter : MonoBehaviour
    {
        [Tooltip("Tỉ lệ màn hình (rộng/cao) lúc chỉnh tư thế súng")] [SerializeField]
        private float _referenceAspect = 16f / 9f;

        [Tooltip("Độ lệch phải (local X) điển hình của các khẩu súng lúc chỉnh")] [SerializeField]
        private float _referenceOffsetX = 0.13f;

        private Vector3 _basePosition;
        private int _lastWidth = -1;
        private int _lastHeight = -1;

        private void Awake()
        {
            _basePosition = transform.localPosition;
            Apply();
        }

        private void LateUpdate()
        {
            if (Screen.width != _lastWidth || Screen.height != _lastHeight)
            {
                Apply();
            }
        }

        private void Apply()
        {
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;

            if (_lastWidth <= 0 || _lastHeight <= 0 || _referenceAspect <= 0f)
            {
                return;
            }

            float aspect = _lastWidth / (float)_lastHeight;
            // Màn rộng hơn reference thì giữ nguyên, chỉ kéo vào khi màn hẹp hơn.
            float ratio = Mathf.Min(1f, aspect / _referenceAspect);
            transform.localPosition = _basePosition + new Vector3(-_referenceOffsetX * (1f - ratio), 0f, 0f);
        }
    }
}
