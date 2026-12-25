using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Playable
{
    public class WinPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _button;
        [SerializeField] private float _buttonPulseScale = 1.12f;
        [SerializeField] private float _buttonPulseDuration = 0.4f;

        private Tween _titleTween;
        private Tween _buttonTween;

        public void Show()
        {
            gameObject.SetActive(true);
            PlayButtonPulse();
        }

        private void PlayButtonPulse()
        {
            if (_button == null)
            {
                return;
            }

            var label = _button.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                // Playworks 7.2 exposes the legacy TMP wrapping property.
#pragma warning disable CS0618
                label.enableWordWrapping = false;
#pragma warning restore CS0618
            }

            _buttonTween?.Kill();
            _button.transform.localScale = Vector3.one;
            _buttonTween = _button.transform
                .DOScale(_buttonPulseScale, _buttonPulseDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .OnKill(() => _buttonTween = null);
        }

        private void OnDisable()
        {
            _titleTween?.Kill();
            _titleTween = null;
            _buttonTween?.Kill();
            _buttonTween = null;
        }
    }
}