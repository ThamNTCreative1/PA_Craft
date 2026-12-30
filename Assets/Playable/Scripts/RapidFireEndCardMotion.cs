using UnityEngine;
namespace RapidFire
{
    public sealed class RapidFireEndCardMotion : MonoBehaviour
    {
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private CanvasGroup playButton;
        private float elapsed;
        private Vector3 buttonRestScale;
        private bool cachedScale;
        private void OnEnable() { if (playButton != null && !cachedScale) { buttonRestScale = playButton.transform.localScale; cachedScale = true; } elapsed = 0f; if (panel != null) { panel.alpha = 0f; panel.interactable = false; } }
        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / .45f);
            panel.alpha = t * t * (3f - 2f * t);
            panel.interactable = elapsed >= .3f;
            if (playButton != null)
            {
                playButton.alpha = 1f;
                float pulse = 1f + .045f * Mathf.Sin(Mathf.Max(0f, elapsed - .45f) * Mathf.PI * 2f / 1.2f);
                playButton.transform.localScale = buttonRestScale * pulse;
            }
        }
        private void OnDisable() { if (panel != null) { panel.alpha = 1f; panel.interactable = true; } if (playButton != null) { playButton.alpha = 1f; if (cachedScale) playButton.transform.localScale = buttonRestScale; } }
    }
}
