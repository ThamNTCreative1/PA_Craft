using UnityEngine;

namespace CherryGame
{
    /// <summary>Phóng to / thu nhỏ nhẹ liên tục để gợi ý bấm.</summary>
    public class PulseScale : MonoBehaviour
    {
        public float amount = 0.06f;
        public float speed = 5f;
        float t;

        void Update()
        {
            t += Time.unscaledDeltaTime;
            float s = 1f + Mathf.Sin(t * speed) * amount;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
