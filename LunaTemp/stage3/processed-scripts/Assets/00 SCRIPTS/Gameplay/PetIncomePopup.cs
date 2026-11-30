using TMPro;
using UnityEngine;

public sealed class PetIncomePopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro valueText;
    [SerializeField] private float lifetime, riseDistance, fontSize;
    [SerializeField] private Color textColor;
    private Transform pet, anchor, view;
    private int lastTick;
    private Vector3 origin;
    private float startedAt;

    public void Initialize(Transform owner, Transform label, Camera camera, double amount)
    {
        pet = owner;
        anchor = label;
        view = camera.transform;
        valueText.text = "+$" + Saeeh.EggHud.Number(amount);
        valueText.fontSize = fontSize;
        valueText.enabled = false;
        lastTick = Mathf.FloorToInt(Time.timeSinceLevelLoad);
    }

    private void LateUpdate()
    {
        if (!pet || !anchor)
        {
            Destroy(gameObject);
            return;
        }
        float now = Time.timeSinceLevelLoad;
        int tick = Mathf.FloorToInt(now);
        if (tick != lastTick)
        {
            lastTick = tick;
            valueText.enabled = (pet.position - view.position).sqrMagnitude <= 20f * 20f;
            origin = anchor.position;
            startedAt = now;
        }
        if (!valueText.enabled) return;
        float progress = Mathf.Clamp01((now - startedAt) / lifetime);
        transform.position = origin + Vector3.up * (riseDistance * progress);
        transform.rotation = view.rotation;
        Color color = textColor;
        color.a = 1f - Mathf.SmoothStep(0f, 1f, progress);
        valueText.color = color;
        if (progress >= 1f) valueText.enabled = false;
    }
}
