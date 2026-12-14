using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Playable
{
    public class ChooseBuildingPanel : MonoBehaviour
    {
        [SerializeField] private List<Button> _optionButtons = new List<Button>();
        [SerializeField] private Button _installButton;
        [SerializeField] private List<GameObject> _hideOnShow = new List<GameObject>();
        [SerializeField] private RectTransform _hand;
        [SerializeField] private List<RectTransform> _handTargets = new List<RectTransform>();
        [SerializeField] private Vector2 _handOffset = new Vector2(40f, -60f);
        [SerializeField] private float _handMoveDuration = 0.6f;
        [SerializeField] private float _handPressScale = 0.8f;
        [SerializeField] private float _handPressDuration = 0.18f;
        [SerializeField] private float _handHoldDuration = 0.2f;

        private readonly List<Tween> _tweens = new List<Tween>();
        private Vector3 _handStartScale = Vector3.one;
        private bool _isInitialized;

        private void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;

            if (_hand != null)
            {
                _handStartScale = _hand.localScale;
            }

            if (_installButton != null)
            {
                _installButton.onClick.AddListener(OnCtaClicked);
            }

            for (int i = 0; i < _optionButtons.Count; i++)
            {
                if (_optionButtons[i] != null)
                {
                    _optionButtons[i].onClick.AddListener(OnCtaClicked);
                }
            }
        }

        public void Show()
        {
            Initialize();

            for (int i = 0; i < _hideOnShow.Count; i++)
            {
                if (_hideOnShow[i] != null)
                {
                    _hideOnShow[i].SetActive(false);
                }
            }

            gameObject.SetActive(true);
            PlayAnimations();
        }

        private void PlayAnimations()
        {
            KillTweens();
            PlayHandLoop();
        }

        private void PlayHandLoop()
        {
            if (_hand == null || _handTargets.Count == 0)
            {
                return;
            }

            Canvas.ForceUpdateCanvases();
            _hand.localScale = _handStartScale;
            _hand.localPosition = GetHandPosition(0);

            Sequence sequence = DOTween.Sequence();
            for (int i = 0; i < _handTargets.Count; i++)
            {
                int nextIndex = (i + 1) % _handTargets.Count;
                sequence
                    .Append(_hand.DOScale(_handStartScale * _handPressScale, _handPressDuration).SetEase(Ease.OutSine))
                    .Append(_hand.DOScale(_handStartScale, _handPressDuration).SetEase(Ease.OutSine))
                    .AppendInterval(_handHoldDuration)
                    .Append(_hand.DOLocalMove(GetHandPosition(nextIndex), _handMoveDuration).SetEase(Ease.InOutSine));
            }

            _tweens.Add(sequence.SetLoops(-1, LoopType.Restart));
        }

        private Vector3 GetHandPosition(int targetIndex)
        {
            RectTransform target = _handTargets[targetIndex];
            Vector3 localPosition = _hand.parent.InverseTransformPoint(target.position);
            return localPosition + (Vector3)_handOffset;
        }

        private void OnCtaClicked()
        {
            GameManager.Instance.EndGame();
        }

        private void KillTweens()
        {
            for (int i = 0; i < _tweens.Count; i++)
            {
                _tweens[i]?.Kill();
            }

            _tweens.Clear();
        }

        private void OnDestroy()
        {
            KillTweens();
        }
    }
}
