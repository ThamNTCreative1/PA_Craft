using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Playable
{
    public class EndCard : MonoBehaviour
    {
        [SerializeField] private Button _btnPlay;
        [SerializeField] private float _buttonPulseScale = 1.1f;
        [SerializeField] private float _buttonPulseDuration = 0.5f;

        private Tween _buttonTween;

        private void Awake()
        {
            if (_btnPlay) _btnPlay.onClick.AddListener(OnClickPlay);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            PlayButtonPulse();
        }

        private void OnClickPlay()
        {
            Luna.Unity.Playable.InstallFullGame();
        }

        private void PlayButtonPulse()
        {
            if (_btnPlay == null) return;

            _buttonTween?.Kill();
            var t = _btnPlay.transform;
            t.localScale = Vector3.one;
            _buttonTween = t.DOScale(_buttonPulseScale, _buttonPulseDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .OnKill(() => _buttonTween = null);
        }

        private void OnDisable()
        {
            _buttonTween?.Kill();
            _buttonTween = null;
        }
    }
}
