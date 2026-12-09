using UnityEngine;

// Animated fog wall at the exit: a few soft sprite layers that sway, breathe and pulse.
public class FogCurtain : MonoBehaviour
{
    [SerializeField] SpriteRenderer[] layers;
    [SerializeField] float sway = 0.25f;
    [SerializeField] float pulse = 0.25f;

    Vector3[] basePos;
    Vector3[] baseScale;
    float[] baseAlpha;

    void Start()
    {
        int n = layers.Length;
        basePos = new Vector3[n];
        baseScale = new Vector3[n];
        baseAlpha = new float[n];
        for (int i = 0; i < n; i++)
        {
            basePos[i] = layers[i].transform.localPosition;
            baseScale[i] = layers[i].transform.localScale;
            baseAlpha[i] = layers[i].color.a;
        }
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < layers.Length; i++)
        {
            float ph = i * 1.7f;
            Transform tr = layers[i].transform;
            tr.localPosition = basePos[i] + new Vector3(Mathf.Sin(t * 0.6f + ph) * sway, Mathf.Sin(t * 0.4f + ph) * sway * 0.4f, 0f);
            float s = 1f + Mathf.Sin(t * 0.8f + ph) * 0.04f;
            tr.localScale = new Vector3(baseScale[i].x * s, baseScale[i].y * s, baseScale[i].z);
            Color c = layers[i].color;
            c.a = baseAlpha[i] * (1f - pulse * 0.5f + Mathf.Sin(t * 1.3f + ph) * pulse * 0.5f);
            layers[i].color = c;
        }
    }
}
