using UnityEngine;

// Standalone tutorial hand: moves the hand from point A to point B and loops.
// Works with UI (RectTransform) and world objects. No dependencies, Luna friendly.
public class TutorialHandAB : MonoBehaviour
{
    [SerializeField] private Transform hand;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    private const float MoveDuration = 1f;   // A -> B
    private const float HoldAtA = 0.3f;      // pause at A before moving
    private const float HoldAtB = 0.4f;      // pause at B before restarting

    private float timer;

    private void OnEnable()
    {
        timer = 0f;
        if (hand != null && pointA != null) hand.position = pointA.position;
    }

    private void Update()
    {
        if (hand == null || pointA == null || pointB == null) return;

        timer += Time.deltaTime;
        float cycle = HoldAtA + MoveDuration + HoldAtB;
        if (timer >= cycle) timer -= cycle;

        float t = Mathf.Clamp01((timer - HoldAtA) / MoveDuration);
        hand.position = Vector3.Lerp(pointA.position, pointB.position, Mathf.SmoothStep(0f, 1f, t));
    }
}
