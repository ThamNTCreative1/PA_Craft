using DG.Tweening;
using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// Viền đỏ cảnh báo quanh màn hình (không phải hiệu ứng máu) - nhấp nháy khi boss tới gần.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DangerFrame : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private float _minAlpha = 0.35f;
        [SerializeField] private float _maxAlpha = 1f;
        [SerializeField] private float _pulseDuration = 0.45f;

        private Tween _tween;
        private bool _isShowing;

        private void Awake()
        {
            if (_group == null)
            {
                _group = GetComponent<CanvasGroup>();
            }

            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
        }

        public void Show()
        {
            if (_isShowing)
            {
                return;
            }

            _isShowing = true;
            gameObject.SetActive(true);
            _tween?.Kill();
            _group.alpha = 0f;

            // Sequence không chứa được tween loop vô hạn -> fade-in xong mới bắt đầu pulse.
            _tween = _group.DOFade(_maxAlpha, _pulseDuration * 0.5f).OnComplete(StartPulse);
        }

        private void StartPulse()
        {
            _tween = DOTween.To(() => _group.alpha, a => _group.alpha = a, _minAlpha, _pulseDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        /// <summary>Chớp mạnh 1 lần (lúc boss đánh trúng).</summary>
        public void Flash()
        {
            Show();
            _tween?.Kill();
            _group.alpha = _maxAlpha;
            StartPulse();
        }

        private void OnDisable()
        {
            _tween?.Kill();
            _isShowing = false;
        }
    }
}
