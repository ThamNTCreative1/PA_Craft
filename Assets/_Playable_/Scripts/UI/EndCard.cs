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

        public void Show()
        {
            HideOtherUI();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            PlayButtonPulse();
        }

        // The transparent store button lives inside this card, above its artwork.
        private void HideOtherUI()
        {
            var parent = transform.parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child != transform) child.gameObject.SetActive(false);
            }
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
