using UnityEngine;

namespace GardenRumble
{
    /// <summary>
    /// End-of-round / store flow. Scripted end, time-out and the corner CTA all go through <see cref="EndGame"/>:
    /// GameEnded() is sent once. AppLovin on: the store opens on the next fresh tap. Off: right after GameEnded().
    /// After the end every further fresh tap opens the store again.
    /// </summary>
    public sealed class RumbleFlow : MonoBehaviour
    {
        [SerializeField, LunaPlaygroundField("Countdown (seconds)", 1, "01 Gameplay")]
        private int countdownSeconds = 60;

        [SerializeField, LunaPlaygroundField("AppLovin", 2, "02 Store")]
        private bool appLovin = true;

        public bool IsEnded { get; private set; }
        public bool TimedOut { get; private set; }
        public bool Paused { get; private set; }
        public float RemainingSeconds { get; private set; }

        public event System.Action RoundEnded;
        public event System.Action<bool> PauseChanged;

        private bool _interacted;
        private int _endFrame = -1;
        private int _storeFrame = -1;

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

        private void Start()
        {
            RemainingSeconds = Mathf.Max(0, countdownSeconds);
        }

        private void Pause()
        {
            Paused = true;
            if (PauseChanged != null) PauseChanged(true);
        }

        private void Resume()
        {
            Paused = false;
            if (PauseChanged != null) PauseChanged(false);
        }

        private void Update()
        {
            if (Paused) return;
            bool down = Input.GetMouseButtonDown(0);
            if (IsEnded)
            {
                if (!down || Time.frameCount == _endFrame) return;
                // a time-out before any interaction must not redirect on the very first tap
                if (appLovin && !_interacted)
                {
                    _interacted = true;
                    return;
                }

                OpenStore();
                return;
            }

            if (down) _interacted = true;
            if (appLovin && !_interacted) return;
            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
            if (RemainingSeconds > 0f) return;
            TimedOut = true;
            EndGame();
        }

        /// <summary>Corner PLAY NOW: ends the round and opens the store with the same tap.</summary>
        public void CtaPressed()
        {
            if (Paused) return;
            _interacted = true;
            if (!IsEnded) EndGame();
            OpenStore();
        }

        public void EndGame()
        {
            if (IsEnded) return;
            IsEnded = true;
            _endFrame = Time.frameCount;
            Luna.Unity.LifeCycle.GameEnded();
            if (!appLovin) OpenStore();
            if (RoundEnded != null) RoundEnded();
        }

        private void OpenStore()
        {
            if (_storeFrame == Time.frameCount) return; // one tap, one request
            _storeFrame = Time.frameCount;
            Luna.Unity.Playable.InstallFullGame();
        }
    }
}
