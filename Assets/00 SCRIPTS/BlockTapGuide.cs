using UnityEngine;

public class BlockTapGuide : MonoBehaviour
{
    [SerializeField] private RectTransform hand;
    [SerializeField] private RectTransform[] portraitBlocks;
    [SerializeField] private RectTransform[] landscapeBlocks;

    private const float TapTime = 0.24f;
    private const float WaitTime = 0.2f;
    private const float MoveTime = 0.4f;
    private float elapsed;
    private int index;
    private Vector3 restScale;

    private void Awake()
    {
        restScale = hand.localScale;
    }

    private void LateUpdate()
    {
        RectTransform[] blocks = portraitBlocks[0].gameObject.activeInHierarchy ? portraitBlocks : landscapeBlocks;
        const float stepTime = TapTime + WaitTime + MoveTime;
        elapsed += Time.deltaTime;
        int steps = Mathf.FloorToInt(elapsed / stepTime);
        elapsed -= steps * stepTime;
        index = (index + steps) % blocks.Length;

        RectTransform current = blocks[index];
        RectTransform next = blocks[(index + 1) % blocks.Length];
        Vector3 from = current.TransformPoint(current.rect.center);
        Vector3 to = next.TransformPoint(next.rect.center);
        float move = Mathf.SmoothStep(0f, 1f, (elapsed - TapTime - WaitTime) / MoveTime);
        float press = elapsed < TapTime ? Mathf.Sin(Mathf.PI * elapsed / TapTime) : 0f;
        hand.position = Vector3.Lerp(from, to, move);
        hand.localPosition += new Vector3(28f, -28f + (1f - press) * 12f, 0f);
        hand.localScale = restScale * (1f - 0.18f * press);
    }
}
