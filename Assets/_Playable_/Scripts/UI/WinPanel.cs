using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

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

            if (_button != null && _button.TryGetComponent(out Button button))
            {
                button.onClick.AddListener(GameManager.Instance.ShowStore);
            }
        }

        private void PlayButtonPulse()
        {
            if (_button == null)
            {
                return;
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