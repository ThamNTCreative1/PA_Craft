using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>
    /// Điều khiển playable cho Luna: thời gian / điều kiện hiện endcard, nút CTA (cài game),
    /// hiệu ứng block bay ra từ CTA, nhạc nền. Các trường [LunaPlaygroundField] chỉnh được trên Luna Playground.
    /// </summary>
    public class LunaController : MonoBehaviour
    {
        // ---------------------------------------------------------------- End card
        [LunaPlaygroundField("Hiện endcard sau (giây, 0 = tắt)")]
        public float endCardTime = 30f;

        [LunaPlaygroundField("Mở CTA (store) ngay khi đặt đủ N block (0 = tắt)")]
        public int endCardAfterBlocks = 3;

        [LunaPlaygroundField("Chỉ đếm giờ sau khi bấm nút Ready ở card mở đầu")]
        public bool startTimerAfterReady = true;

        [LunaPlaygroundField("Tiêu đề endcard")]
        public string titleText = "BUILD YOUR DREAM WORLD!";

        [LunaPlaygroundField("Endcard: chờ bao nhiêu giây mới CTA (trước đó bấm không có tác dụng)")]
        public float endCardAutoCtaDelay = 3f;

        [LunaPlaygroundField("Endcard: hết thời gian chờ thì tự mở store")]
        public bool endCardAutoCta = true;

        [LunaPlaygroundField("Chữ nút CTA")]
        public string ctaText = "PLAY NOW";

        // ---------------------------------------------------------------- In-game CTA
        [LunaPlaygroundField("Hiện nút CTA trong lúc chơi")]
        public bool showInGameCta = true;
        [LunaPlaygroundAsset("Image card")]
        public Texture2D imageCard;

        // ---------------------------------------------------------------- Audio
        [LunaPlaygroundAsset("Nhạc nền (BGM)")]
        public AudioClip bgm;

        [LunaPlaygroundField("Âm lượng BGM")]
        [Range(0f, 1f)]
        public float bgmVolume = 0.6f;

        // ---------------------------------------------------------------- References
        [Header("References")]
        public AudioSource bgmSource;
        public GameObject endCardRoot;
        public CanvasGroup endCardGroup;
        public Text titleLabel;
        public Text ctaLabel;
        public Button ctaButton;
        public Button backgroundButton;
        public Image imageCard1;
        public RectTransform ctaRect;
        public Button inGameCta;
        public Text inGameCtaLabel;
        public BlockPlacer placer;
        [SerializeField] private List<Button> CTA;
        public ThirdPersonController playerController;
        [Tooltip("Ẩn khi hiện endcard (joystick, hotbar, nút đặt, tâm ngắm…)")]
        public GameObject[] hideOnEnd;

        bool ended;
        bool timerStarted;

        /// <summary>Gọi khi người chơi bấm Ready ở card mở đầu.</summary>
        public void StartGameplayTimer() { timerStarted = true; }
        float timer, endTimer;

        void Start()
        {
            if (CTA != null) CTA.ForEach(b => { if (b != null) b.onClick.AddListener(ClickCTA); });
            if (endCardRoot != null) endCardRoot.SetActive(false);
            if (ctaButton != null) ctaButton.onClick.AddListener(Install);
            if (inGameCta != null)
            {
                inGameCta.onClick.AddListener(Install);
                inGameCta.gameObject.SetActive(showInGameCta);
            }
            if (imageCard1 != null)
            {
                // ảnh khác tỉ lệ: không bóp méo, chỉ lấy phần giữa vừa khung card (cắt bằng UV trong shader bo góc)
                Texture2D src = imageCard != null ? imageCard : (imageCard1.sprite != null ? imageCard1.sprite.texture : null);
                if (src != null)
                {
                    imageCard1.sprite = Sprite.Create(src, new Rect(0, 0, src.width, src.height), new Vector2(0.5f, 0.5f));
                    imageCard1.preserveAspect = false;
                    Material m = imageCard1.material;
                    if (m != null && m.HasProperty("_UVRect"))
                    {
                        m = new Material(m);
                        m.SetVector("_UVRect", CropUV(src.width, src.height, imageCard1.rectTransform.rect.size));
                        imageCard1.material = m;
                    }
                }
            }
            if (inGameCtaLabel != null) inGameCtaLabel.text = ctaText;

            if (bgmSource != null)
            {
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
                bgmSource.volume = bgmVolume;
                if (bgm != null) { bgmSource.clip = bgm; bgmSource.Play(); }
            }

            if (placer != null) placer.OnPlaced += OnBlockPlaced;
            Luna.Unity.LifeCycle.OnPause += OnLunaPause;
            Luna.Unity.LifeCycle.OnResume += OnLunaResume;
            Luna.Unity.LifeCycle.OnMute += OnLunaMute;
            Luna.Unity.LifeCycle.OnUnmute += OnLunaUnmute;
        }

        bool blockCtaFired;

        // đặt đủ N block -> gọi CTA (mở store) ngay, không hiện endcard
        void OnBlockPlaced()
        {
            if (blockCtaFired || endCardAfterBlocks <= 0 || placer == null) return;
            if (placer.PlacedCount >= endCardAfterBlocks)
            {
                blockCtaFired = true;
                Install();
            }
        }

        void OnDestroy()
        {
            if (placer != null) placer.OnPlaced -= OnBlockPlaced;
            Luna.Unity.LifeCycle.OnPause -= OnLunaPause;
            Luna.Unity.LifeCycle.OnResume -= OnLunaResume;
            Luna.Unity.LifeCycle.OnMute -= OnLunaMute;
            Luna.Unity.LifeCycle.OnUnmute -= OnLunaUnmute;
        }

        void OnLunaPause() { if (bgmSource != null) bgmSource.Pause(); }
        void OnLunaResume() { if (bgmSource != null && bgmSource.clip != null) bgmSource.UnPause(); }
        void OnLunaMute() { if (bgmSource != null) bgmSource.mute = true; if (GameAudio.Instance != null) GameAudio.Instance.SetMuted(true); }
        void OnLunaUnmute() { if (bgmSource != null) bgmSource.mute = false; if (GameAudio.Instance != null) GameAudio.Instance.SetMuted(false); }

        void Update()
        {
            float dt = Time.deltaTime;
            if (!ended)
            {
                if (timerStarted || !startTimerAfterReady) timer += dt;
                bool byTime = endCardTime > 0f && timer >= endCardTime;
                if (byTime) ShowEndCard();
                return;
            }

            endTimer += dt;
            if (endCardGroup != null) endCardGroup.alpha = Mathf.Clamp01(endTimer / 0.35f);
            if (titleLabel != null)
            {
                float s = endTimer < 0.4f ? Mathf.Lerp(0.3f, 1f, EaseOutBack(endTimer / 0.4f)) : 1f + Mathf.Sin(endTimer * 2.5f) * 0.02f;
                titleLabel.rectTransform.localScale = new Vector3(s, s, 1f);
            }
            if (ctaRect != null)
            {
                float s = 1f + Mathf.Sin(endTimer * 6f) * 0.06f;
                ctaRect.localScale = new Vector3(s, s, 1f);
            }
            if (endCardAutoCta && !autoCtaFired && endTimer >= endCardAutoCtaDelay)
            {
                autoCtaFired = true;
                Install();
            }

        }

        /// <summary>Hiện endcard ngay (có thể gọi từ script khác).</summary>
        public void ShowEndCard()
        {
            if (ended) return;
            ended = true; endTimer = 0f;
            if (playerController != null) playerController.SetInputEnabled(false);
            if (placer != null) placer.enabled = false;
            if (hideOnEnd != null) for (int i = 0; i < hideOnEnd.Length; i++) if (hideOnEnd[i] != null) hideOnEnd[i].SetActive(false);
            if (inGameCta != null) inGameCta.gameObject.SetActive(false);
            if (titleLabel != null) titleLabel.text = titleText;
            if (ctaLabel != null) ctaLabel.text = ctaText;
            if (endCardRoot != null) endCardRoot.SetActive(true);
            if (endCardGroup != null) endCardGroup.alpha = 0f;
            Luna.Unity.LifeCycle.GameEnded();
            autoCtaFired = false; // CTA tự động gọi sau endCardAutoCtaDelay giây (xem Update)
        }

        bool autoCtaFired;

        // trên endcard: chưa đủ thời gian chờ thì bỏ qua lượt bấm
        bool CtaLocked { get { return ended && endTimer < endCardAutoCtaDelay; } }

        public void Install()
        {
            if (CtaLocked) return;
            Luna.Unity.Playable.InstallFullGame();
        }

        // vùng UV (x,y,w,h) lấy phần giữa ảnh có cùng tỉ lệ với khung
        static Vector4 CropUV(float w, float h, Vector2 frame)
        {
            if (w <= 0f || h <= 0f || frame.x <= 0f || frame.y <= 0f) return new Vector4(0f, 0f, 1f, 1f);
            float target = frame.x / frame.y, img = w / h;
            if (img > target) { float k = target / img; return new Vector4((1f - k) * 0.5f, 0f, k, 1f); }
            float k2 = img / target; return new Vector4(0f, (1f - k2) * 0.5f, 1f, k2);
        }

        static float EaseOutBack(float x)
        {
            x = Mathf.Clamp01(x);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        public void ClickCTA()
        {
            if (CtaLocked) return;
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
