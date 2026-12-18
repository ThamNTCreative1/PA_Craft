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
            HideOtherUI();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            PlayButtonPulse();
        }

        // Endcard must be the only UI on screen: hide sibling UI in this canvas
        // and turn off every other root canvas (screen-space and world-space).
        private void HideOtherUI()
        {
            var parent = transform.parent;
            if (parent != null)
            {
                for (int i = 0; i < parent.childCount; i++)
                {
                    var child = parent.GetChild(i);
                    if (child != transform) child.gameObject.SetActive(false);
                }
            }

#pragma warning disable 618
            var canvases = FindObjectsOfType<Canvas>();
#pragma warning restore 618
            for (int i = 0; i < canvases.Length; i++)
            {
                var c = canvases[i];
                if (!c.isRootCanvas) continue;
                if (transform.IsChildOf(c.transform)) continue;
                c.enabled = false;
            }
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
