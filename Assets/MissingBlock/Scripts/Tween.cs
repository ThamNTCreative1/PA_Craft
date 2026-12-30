using System;
using System.Collections;
using UnityEngine;

namespace MissingBlock
{
    /// Tiny coroutine tween helper (no DOTween dependency, Luna-safe).
    public static class Tween
    {
        public static float EaseOutBack(float t) { const float c1 = 1.70158f, c3 = c1 + 1f; return 1f + c3 * Mathf.Pow(t - 1f, 3) + c1 * Mathf.Pow(t - 1f, 2); }
        public static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3);
        public static float EaseInCubic(float t) => t * t * t;
        public static float EaseInOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;

        public static IEnumerator Run(float duration, Action<float> step, Func<float, float> ease = null, Action done = null)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                step(ease != null ? ease(k) : k);
                yield return null;
            }
            step(1f);
            done?.Invoke();
        }

        public static IEnumerator Delay(float seconds, Action done)
        {
            yield return new WaitForSeconds(seconds);
            done?.Invoke();
        }

        /// Scale punch used for "pop" feedback.
        public static IEnumerator Punch(Transform t, float amount = 0.25f, float duration = 0.3f)
        {
            Vector3 b = t.localScale;
            yield return Run(duration, k => t.localScale = b * (1f + amount * Mathf.Sin(k * Mathf.PI) * (1f - k)));
            t.localScale = b;
        }
    }
}
