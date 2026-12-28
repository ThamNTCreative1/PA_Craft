using UnityEngine;

// Cũng là số thứ tự ô hotbar. Scene cbbw2_v30 dùng lại thứ tự này với block khác: xanh, hàng rào, cây non, trắng, cửa.
public enum BlockType { Pink, Door, Tulip, White, Glass }

// Một block còn thiếu của nhà mèo = 1 lần chạm. Ba trạng thái: ẩn, bóng mờ gợi ý, đã đặt.
public class BuildSpot : MonoBehaviour
{
    public BlockType type;
    public Vector3 cellPos;         // ô trên lưới của FreeBuilder (Luna không lưu được Vector3Int)
    public Vector3Int cell { get { return new Vector3Int(Mathf.RoundToInt(cellPos.x), Mathf.RoundToInt(cellPos.y), Mathf.RoundToInt(cellPos.z)); } }
    public bool auto;               // block khuất phía sau: người chơi không đặt, tự xây nốt lúc kết thúc
    public float popTime = 0.28f;

    public bool Placed { get; private set; }
    public Vector3 Center { get { return bounds.center; } }
    public Bounds WorldBounds { get { return bounds; } }

    Renderer[] rends;
    Material[][] originals;
    Bounds bounds;
    Vector3 basePos, baseScale;
    float t = -1f;

    // gọi 1 lần từ TutorialBuildFlow
    public void Init()
    {
        rends = GetComponentsInChildren<Renderer>();
        originals = new Material[rends.Length][];
        for (int i = 0; i < rends.Length; i++)
        {
            originals[i] = rends[i].sharedMaterials;
            if (i == 0) bounds = rends[i].bounds; else bounds.Encapsulate(rends[i].bounds);
        }
        basePos = transform.position; baseScale = transform.localScale;
        Hide();
    }

    public void Hide()
    {
        if (Placed) return;
        for (int i = 0; i < rends.Length; i++) rends[i].enabled = false;
    }

    public void ShowGhost(Material ghost)
    {
        if (Placed) return;
        for (int i = 0; i < rends.Length; i++)
        {
            var arr = new Material[originals[i].Length];
            for (int k = 0; k < arr.Length; k++) arr[k] = ghost;
            rends[i].sharedMaterials = arr;
            rends[i].enabled = true;
        }
    }

    public void Place()
    {
        if (Placed) return;
        Placed = true;
        for (int i = 0; i < rends.Length; i++) { rends[i].sharedMaterials = originals[i]; rends[i].enabled = true; }
        t = 0f;
        Apply(0.01f);
    }

    void Update()
    {
        if (t < 0f) return;
        t += Time.deltaTime / popTime;
        if (t >= 1f) { t = -1f; Apply(1f); return; }
        Apply(t < 0.65f ? Mathf.Lerp(0.2f, 1.12f, t / 0.65f) : Mathf.Lerp(1.12f, 1f, (t - 0.65f) / 0.35f));
    }

    // phóng to quanh tâm khối (pivot của mesh nằm ở góc nhà)
    void Apply(float s)
    {
        transform.localScale = baseScale * s;
        transform.position = bounds.center + (basePos - bounds.center) * s;
    }
}
