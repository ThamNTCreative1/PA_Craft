using UnityEngine;

// End card responsive: dọc = tiêu đề / ảnh / nút xếp dọc; ngang = ảnh trái, tiêu đề + nút phải.
// Tự co cho vừa màn hình, nảy khi hiện, nút Play Now nhịp đập.
public class EndCardLayout : MonoBehaviour
{
    public RectTransform content;
    public RectTransform title;
    public RectTransform titleShadow;
    public RectTransform card;
    public RectTransform playNow;

    static readonly Vector2 PortraitSize = new Vector2(760f, 1180f);
    static readonly Vector2 LandscapeSize = new Vector2(1560f, 760f);
    float startTime;

    void OnEnable()
    {
        startTime = Time.time;
        Layout();
    }

    void OnRectTransformDimensionsChange()
    {
        if (content != null) Layout();
    }

    void Update()
    {
        Layout();
    }

    static void Place(RectTransform r, float x, float y)
    {
        Vector2 c = new Vector2(0.5f, 0.5f);
        r.anchorMin = c;
        r.anchorMax = c;
        r.pivot = c;
        r.anchoredPosition = new Vector2(x, y);
    }

    void Layout()
    {
        Rect area = ((RectTransform)transform).rect;
        if (area.width <= 0f || area.height <= 0f) return;
        bool landscape = area.width > area.height;
        Vector2 need = landscape ? LandscapeSize : PortraitSize;
        content.sizeDelta = need;

        if (landscape)
        {
            Place(card, -400f, 0f);
            Place(title, 360f, 170f);
            Place(titleShadow, 366f, 164f);
            Place(playNow, 360f, -170f);
        }
        else
        {
            Place(title, 0f, 515f);
            Place(titleShadow, 6f, 509f);
            Place(card, 0f, 30f);
            Place(playNow, 0f, -480f);
        }

        float fit = area.height * 0.92f / need.y;
        float fitW = area.width * 0.92f / need.x;
        if (fitW < fit) fit = fitW;
        if (fit > 1.15f) fit = 1.15f;

        float t = Time.time - startTime;
        float k = t / 0.35f;
        float pop = k >= 1f ? 1f : 1f + Mathf.Sin(k * Mathf.PI) * 0.12f - (1f - k) * (1f - k);
        if (pop < 0f) pop = 0f;
        content.localScale = new Vector3(fit * pop, fit * pop, 1f);

        float beat = 1f + Mathf.Abs(Mathf.Sin(t * 3.2f)) * 0.07f;
        playNow.localScale = new Vector3(beat, beat, 1f);
    }
}
