using System;
using UnityEngine;
using UnityEngine.UI;

// Bảng "Colored": lưới block cuộn dọc. Chỉ block hồng (pinkIndex) là chọn được trong tutorial.
public class InventoryPanel : MonoBehaviour
{
    public RectTransform window;
    public ScrollRect scroll;
    public RectTransform viewport, content;
    public Button closeButton;
    public Button[] cells;
    public RectTransform pinkFrame;
    public int pinkIndex = 45;
    public float autoScrollAfter = 5f;      // người chơi không vuốt thì tự cuộn tới block hồng

    public event Action OnPickPink;
    public event Action OnClose;

    float openT = 1f, idle, shakeT;
    RectTransform shakeCell;
    bool hooked;

    public RectTransform PinkCell { get { return (RectTransform)cells[pinkIndex].transform; } }

    // vị trí cuộn để block hồng nằm giữa khung nhìn
    float PinkScrollY
    {
        get
        {
            float max = Mathf.Max(0f, content.rect.height - viewport.rect.height);
            return Mathf.Clamp(-PinkCell.anchoredPosition.y - viewport.rect.height * 0.5f, 0f, max);
        }
    }

    public bool PinkVisible
    {
        get
        {
            float y = -PinkCell.anchoredPosition.y - content.anchoredPosition.y;   // tính từ mép trên khung nhìn
            float h = PinkCell.rect.height * 0.5f;
            return y - h > -4f && y + h < viewport.rect.height + 4f;
        }
    }

    public void Show()
    {
        if (!hooked)
        {
            hooked = true;
            closeButton.onClick.AddListener(() => { Sfx.Click(); if (OnClose != null) OnClose(); });
            for (int i = 0; i < cells.Length; i++) { int k = i; cells[i].onClick.AddListener(() => Tap(k)); }
        }
        gameObject.SetActive(true);
        content.anchoredPosition = Vector2.zero;
        scroll.velocity = Vector2.zero;
        idle = 0f; openT = 0f; window.localScale = Vector3.one * 0.6f;
        pinkFrame.gameObject.SetActive(false);
    }

    public void Hide() { gameObject.SetActive(false); }

    void Tap(int i)
    {
        Sfx.Click(); idle = 0f;
        if (i == pinkIndex) { if (OnPickPink != null) OnPickPink(); return; }
        if (shakeCell != null) shakeCell.localRotation = Quaternion.identity;
        shakeCell = (RectTransform)cells[i].transform; shakeT = 0.3f;
    }

    void Update()
    {
        if (openT < 1f)
        {
            openT = Mathf.Min(1f, openT + Time.deltaTime / 0.2f);
            window.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, 1f - (1f - openT) * (1f - openT));
        }
        if (shakeT > 0f)
        {
            shakeT -= Time.deltaTime;
            shakeCell.localRotation = Quaternion.Euler(0f, 0f, shakeT > 0f ? Mathf.Sin(shakeT * 50f) * 8f : 0f);
        }
        bool visible = PinkVisible;
        if (pinkFrame.gameObject.activeSelf != visible) pinkFrame.gameObject.SetActive(visible);
        if (visible) pinkFrame.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 7f));

        if (Input.GetMouseButton(0)) idle = 0f; else idle += Time.deltaTime;
        if (!visible && idle > autoScrollAfter)
        {
            var p = content.anchoredPosition;
            p.y = Mathf.MoveTowards(p.y, PinkScrollY, 500f * Time.deltaTime);
            content.anchoredPosition = p;
        }
    }
}
