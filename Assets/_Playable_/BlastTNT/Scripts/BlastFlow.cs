using UnityEngine;

namespace BlastTNT
{
    /// <summary>
    /// Team end-of-round / store flow (single instance, stays active for the whole ad).
    /// Win, fail, time-out and the in-game CTA all go through <see cref="EndGame"/>:
    /// GameEnded() is sent once; with AppLovin the store opens on the next fresh tap,
    /// without AppLovin it opens right after GameEnded() in the same call.
    /// </summary>
    public sealed class BlastFlow : MonoBehaviour
    {
        [SerializeField, LunaPlaygroundField("Countdown (seconds)", 1, "01 Gameplay")]
        private int countdownSeconds = 60;

        [SerializeField, LunaPlaygroundField("AppLovin", 2, "02 Store")]
        private bool appLovin = true;

        public float RemainingSeconds { get; private set; }
        public int DisplaySeconds { get { return Mathf.CeilToInt(RemainingSeconds); } }
        public bool IsEnded { get; private set; }
        public bool TimedOut { get; private set; }
        public bool StoreRequested { get; private set; }
        public bool Paused { get { return paused; } }
        public event System.Action RoundEnded;
        public event System.Action<bool> PauseChanged;

        private bool paused;
        private bool interacted;
        private int endFrame;
        private int storeFrame = -1;

        private void OnEnable()
        {
            Luna.Unity.LifeCycle.OnPause += Pause;
            Luna.Unity.LifeCycle.OnResume += Resume;
        }

        private void OnDisable()
        {
            Luna.Unity.LifeCycle.OnPause -= Pause;
            Luna.Unity.LifeCycle.OnResume -= Resume;
        }

        private void Pause()
        {
            paused = true;
            if (PauseChanged != null) PauseChanged(true);
        }

        private void Resume()
        {
            paused = false;
            if (PauseChanged != null) PauseChanged(false);
        }

        private void Start()
        {
            if (!IsEnded) BeginRound();
        }

        // Call again only for a deliberate new round, never for resume or rotation.
        public void BeginRound()
        {
            IsEnded = false;
            TimedOut = false;
            StoreRequested = false;
            interacted = false;
            RemainingSeconds = Mathf.Max(0, countdownSeconds);
        }

        private void Update()
        {
            if (paused || StoreRequested) return;
            bool down = Input.GetMouseButtonDown(0);

            if (IsEnded)
            {
                // Only a fresh down edge in a later frame. A held press or its release
                // cannot trigger this, even if the webview lost the release event.
                if (!appLovin || Time.frameCount == endFrame || !down) return;
                // A scripted end before any interaction must not redirect on the first tap.
                if (!interacted) { interacted = true; return; }
                RequestStoreOnce();
                return;
            }

            // For AppLovin, never count time spent waiting for the first interaction.
            if (appLovin && !interacted)
            {
                if (!down) return;
                interacted = true;
                if (RemainingSeconds > 0f) return;
            }

            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
            if (RemainingSeconds > 0f) return;
            TimedOut = true;
            EndGame();
        }

        /// <summary>Corner DOWNLOAD button: every press opens the store, at any moment of the ad.
        /// The first press also ends the round (GameEnded once). The tap is on the install button itself,
        /// so no extra tap is required in either mode; one press never requests the store twice.</summary>
        public void CtaPressed()
        {
            if (paused) return;
            if (!IsEnded) EndGame();
            // EndGame (AppLovin off) or the end-of-round tap handler may already have asked this frame
            if (storeFrame == Time.frameCount) return;
            StoreRequested = true;
            storeFrame = Time.frameCount;
            Luna.Unity.Playable.InstallFullGame();
        }

        // Route win, loss, scripted completion and timeout here. No other store handler.
        public void EndGame()
        {
            if (IsEnded) return;
            IsEnded = true;
            endFrame = Time.frameCount;
            if (appLovin)
            {
                // EndGame can run before this component's Update on the winning frame.
                if (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
                    interacted = true;
            }

            Luna.Unity.LifeCycle.GameEnded();
            if (!appLovin) RequestStoreOnce();
            if (RoundEnded != null) RoundEnded();
        }

        private void RequestStoreOnce()
        {
            if (StoreRequested) return;
            StoreRequested = true;
            storeFrame = Time.frameCount;
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
