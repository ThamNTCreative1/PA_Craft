using System;
using DG.Tweening;
using UnityEngine;

namespace Playable
{
    public class DoneBanner : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private float _popDuration = 0.35f;
        [SerializeField] private float _holdDuration = 1.2f;
        [SerializeField] private float _hideDuration = 0.25f;

        private Vector3 _contentStartScale = Vector3.one;
        private Sequence _sequence;

        private void Awake()
        {
            if (_content != null)
            {
                _contentStartScale = _content.localScale;
            }
        }

        public void Show(Action onComplete)
        {
            gameObject.SetActive(true);
            _sequence?.Kill();

            if (_content == null)
            {
                _sequence = DOTween.Sequence()
                    .AppendInterval(_holdDuration)
                    .OnComplete(() => Finish(onComplete));
                return;
            }

            _content.localScale = Vector3.zero;
            _sequence = DOTween.Sequence()
                .Append(_content.DOScale(_contentStartScale, _popDuration).SetEase(Ease.OutBack))
                .AppendInterval(_holdDuration)
                .Append(_content.DOScale(Vector3.zero, _hideDuration).SetEase(Ease.InBack))
                .OnComplete(() => Finish(onComplete));
        }

        private void Finish(Action onComplete)
        {
            _sequence = null;
            gameObject.SetActive(false);

            if (_content != null)
            {
                _content.localScale = _contentStartScale;
            }

            if (onComplete != null)
            {
                onComplete();
            }
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}
