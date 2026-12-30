using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>
    /// Card mở đầu "Let's complete this house!" + nút Ready.
    /// Bấm Ready: card thu nhỏ mượt về góc trên phải thành nút; bấm nút đó để mở lại card.
    /// </summary>
    public class IntroCard : MonoBehaviour
    {
        public string introText = "Let's complete this house!";
        public string readyText = "READY!";
        [Tooltip("Thời gian thu nhỏ / phóng to (giây)")] public float animDuration = 0.55f;


        [Header("References")]
        public RectTransform card;            // ảnh căn nhà (bo góc)
        public RectTransform minimizedSlot;   // vị trí + kích thước khi thu nhỏ (góc trên phải)
        public CanvasGroup content;           // tiêu đề + nút Ready
        public Image dim;                     // nền tối chặn thao tác
        public Button readyButton;
        public Button cardButton;             // bấm vào card khi đã thu nhỏ
        public Text titleLabel;
        public Text readyLabel;
        public LunaController luna;
        public Tutorial tutorial;

        public bool IsOpen { get { return open; } }

        bool open = true;
        bool started;
        bool animating;
        float t;          // 0 = mở, 1 = thu nhỏ
        float from, to;
        Vector3 openPos;
        float openScale = 1f;
        float dimAlpha = 0.6f;
        float idle;

        void Start()
        {
            if (titleLabel != null) titleLabel.text = introText;
            if (readyLabel != null) readyLabel.text = readyText;
            if (readyButton != null) readyButton.onClick.AddListener(OnReady);
            if (cardButton != null) cardButton.onClick.AddListener(OnCardClicked);
            if (card != null) { openPos = card.localPosition; openScale = card.localScale.x; }
            if (dim != null) dimAlpha = dim.color.a;
            t = 0f; Apply(0f);
        }

        void OnReady()
        {
            if (animating || !open) return;
            if (GameAudio.Instance != null) GameAudio.Instance.PlayClick();
            AnimateTo(1f);
            open = false;
            if (!started)
            {
                started = true;
                if (luna != null) luna.StartGameplayTimer();
                if (tutorial != null) tutorial.Begin();
            }
        }

        void OnCardClicked()
        {
            if (animating) return;
            if (!open)
            {
                if (GameAudio.Instance != null) GameAudio.Instance.PlayClick();
                if (tutorial != null) tutorial.SetPaused(true);
                open = true;
                AnimateTo(0f);
            }
        }

        void AnimateTo(float target)
        {
            from = t; to = target; animating = true;
            if (target < 0.5f && content != null) content.gameObject.SetActive(true);
            if (dim != null) dim.raycastTarget = true;
            if (cardButton != null) cardButton.interactable = false;
        }

        void Update()
        {
            if (animating)
            {
                float speed = 1f / Mathf.Max(0.05f, animDuration);
                t = Mathf.MoveTowards(t, to, speed * Time.unscaledDeltaTime);
                Apply(t);
                if (Mathf.Approximately(t, to))
                {
                    animating = false;
                    bool minimized = to > 0.5f;
                    if (dim != null) dim.raycastTarget = !minimized;
                    if (content != null) content.gameObject.SetActive(!minimized);
                    if (cardButton != null) cardButton.interactable = minimized;
                    if (minimized && tutorial != null) tutorial.SetPaused(false);
                }
            }
            else if (!open && card != null)
            {
                // nút thu nhỏ "thở" nhẹ để gợi ý bấm được
                idle += Time.unscaledDeltaTime;
                // bám theo vị trí slot (đổi ngang/dọc thì slot đổi chỗ)
                if (minimizedSlot != null) card.localPosition = minimizedSlot.localPosition;
                float s = TargetScale() * (1f + Mathf.Sin(idle * 3f) * 0.03f);
                card.localScale = new Vector3(s, s, 1f);
            }
        }

        float TargetScale()
        {
            if (card == null || minimizedSlot == null) return 0.3f;
            float w = card.rect.width;
            return w > 0f ? minimizedSlot.rect.width / w : 0.3f;
        }

        void Apply(float k)
        {
            // vị trí: ease in-out; tỉ lệ: ease out có nảy nhẹ khi thu nhỏ xong
            float e = k * k * (3f - 2f * k);
            e = e * e * (3f - 2f * e);
            if (card != null)
            {
                Vector3 target = minimizedSlot != null ? minimizedSlot.localPosition : openPos;
                card.localPosition = Vector3.LerpUnclamped(openPos, target, e);
                float s = Mathf.LerpUnclamped(openScale, TargetScale(), e);
                card.localScale = new Vector3(s, s, 1f);
            }
            if (content != null)
            {
                content.alpha = 1f - Mathf.Clamp01(k * 2.5f);
                float cs = 1f - 0.15f * Mathf.Clamp01(k * 2f);
                content.transform.localScale = new Vector3(cs, cs, 1f);
            }
            if (dim != null)
            {
                Color c = dim.color; c.a = dimAlpha * (1f - e); dim.color = c;
            }
        }
    }
}
