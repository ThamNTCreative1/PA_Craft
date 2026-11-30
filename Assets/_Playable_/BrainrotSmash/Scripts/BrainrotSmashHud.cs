using DG.Tweening;
using Playable.BladeCut;
using TMPro;
using UnityEngine;

namespace Playable.BrainrotSmash
{
    /// <summary>
    /// UI: tiến độ "0/2", chữ + bàn tay hướng dẫn, joystick nổi, banner "COMPLETE!" + pháo giấy, end card "INSTALL NOW".
    /// Vị trí / kích thước mọi phần tử do người dựng đặt trong scene (OrientationLayout cho dọc/ngang) —
    /// script KHÔNG xếp bố cục; hiệu ứng luôn bắt đầu từ scale đã đặt. Ngoại lệ: joystick nổi dời tới chỗ ngón tay
    /// chạm và bàn tay bám theo núm joystick (thả tay thì joystick về lại chỗ đã đặt).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BrainrotSmashHud : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private RectTransform _progress;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private TMP_Text _tutorialText;
        [SerializeField] private RectTransform _joystick;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private CanvasGroup _joystickGroup;
        [SerializeField] private RectTransform _hand;
        [Tooltip("Tỉ lệ bán kính joystick mà núm được phép đi xa khỏi tâm.")]
        [SerializeField] private float _knobTravel = 0.42f;
        [SerializeField] private RectTransform _complete;
        [SerializeField] private CanvasGroup _completeGroup;
        [SerializeField] private RectTransform _completeText;
        [SerializeField] private UIConfetti _confetti;
        [SerializeField] private RectTransform _endCard;
        [SerializeField] private CanvasGroup _endCardGroup;
        [SerializeField] private RectTransform _endCardContent;
        [SerializeField] private RectTransform _installButton;
        [SerializeField] private TMP_Text _endTitle;

        private Vector3 _progressScale;
        private Vector3 _tutorialScale;
        private Vector3 _completeScale;
        private Vector3 _contentScale;
        private Vector3 _buttonScale;
        private Vector3 _handScale;
        private Vector2 _joystickRest;
        private Vector2 _joystickAnchorMin;
        private Vector2 _joystickAnchorMax;

        private bool _hintOn;
        private bool _dragging;
        private float _handClock;

        private void Awake()
        {
            _progressScale = _progress.localScale;
            _tutorialScale = _tutorialText.rectTransform.localScale;
            _completeScale = _completeText.localScale;
            _contentScale = _endCardContent.localScale;
            _buttonScale = _installButton.localScale;
            _handScale = _hand.localScale;
            // Ẩn ban đầu ở Awake (không phải Start) — controller bật hướng dẫn ngay trong Start của nó.
            _complete.gameObject.SetActive(false);
            _endCard.gameObject.SetActive(false);
            _hand.gameObject.SetActive(false);
            _tutorialText.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            AnimateHint();
        }

        // ------------------------------------------------------------------ progress / hint

        public void SetProgress(int killed, int total, bool punch)
        {
            _progressText.text = killed + "/" + total;
            if (!punch) return;
            _progress.DOKill();
            _progress.localScale = _progressScale * 1.35f;
            _progress.DOScale(_progressScale, 0.45f).SetEase(Ease.OutBack);
        }

        public void ShowHint(bool show)
        {
            if (_hintOn == show) return;
            _hintOn = show;
            _handClock = 0f;
            _hand.gameObject.SetActive(show);
            RectTransform t = _tutorialText.rectTransform;
            t.DOKill();
            _tutorialText.gameObject.SetActive(show);
            t.localScale = _tutorialScale;
            if (show) t.DOScale(_tutorialScale * 1.07f, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            if (!show && !_dragging) _knob.anchoredPosition = Vector2.zero;
        }

        public void SetJoystickVisible(bool visible)
        {
            _joystickGroup.DOKill();
            _joystickGroup.DOFade(visible ? 1f : 0f, 0.2f);
        }

        // ------------------------------------------------------------------ joystick

        /// <summary>Bán kính kéo tối đa tính bằng pixel màn hình.</summary>
        public float DragRadiusPixels
        {
            get { return _joystick.rect.width * _knobTravel * _canvas.scaleFactor; }
        }

        public void JoystickBegin(Vector2 screen)
        {
            if (!_dragging)
            {
                _joystickRest = _joystick.anchoredPosition;
                _joystickAnchorMin = _joystick.anchorMin;
                _joystickAnchorMax = _joystick.anchorMax;
            }
            _dragging = true;
            // Canvas Overlay: toạ độ thế giới của UI trùng pixel màn hình.
            _joystick.position = new Vector3(screen.x, screen.y, 0f);
            _knob.anchoredPosition = Vector2.zero;
        }

        /// <summary>dir: vector đã chuẩn hoá về độ dài tối đa 1.</summary>
        public void JoystickDrag(Vector2 dir)
        {
            _knob.anchoredPosition = dir * (_joystick.rect.width * _knobTravel);
        }

        public void JoystickEnd()
        {
            if (!_dragging) return;
            _dragging = false;
            _joystick.anchorMin = _joystickAnchorMin;
            _joystick.anchorMax = _joystickAnchorMax;
            _joystick.anchoredPosition = _joystickRest;
            _knob.anchoredPosition = Vector2.zero;
        }

        /// <summary>Bàn tay kéo núm joystick vẽ vòng cung qua lại như ngón tay đang lái.</summary>
        private void AnimateHint()
        {
            if (!_hintOn || _dragging) return;
            _handClock += Time.deltaTime;
            float r = _joystick.rect.width * _knobTravel;
            float a = Mathf.Sin(_handClock * 2.4f) * 1.1f;
            _knob.anchoredPosition = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
            Vector3 world = _knob.TransformPoint(_knob.rect.center);
            _hand.position = world;
            _hand.localScale = _handScale;
        }

        // ------------------------------------------------------------------ complete / end card

        public void ShowComplete(bool show)
        {
            _completeText.DOKill();
            _completeGroup.DOKill();
            if (!show)
            {
                if (_confetti != null) _confetti.Stop();
                _completeGroup.DOFade(0f, 0.25f).OnComplete(() => _complete.gameObject.SetActive(false));
                return;
            }
            ShowHint(false);
            SetJoystickVisible(false);
            _complete.gameObject.SetActive(true);
            _completeGroup.alpha = 0f;
            _completeGroup.DOFade(1f, 0.25f);
            if (_confetti != null) _confetti.Play();
            _completeText.localScale = _completeScale * 0.3f;
            _completeText.DOScale(_completeScale, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
                _completeText.DOScale(_completeScale * 1.06f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo));
        }

        public void ShowEndCard(string title)
        {
            ShowHint(false);
            _joystickGroup.alpha = 0f;
            _progress.gameObject.SetActive(false);
            if (title != null) _endTitle.text = title;
            _endCard.gameObject.SetActive(true);
            _endCardGroup.alpha = 0f;
            _endCardGroup.DOFade(1f, 0.35f);
            _endCardContent.localScale = _contentScale * 0.6f;
            _endCardContent.DOScale(_contentScale, 0.45f).SetEase(Ease.OutBack);
            _installButton.localScale = _buttonScale;
            _installButton.DOScale(_buttonScale * 1.08f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(0.45f);
        }

        private void OnDestroy()
        {
            if (_progress != null) _progress.DOKill();
            if (_tutorialText != null) _tutorialText.rectTransform.DOKill();
            if (_joystickGroup != null) _joystickGroup.DOKill();
            if (_completeText != null) _completeText.DOKill();
            if (_completeGroup != null) _completeGroup.DOKill();
            if (_endCardContent != null) _endCardContent.DOKill();
            if (_installButton != null) _installButton.DOKill();
            if (_endCardGroup != null) _endCardGroup.DOKill();
        }
    }
}
