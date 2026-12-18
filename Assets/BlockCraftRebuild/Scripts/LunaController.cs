using UnityEngine;
using UnityEngine.UI;

namespace BlockCraft
{
    // Everything that can be tuned per creative, also from the Luna Playground.
    // The store is only ever opened from a player's tap, never by itself.
    public class LunaController : MonoBehaviour
    {
        public static LunaController Instance;

        [Header("Click to CTA")]
        [LunaPlaygroundField("Clicks to CTA (0 = off)", 0, "CTA")]
        public int clicksToCta = 10;
        [LunaPlaygroundField("Repeat click CTA", 1, "CTA")]
        public bool repeatClickCta = true;

        [Header("Choosing an item opens the store")]
        [LunaPlaygroundField("Box 1 (left) item to CTA", 2, "CTA")]
        public bool box1ItemToCta = true;
        [LunaPlaygroundField("Box 2 (right) item to CTA", 3, "CTA")]
        public bool box2ItemToCta = true;
        [LunaPlaygroundField("Box 3 (axe / sword) item to CTA", 4, "CTA")]
        public bool box3ItemToCta = true;

        [Header("Time end")]
        [LunaPlaygroundField("Time end in seconds (0 = off)", 0, "Time End")]
        public float timeEnd = 30f;

        [Header("BGM")]
        [LunaPlaygroundField("BGM on", 0, "BGM")]
        public bool bgmEnabled = true;
        [LunaPlaygroundField("BGM volume (0 - 1)", 1, "BGM")]
        public float bgmVolume = 1f;
        [LunaPlaygroundAsset("BGM clip", 2, "BGM")]
        public AudioClip bgmClip;

        [Header("References")]
        public AudioSource bgmSource;
        [Tooltip("Full screen invisible button, switched on when the time is up.")]
        public Button endCtaButton;
        [Tooltip("In the Unity Editor only write a log line instead of opening the store.")]
        public bool logOnlyInEditor = true;

        // A drag (joystick, looking around) is not a click.
        private const float MaxTapMove = 0.03f;
        // One tap can trigger two rules at once; open the store a single time.
        private const float StoreCooldown = 0.5f;

        private float timer;
        private int clicks;
        private bool clickCtaDone;
        private bool tapValid;
        private Vector2 tapStart;
        private float lastStoreTime = -10f;

        public bool IsEnded { get; private set; }
        public int StoreOpens { get; private set; }

        private void Awake()
        {
            Instance = this;
            if (endCtaButton != null) endCtaButton.gameObject.SetActive(false);
            SetupBgm();
        }

        private void Start()
        {
            if (endCtaButton != null) endCtaButton.onClick.AddListener(OnEndButton);
        }

        private void Update()
        {
            if (IsEnded) return;
            CountClicks();
            if (timeEnd <= 0f) return;
            timer += Time.deltaTime;
            if (timer >= timeEnd) EndGame();
        }

        private void SetupBgm()
        {
            if (bgmSource == null) return;
            if (bgmClip != null && bgmSource.clip != bgmClip)
            {
                bgmSource.clip = bgmClip;
                if (bgmEnabled && bgmSource.gameObject.activeInHierarchy) bgmSource.Play();
            }
            bgmSource.volume = Mathf.Clamp01(bgmVolume);
            bgmSource.enabled = bgmEnabled;
        }

        private void CountClicks()
        {
            if (clicksToCta <= 0 || clickCtaDone) return;
            if (Input.GetMouseButtonDown(0)) TapDown(Input.mousePosition);
            else if (Input.GetMouseButtonUp(0)) TapUp(Input.mousePosition);
        }

        public void TapDown(Vector2 position)
        {
            tapValid = true;
            tapStart = position;
        }

        public void TapUp(Vector2 position)
        {
            if (!tapValid) return;
            tapValid = false;
            if ((position - tapStart).magnitude > Screen.width * MaxTapMove) return;
            clicks++;
            if (clicks < clicksToCta) return;
            clicks = 0;
            clickCtaDone = !repeatClickCta;
            OpenStore("click " + clicksToCta);
        }

        // Called by the item buttons: 1 = left box, 2 = right box, 3 = axe / sword box.
        public void OnItemChosen(int box)
        {
            bool toCta = box == 1 ? box1ItemToCta : box == 2 ? box2ItemToCta : box3ItemToCta;
            if (toCta) OpenStore("item of box " + box);
        }

        // Time is up: no redirect, the next tap anywhere goes to the store.
        public void EndGame()
        {
            if (IsEnded) return;
            IsEnded = true;
            if (endCtaButton != null) endCtaButton.gameObject.SetActive(true);
            Luna.Unity.LifeCycle.GameEnded();
        }

        private void OnEndButton() { OpenStore("end button"); }

        public void OpenStore(string reason)
        {
            if (Time.unscaledTime - lastStoreTime < StoreCooldown) return;
            lastStoreTime = Time.unscaledTime;
            StoreOpens++;
#if UNITY_EDITOR && !UNITY_LUNA
            Debug.Log("[LunaController] CTA from " + reason);
            if (logOnlyInEditor) return;
#endif
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
