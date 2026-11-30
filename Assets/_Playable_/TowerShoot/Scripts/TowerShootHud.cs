using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.TowerShoot
{
    /// <summary>
    /// UI: Download, nút bắn, chữ + bàn tay hướng dẫn, end card.
    /// Vị trí / kích thước mọi phần tử do người dựng đặt trong scene (OrientationLayout cho dọc/ngang) —
    /// script KHÔNG xếp bố cục, chỉ chạy hiệu ứng dựa trên scale đã đặt (lưu lúc Awake).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TowerShootHud : MonoBehaviour
    {
        // Vị trí đầu ngón tay so với tâm target (tỉ lệ bề ngang / chiều cao target).
        private const float HandTipX = 0.12f;
        private const float HandTipY = -0.12f;

        [SerializeField] private RectTransform _downloadButton;
        [SerializeField] private RectTransform _shootButton;
        [SerializeField] private CanvasGroup _shootGroup;
        [SerializeField] private RectTransform _tutorial;
        [SerializeField] private RectTransform _hand;
        [SerializeField] private RectTransform _endCard;
        [SerializeField] private CanvasGroup _endCardGroup;
        [SerializeField] private RectTransform _endCardContent;
        [SerializeField] private RectTransform _endCardButton;
        [SerializeField] private TMP_Text _endTitle;
        [SerializeField] private TMP_Text _endSubtitle;

        [Header("End card text")]
        [SerializeField] private string _winTitle = "TOWER DOWN!";
        [SerializeField] private string _winSubtitle = "CAN YOU KNOCK THEM ALL DOWN?";
        [SerializeField] private string _loseTitle = "TIME'S UP!";
        [SerializeField] private string _loseSubtitle = "PLAY NOW AND KNOCK IT DOWN!";

        private float _handClock;
        private bool _tutorialOn;

        private Vector3 _downloadScale;
        private Vector3 _shootScale;
        private Vector3 _tutorialScale;
        private Vector3 _contentScale;
        private Vector3 _endButtonScale;

        public RectTransform ShootButton => _shootButton;

        private void Awake()
        {
            _downloadScale = _downloadButton.localScale;
            _shootScale = _shootButton.localScale;
            _tutorialScale = _tutorial != null ? _tutorial.localScale : Vector3.one;
            _contentScale = _endCardContent.localScale;
            _endButtonScale = _endCardButton.localScale;
        }

        private void Start()
        {
            _downloadButton.DOScale(_downloadScale * 1.06f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            _endCard.gameObject.SetActive(false);
            ShowTutorial(true);
        }

        private void LateUpdate()
        {
            AnimateHand();
        }

        // ------------------------------------------------------------------ API

        public void ShowTutorial(bool show)
        {
            if (_tutorialOn == show) return;
            _tutorialOn = show;
            _handClock = 0f;
            if (_hand != null) _hand.gameObject.SetActive(show);
            if (_tutorial != null)
            {
                _tutorial.DOKill();
                _tutorial.gameObject.SetActive(show);
                _tutorial.localScale = _tutorialScale;
                if (show)
                    _tutorial.DOScale(_tutorialScale * 1.08f, 0.45f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            }
        }

        /// <summary>Nhấn nút bắn: nảy nút.</summary>
        public void PunchShoot()
        {
            _shootButton.DOKill(true);
            _shootButton.localScale = _shootScale;
            _shootButton.DOPunchScale(_shootScale * -0.12f, 0.2f, 6, 0.5f);
        }

        public void SetShootEnabled(bool enabled)
        {
            if (_shootGroup == null) return;
            _shootGroup.DOKill();
            _shootGroup.interactable = enabled;
            _shootGroup.blocksRaycasts = enabled;
            _shootGroup.DOFade(enabled ? 1f : 0.45f, 0.2f);
        }

        public void ShowEndCard(bool win)
        {
            ShowTutorial(false);
            _shootButton.gameObject.SetActive(false);
            _downloadButton.gameObject.SetActive(false);
            if (_endTitle != null) _endTitle.text = win ? _winTitle : _loseTitle;
            if (_endSubtitle != null) _endSubtitle.text = win ? _winSubtitle : _loseSubtitle;
            _endCard.gameObject.SetActive(true);
            _endCardGroup.alpha = 0f;
            _endCardGroup.DOFade(1f, 0.35f);
            _endCardContent.localScale = _contentScale * 0.6f;
            _endCardContent.DOScale(_contentScale, 0.45f).SetEase(Ease.OutBack);
            _endCardButton.localScale = _endButtonScale;
            _endCardButton.DOScale(_endButtonScale * 1.08f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(0.45f);
        }

        // ------------------------------------------------------------------ hand

        private void AnimateHand()
        {
            if (_hand == null || !_tutorialOn || !_shootButton.gameObject.activeInHierarchy) return;
            // Bàn tay bám theo nút bắn (nút có thể đổi chỗ khi xoay màn) — nhấn lên xuống tại chỗ.
            Vector3 world = _shootButton.TransformPoint(_shootButton.rect.center);
            Vector2 local = ((RectTransform)_hand.parent).InverseTransformPoint(world);
            _handClock += Time.deltaTime;
            float t = Mathf.Repeat(_handClock, 0.8f) / 0.8f;
            float press = Mathf.Sin(t * Mathf.PI * 2f) * 0.5f + 0.5f;
            Rect tr = _shootButton.rect;
            Vector2 tip = new Vector2(tr.width * HandTipX, tr.height * HandTipY);
            _hand.anchoredPosition = local + tip + new Vector2(press * _hand.rect.width * 0.08f, -press * _hand.rect.height * 0.1f);
            _hand.localScale = Vector3.one * Mathf.Lerp(1f, 0.88f, press);
        }

        private void OnDestroy()
        {
            if (_downloadButton != null) _downloadButton.DOKill();
            if (_shootButton != null) _shootButton.DOKill();
            if (_shootGroup != null) _shootGroup.DOKill();
            if (_tutorial != null) _tutorial.DOKill();
            if (_endCardContent != null) _endCardContent.DOKill();
            if (_endCardButton != null) _endCardButton.DOKill();
            if (_endCardGroup != null) _endCardGroup.DOKill();
        }
    }
}
