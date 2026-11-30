using UnityEngine;

public sealed class PetWanderAgent : MonoBehaviour
{
    internal Transform IncomeAnchor { get; set; }
    private Vector3 center;
    private Vector2 areaSize;
    private float moveSpeed;
    private Vector3 target;
    private float waitUntil;
    private Animator animator;
    private float revealAt = -1f;
    private Vector3 hatchPosition, hatchScale;
    private Quaternion hatchRotation;
    private Saeeh.EggActor flyTarget;

    public void Reveal(Saeeh.EggActor player)
    {
        revealAt = Time.time;
        hatchPosition = transform.position;
        hatchScale = transform.localScale;
        hatchRotation = transform.rotation;
        flyTarget = player;
        SetRunning(false);
    }

    public void Configure([Bridge.Ref] Vector3 localCenter, [Bridge.Ref] Vector2 size, float speed, Animator petAnimator)
    {
        animator = petAnimator && petAnimator.runtimeAnimatorController ? petAnimator : null;
        center = localCenter;
        areaSize = size;
        moveSpeed = speed;
        PickTarget();
    }

    private void Update()
    {
        if (revealAt >= 0f)
        {
            float t = Time.time - revealAt;
            if (t < 2f)
            {
                float lift = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(t, 2f - t) / 0.25f));
                transform.position = hatchPosition + Vector3.up * (0.5f * lift);
                transform.rotation = hatchRotation * Quaternion.Euler(0f, 270f * Mathf.Clamp(t - 0.25f, 0f, 1.5f), 0f);
                return;
            }
            if (flyTarget)
            {
                float f = Mathf.Clamp01((t - 2f) / 0.8f);
                transform.position = Vector3.Lerp(hatchPosition, flyTarget.CarryPosition, f) + Vector3.up * (2.5f * Mathf.Sin(f * Mathf.PI));
                transform.localScale = hatchScale * Mathf.Lerp(1f, 0.2f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(2f * f - 1f)));
                transform.Rotate(0f, 270f * Time.deltaTime, 0f);
                if (f >= 1f) Destroy(gameObject);
                return;
            }
            transform.position = hatchPosition;
            revealAt = -1f;
        }
        if (Time.time < waitUntil)
        {
            SetRunning(false);
            return;
        }
        Vector3 delta = target - transform.localPosition;
        delta.y = 0f;
        if (delta.sqrMagnitude < 0.05f)
        {
            SetRunning(false);
            waitUntil = Time.time + Random.Range(0.4f, 1.4f);
            PickTarget();
            return;
        }
        SetRunning(true);
        Vector3 step = delta.normalized * moveSpeed * Time.deltaTime;
        transform.localPosition += Vector3.ClampMagnitude(step, delta.magnitude);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(delta.normalized), 1f - Mathf.Exp(-8f * Time.deltaTime));
    }

    private void PickTarget()
    {
        target = center + new Vector3(
            Random.Range(-areaSize.x, areaSize.x) * 0.5f,
            0f,
            Random.Range(-areaSize.y, areaSize.y) * 0.5f);
    }

    private void SetRunning(bool running)
    {
        if (animator) animator.SetBool("Run", running);
    }
}
