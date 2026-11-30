using UnityEngine;

namespace Saeeh
{
    public class PlayNowPulse : MonoBehaviour
    {
        private Vector3 baseScale;
        private float elapsed;

        private void Awake() => baseScale = transform.localScale;
        private void OnEnable() => elapsed = 0f;

        private void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            float pulse = 1f + 0.05f * (1f - Mathf.Cos(elapsed * Mathf.PI * 2f));
            transform.localScale = baseScale * pulse;
        }

        private void OnDisable() => transform.localScale = baseScale;
    }
}
