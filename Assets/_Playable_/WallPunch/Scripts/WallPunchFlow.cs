using UnityEngine;

namespace WallPunch
{
    /// <summary>
    /// Single owner of the round timer, GameEnded() and the store request (team template).
    /// Every end path (final wall target, timeout, corner CTA) goes through <see cref="EndGame"/>.
    /// AppLovin on: the store opens on the next fresh tap after the end. Off: right after GameEnded().
    /// After the end, every further fresh tap anywhere opens the store again (GameEnded() stays once per round).
    /// </summary>
    public sealed class WallPunchFlow : MonoBehaviour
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
            RemainingSeconds = Mathf.Max(1, countdownSeconds);
        }

        private void Update()
        {
            if (paused) return;
            bool down = Input.GetMouseButtonDown(0);

            if (IsEnded)
            {
                // After the end every fresh tap anywhere opens the store (any tap, any number of times).
                // Only a fresh down edge in a later frame; a held press or its release never counts.
                if (Time.frameCount == endFrame || !down) return;
                // AppLovin: a scripted end before any interaction must not redirect on the first tap.
                if (appLovin && !interacted)
                {
                    interacted = true;
                    return;
                }

                RequestStore();
                return;
            }

            // AppLovin: the clock starts with the first interaction.
            if (appLovin && !interacted)
            {
                if (!down) return;
                interacted = true;
                if (RemainingSeconds > 0f) return;
            }

            if (down) interacted = true;
            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
            if (RemainingSeconds > 0f) return;
            TimedOut = true;
            EndGame();
        }

        /// <summary>Corner PLAY NOW button: the press itself is on the install button, so it ends the round
        /// (GameEnded once) and opens the store in the same frame, in both modes.</summary>
        public void CtaPressed()
        {
            if (paused) return;
            interacted = true;
            if (!IsEnded) EndGame();
            RequestStore();
        }

        /// <summary>Final target, timeout or CTA: the only end path. No other store handler.</summary>
        public void EndGame()
        {
            if (IsEnded) return;
            IsEnded = true;
            endFrame = Time.frameCount;
            if (appLovin)
            {
                // EndGame can run before this component's Update on the finishing frame.
                if (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
                    interacted = true;
            }

            Luna.Unity.LifeCycle.GameEnded();
            if (!appLovin) RequestStore();
            if (RoundEnded != null) RoundEnded();
        }

        /// <summary>Opens the store; at most once per frame, again on every later tap after the end.</summary>
        private void RequestStore()
        {
            if (storeFrame == Time.frameCount) return;
            storeFrame = Time.frameCount;
            StoreRequested = true;
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
