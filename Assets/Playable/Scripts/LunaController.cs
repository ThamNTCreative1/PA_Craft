using UnityEngine;

namespace RapidFire
{
    public sealed class LunaController : MonoBehaviour
    {
        [LunaPlaygroundField("time")]
        [Tooltip("Seconds from the first shot until the transparent CTA is enabled. 0 disables the timer.")]
        public float time = 30f;

        [LunaPlaygroundAsset("BGM")]
        public AudioClip BGM;

        [SerializeField] private RapidFireGame game;
        [SerializeField] private GameObject transparentCTA;
        private float elapsed;
        private bool started;
        private bool clicked;
        public bool CTAReady { get; private set; }

        private void Awake()
        {
            if (transparentCTA != null) transparentCTA.SetActive(false);
        }

        public void BeginGameplay()
        {
            if (started) return;
            started = true;
            elapsed = 0f;
        }

        private void Update()
        {
            if (!started || CTAReady || game == null || game.Finished || time <= 0f) return;
            elapsed += Time.deltaTime;
            if (elapsed < time) return;
            CTAReady = true;
            game.StopFire();
            if (transparentCTA != null) transparentCTA.SetActive(true);
        }

        public void ClickTimedCTA()
        {
            if (!CTAReady || clicked || game == null) return;
            clicked = true;
            game.EndFromCTA();
            if (transparentCTA != null) transparentCTA.SetActive(false);
            game.Install();
        }
    }
}
