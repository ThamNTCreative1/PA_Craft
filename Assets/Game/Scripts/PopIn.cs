using UnityEngine;

namespace CherryGame
{
    /// <summary>Hiệu ứng nảy khi khối vừa được đặt, tự gỡ khi xong.</summary>
    public class PopIn : MonoBehaviour
    {
        public float duration = 0.18f;
        float t;
        Vector3 target;

        void Awake() { target = transform.localScale; transform.localScale = target * 0.6f; }

        void Update()
        {
            t += Time.deltaTime / duration;
            float k = t >= 1f ? 1f : 1f + Mathf.Sin(t * Mathf.PI) * 0.12f;
            transform.localScale = target * Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(t * 1.5f)) * k;
            if (t >= 1f) { transform.localScale = target; Destroy(this); }
        }
    }
}
