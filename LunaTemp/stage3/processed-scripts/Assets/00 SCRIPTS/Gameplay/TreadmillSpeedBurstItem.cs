using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class TreadmillSpeedBurstItem : MonoBehaviour
{
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private TextMeshPro valueText;

    private Transform target;
    private Vector3 origin;
    private Vector3 destination;
    private Vector3 authoredScale;
    private Color iconColor;
    private Color textColor;
    private float elapsed;

    public void SetIconMaterial(Material material)
    {
        if (iconRenderer && material) iconRenderer.sharedMaterial = material;
    }

    public bool Active { get; private set; }

    private void Awake()
    {
        authoredScale = transform.localScale;
        iconColor = iconRenderer != null ? iconRenderer.color : Color.white;
        textColor = valueText != null ? valueText.color : Color.white;
    }

    public void Play(Transform player, [Bridge.Ref] Vector3 start, [Bridge.Ref] Vector3 end, double amount)
    {
        target = player;
        origin = start;
        destination = end;
        elapsed = 0f;
        if (valueText != null) valueText.text = $"+{Saeeh.EggHud.Number(amount)}";
        transform.position = start;
        transform.localScale = authoredScale * 0.65f;
        SetAlpha(0f);
        Active = true;
        gameObject.SetActive(true);
    }

    public void Tick(float deltaTime, float spreadTime, float holdTime, float attractTime,
        float fadeStart, float endScale, [Bridge.Ref] Vector3 targetOffset, [Bridge.Ref] Quaternion billboardRotation)
    {
        if (!Active) return;
        if (target == null)
        {
            Recycle();
            return;
        }

        elapsed += Mathf.Max(0f, deltaTime);
        float safeSpreadTime = Mathf.Max(0.01f, spreadTime);
        float safeHoldTime = Mathf.Max(0f, holdTime);
        float safeAttractTime = Mathf.Max(0.01f, attractTime);
        float totalDuration = safeSpreadTime + safeHoldTime + safeAttractTime;
        float alpha;

        if (elapsed < safeSpreadTime)
        {
            float progress = Mathf.Clamp01(elapsed / safeSpreadTime);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            transform.position = Vector3.LerpUnclamped(origin, destination, eased);
            transform.localScale = authoredScale * Mathf.Lerp(0.65f, 1f, eased);
            alpha = Mathf.Clamp01(progress * 4f);
        }
        else if (elapsed < safeSpreadTime + safeHoldTime)
        {
            transform.position = destination;
            transform.localScale = authoredScale;
            alpha = 1f;
        }
        else
        {
            float progress = Mathf.Clamp01(
                (elapsed - safeSpreadTime - safeHoldTime) / safeAttractTime);
            // SmoothStep keeps the attraction visible throughout the phase. The previous
            // quadratic ease barely moved at first, then covered most of the distance in
            // the final frames, which looked like the item disappeared instead of returning.
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            transform.position = Vector3.LerpUnclamped(
                destination,
                target.position + targetOffset,
                eased);
            float safeFadeStart = Mathf.Clamp(fadeStart, 0f, 0.98f);
            float safeEndScale = Mathf.Clamp(endScale, 0.05f, 1f);
            float fadeProgress = Mathf.InverseLerp(safeFadeStart, 1f, progress);
            float easedFade = Mathf.SmoothStep(0f, 1f, fadeProgress);
            transform.localScale = authoredScale * Mathf.Lerp(1f, safeEndScale, easedFade);
            alpha = 1f - easedFade;
        }

        transform.rotation = billboardRotation;
        SetAlpha(alpha);
        if (elapsed >= totalDuration) Recycle();
    }

    public void Recycle()
    {
        Active = false;
        target = null;
        elapsed = 0f;
        transform.localScale = authoredScale;
        SetAlpha(1f);
        gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        if (iconRenderer != null)
        {
            Color color = iconColor;
            color.a *= Mathf.Clamp01(alpha);
            iconRenderer.color = color;
        }

        if (valueText != null)
        {
            Color color = textColor;
            color.a *= Mathf.Clamp01(alpha);
            valueText.color = color;
        }
    }

}
