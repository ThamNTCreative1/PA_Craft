using UnityEngine;

public class HandTutMoveJoyStick : MonoBehaviour
{
    [SerializeField] private RectTransform hand;
    [SerializeField] private CanvasGroup handGroup;
    [SerializeField] private Animation handAnim;
    [SerializeField] private GameObject demoKnob;
    [SerializeField] private float radius, startAngle, dragDuration, circleDuration, fadeDuration, loopDelay;
    private Vector2 center;
    private float elapsed;
    private bool dragging;
    // The authored joystick guide is 304 UI units wide. Its orbit is measured
    // in joystick space, independently of the scale of the finger graphic.
    private const float OriginalBackgroundWidth = 304f * 0.8f;
    private const float PressEventTime = 29f / 60f;
    private RectTransform joystick;

    internal float OrbitRadius(float joystickWidth) => radius * joystickWidth / OriginalBackgroundWidth;

    private void Awake()
    {
        center = hand.anchoredPosition;
        joystick = (RectTransform)hand.parent;
    }

    private void OnEnable()
    {
        ResetHand();
        handAnim.Play(handAnim.clip.name);
    }

    private void ResetHand()
    {
        dragging = false;
        elapsed = 0f;
        hand.anchoredPosition = center;
        handGroup.alpha = 1f;
        demoKnob.SetActive(false);
    }

    // Called by the original press clip just before the finger starts to drag.
    public void OnHandHoldComplete()
    {
        if (dragging) return;
        dragging = true;
        elapsed = 0f;
        demoKnob.SetActive(true);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (!dragging)
        {
            // Luna can skip a legacy AnimationEvent when advancing past it.
            if (elapsed >= PressEventTime) OnHandHoldComplete();
            return;
        }
        float drag = Mathf.Clamp01(elapsed / dragDuration);
        float turn = Mathf.Clamp01((elapsed - dragDuration) / circleDuration);
        float angle = (startAngle + 360f * turn) * Mathf.Deg2Rad;
        float orbit = OrbitRadius(joystick.rect.width);
        hand.anchoredPosition = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (orbit * drag * (2f - drag));
        float fade = Mathf.Clamp01((elapsed - dragDuration - circleDuration) / fadeDuration);
        handGroup.alpha = (1f - fade) * (1f - fade);
        if (elapsed < dragDuration + circleDuration + fadeDuration + loopDelay) return;
        ResetHand();
        handAnim.Play(handAnim.clip.name);
    }
}
