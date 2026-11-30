using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Playable.BladeCut
{
    /// <summary>
    /// UI: chữ Level, chữ + bàn tay hướng dẫn, joystick nổi, banner "LEVEL COMPLETED", màn trắng chuyển cảnh, end card.
    /// Vị trí / kích thước mọi phần tử do người dựng đặt trong scene (OrientationLayout cho dọc/ngang) —
    /// script KHÔNG xếp bố cục. Ngoại lệ: joystick nổi dời tới chỗ ngón tay chạm và bàn tay bám theo núm joystick
    /// (khi thả tay joystick về lại chỗ đã đặt).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BladeCutHud : MonoBehaviour
    {
        public enum Hint { Drag, Tap }

        [SerializeField] private Canvas _canvas;
        [SerializeField] private TMP_Text _levelText;
        [SerializeField] private TMP_Text _tutorialText;
        [SerializeField] private RectTransform _joystick;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private CanvasGroup _joystickGroup;
        [SerializeField] private RectTransform _hand;
        [Tooltip("Tỉ lệ bán kính joystick mà núm được phép đi xa khỏi tâm.")]
        [SerializeField] private float _knobTravel = 0.42f;
        [SerializeField] private RectTransform _levelComplete;
        [SerializeField] private CanvasGroup _levelCompleteGroup;
        [Tooltip("Chữ LEVEL COMPLETED (pop ở giữa); lớp đen phía sau chỉ fade theo CanvasGroup.")]
        [SerializeField] private RectTransform _levelCompleteText;
        [Tooltip("Pháo giấy UI — vẽ đè lên Level Complete.")]
        [SerializeField] private UIConfetti _confetti;
        [SerializeField] private CanvasGroup _fade;
        [SerializeField] private RectTransform _endCard;
        [SerializeField] private CanvasGroup _endCardGroup;
        [SerializeField] private RectTransform _endCardContent;
        [SerializeField] private RectTransform _endCardButton;
        [SerializeField] private TMP_Text _endTitle;
        [SerializeField] private TMP_Text _endSubtitle;

        private Vector3 _tutorialScale;
        private Vector3 _levelScale;
        private Vector3 _completeScale;
        private Vector3 _contentScale;
        private Vector3 _endButtonScale;
        private Vector3 _handScale;
        private Vector2 _joystickRest;
        private Vector2 _joystickAnchorMin;
        private Vector2 _joystickAnchorMax;

        private bool _hintOn;
        private Hint _hint;
        private bool _dragging;
        private float _handClock;

        private void Awake()
        {
            _tutorialScale = _tutorialText.rectTransform.localScale;
            _levelScale = _levelText.rectTransform.localScale;
            if (_levelCompleteText == null) _levelCompleteText = _levelComplete;
            _completeScale = _levelCompleteText.localScale;
            _contentScale = _endCardContent.localScale;
            _endButtonScale = _endCardButton.localScale;
            _handScale = _hand.localScale;
            // Ẩn ban đầu ở Awake (không phải Start) — controller bật hướng dẫn ngay trong Start của nó.
            _levelComplete.gameObject.SetActive(false);
            _endCard.gameObject.SetActive(false);
            _fade.alpha = 0f;
            _fade.blocksRaycasts = false;
            _hand.gameObject.SetActive(false);
            _tutorialText.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            AnimateHint();
        }

        // ------------------------------------------------------------------ level / hint

        public void SetLevel(int level)
        {
            _levelText.text = "LEVEL " + level;
            RectTransform r = _levelText.rectTransform;
            r.DOKill();
            r.localScale = _levelScale * 1.4f;
            r.DOScale(_levelScale, 0.45f).SetEase(Ease.OutBack);
        }

        public void ShowHint(bool show, Hint hint, string text)
        {
            _hint = hint;
            if (show && text != null) _tutorialText.text = text;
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

        private void AnimateHint()
        {
            if (!_hintOn || _dragging) return;
            _handClock += Time.deltaTime;
            float r = _joystick.rect.width * _knobTravel;
            Vector2 knob;
            float press = 0f;
            if (_hint == Hint.Drag)
            {
                // Núm vẽ vòng cung qua lại phía trước như ngón tay đang lái.
                float a = Mathf.Sin(_handClock * 2.4f) * 1.1f;
                knob = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
            }
            else
            {
                float t = Mathf.Repeat(_handClock, 0.8f) / 0.8f;
                press = Mathf.Sin(t * Mathf.PI * 2f) * 0.5f + 0.5f;
                knob = Vector2.zero;
            }
            _knob.anchoredPosition = knob;
            Vector3 world = _knob.TransformPoint(_knob.rect.center);
            _hand.position = world + new Vector3(press * 10f, -press * 14f, 0f) * _canvas.scaleFactor;
            _hand.localScale = _handScale * Mathf.Lerp(1f, 0.86f, press);
        }

        // ------------------------------------------------------------------ level complete / fade

        public void ShowLevelComplete(bool show)
        {
            _levelCompleteText.DOKill();
            _levelCompleteGroup.DOKill();
            if (!show)
            {
                if (_confetti != null) _confetti.Stop();
                _levelCompleteGroup.DOFade(0f, 0.25f).OnComplete(() => _levelComplete.gameObject.SetActive(false));
                return;
            }
            _levelComplete.gameObject.SetActive(true);
            _levelCompleteGroup.alpha = 0f;
            _levelCompleteGroup.DOFade(1f, 0.25f);
            if (_confetti != null) _confetti.Play();
            _levelCompleteText.localScale = _completeScale * 0.3f;
            _levelCompleteText.DOScale(_completeScale, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
                _levelCompleteText.DOScale(_completeScale * 1.06f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo));
        }

        public void Fade(float to, float duration, Action done)
        {
            _fade.DOKill();
            _fade.blocksRaycasts = to > 0.5f;
            Tween tw = _fade.DOFade(to, duration);
            if (done != null) tw.OnComplete(() => done());
        }

        // ------------------------------------------------------------------ end card

        public void ShowEndCard(string title, string subtitle)
        {
            ShowHint(false, _hint, null);
            _joystickGroup.alpha = 0f;
            _levelText.gameObject.SetActive(false);
            if (title != null) _endTitle.text = title;
            if (subtitle != null) _endSubtitle.text = subtitle;
            _endCard.gameObject.SetActive(true);
            _endCardGroup.alpha = 0f;
            _endCardGroup.DOFade(1f, 0.35f);
            _endCardContent.localScale = _contentScale * 0.6f;
            _endCardContent.DOScale(_contentScale, 0.45f).SetEase(Ease.OutBack);
            _endCardButton.localScale = _endButtonScale;
            _endCardButton.DOScale(_endButtonScale * 1.08f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(0.45f);
        }

        private void OnDestroy()
        {
            if (_levelText != null) _levelText.rectTransform.DOKill();
            if (_tutorialText != null) _tutorialText.rectTransform.DOKill();
            if (_joystickGroup != null) _joystickGroup.DOKill();
            if (_levelCompleteText != null) _levelCompleteText.DOKill();
            if (_levelCompleteGroup != null) _levelCompleteGroup.DOKill();
            if (_fade != null) _fade.DOKill();
            if (_endCardContent != null) _endCardContent.DOKill();
            if (_endCardButton != null) _endCardButton.DOKill();
            if (_endCardGroup != null) _endCardGroup.DOKill();
        }
    }
}
