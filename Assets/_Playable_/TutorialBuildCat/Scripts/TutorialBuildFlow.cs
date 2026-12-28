using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Luồng: Intro -> mở túi đồ (dấu ba chấm) -> chọn block hồng -> đặt 4 block hồng
//        -> hiện thanh 5 block, chọn block trắng, đặt theo mũi tên -> tự đi và đặt block ở bất kỳ đâu -> end card.
public class TutorialBuildFlow : MonoBehaviour
{
    public enum Step { Intro, OpenInventory, PickPink, PlacePink, PickWhite, PlaceWhite, Free, End }
    public Step step;

    [Header("World")]
    public TutorialBuildConfig config;
    public Camera cam;
    public CatCamera catCamera;
    public HeroMover hero;
    public CharacterWalker heroWalker;
    public NpcWander[] npcs;
    public FreeBuilder builder;
    public BuildSpot[] spots;               // theo thứ tự đặt; mỗi spot = 1 block; các spot Pink đầu tiên thuộc Bước 1
    public int pinkTutorialCount = 4;
    public Material ghostMaterial;
    public ParticleSystem placeFx, finishFx;
    public AudioSource bgm;

    [Header("UI")]
    public RectTransform uiLayer;           // full màn hình, gốc toạ độ cho tay / mũi tên
    public GameObject hud;
    public TapCatcher tapCatcher;
    public Button jumpButton;
    public GameObject dim;
    public Button dotsButton;
    public Button[] slotButtons;            // theo thứ tự BlockType
    public Image[] slotIcons;
    public Text[] slotCounts;
    public RectTransform selectFrame;
    public InventoryPanel panel;
    public RectTransform hand, arrow, flyIcon;
    public Text hint;
    public GameObject endCard;
    public Text endTitle, endButtonText;
    public RectTransform endButton;
    public CtaOverlay cta;

    [Header("Timing")]
    public float introHold = 1.3f;
    public float cameraMove = 1.1f;
    public float idleHint = 6f;              // chơi tự do mà để yên lâu thì nhắc lại dòng chữ

    Material ghost;
    BlockType selected;
    bool hasSelection, busy, touched;
    int freePlaced;
    readonly int[] stock = { 99, 99, 99, 99, 99 };
    float idle, playTime;
    BuildSpot next;                         // chỗ mũi tên đang chỉ
    readonly Vector3[] corners = new Vector3[8];

    void Start()
    {
        ghost = new Material(ghostMaterial);
        for (int i = 0; i < spots.Length; i++) spots[i].Init();
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int k = i;
            slotButtons[i].onClick.AddListener(() => TapSlot(k));
            slotIcons[i].gameObject.SetActive(false); slotCounts[i].gameObject.SetActive(false);
        }
        dotsButton.onClick.AddListener(TapDots);
        jumpButton.onClick.AddListener(hero.Jump);
        tapCatcher.OnTap += TapWorld;
        tapCatcher.OnLook += catCamera.Look;
        builder.Init();
        panel.OnPickPink += PickPink;
        panel.OnClose += () => { panel.Hide(); GoOpenInventory(); };

        endTitle.text = config.endText; endButtonText.text = config.buttonText;
        if (config.bgm != null) bgm.clip = config.bgm;
        panel.Hide(); endCard.SetActive(false); cta.gameObject.SetActive(false); dim.SetActive(false);
        hud.SetActive(false); hint.gameObject.SetActive(false); hand.gameObject.SetActive(false);
        arrow.gameObject.SetActive(false); flyIcon.gameObject.SetActive(false); selectFrame.gameObject.SetActive(false);
        StartCoroutine(Intro());
    }

    // ------------------------------------------------------------------ các bước

    IEnumerator Intro()
    {
        step = Step.Intro;
        catCamera.Snap(0f);
        yield return new WaitForSeconds(introHold);
        heroWalker.FaceTowards(catCamera.target);
        catCamera.MoveTo(1f, cameraMove);
        yield return new WaitForSeconds(cameraMove);
        hero.Begin();
        hud.SetActive(true);
        GoOpenInventory();
    }

    void GoOpenInventory()
    {
        step = Step.OpenInventory;
        dim.SetActive(true);
        SetHint(config.openText);
    }

    void TapDots()
    {
        if (step != Step.OpenInventory) return;
        Sfx.Click();
        step = Step.PickPink;
        SetHint(config.pickText);
        panel.Show();
    }

    void PickPink()
    {
        if (step != Step.PickPink || busy) return;
        StartCoroutine(PinkToHotbar());
    }

    IEnumerator PinkToHotbar()
    {
        busy = true;
        Vector2 a = ToLayer(panel.PinkCell.position), b = ToLayer(slotButtons[0].transform.position);
        panel.Hide(); dim.SetActive(false); SetHint(null);
        flyIcon.gameObject.SetActive(true);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f)
        {
            float k = Mathf.SmoothStep(0f, 1f, t);
            flyIcon.anchoredPosition = Vector2.Lerp(a, b, k) + Vector2.up * 120f * Mathf.Sin(k * Mathf.PI);
            yield return null;
        }
        flyIcon.gameObject.SetActive(false);
        busy = false;
        slotIcons[0].gameObject.SetActive(true);
        step = Step.PlacePink;
        Select(BlockType.Pink);
        SetHint(config.placeText);
    }

    IEnumerator ShowHotbar()
    {
        busy = true;
        step = Step.PickWhite;
        ClearSelection();
        SetHint(null);
        yield return new WaitForSeconds(0.35f);
        for (int i = 0; i < slotIcons.Length; i++)
        {
            slotIcons[i].gameObject.SetActive(true);   // Luna không vẽ lại Image khi chỉ đổi enabled
            RefreshCount(i);
            var pop = slotIcons[i].gameObject.AddComponent<PopIn>(); pop.duration = 0.2f;
            Sfx.Click();
            yield return new WaitForSeconds(0.08f);
        }
        busy = false;
        SetHint(config.whiteText);
    }

    void TapSlot(int i)
    {
        if (busy || !slotIcons[i].gameObject.activeSelf || step < Step.PlacePink || step == Step.End) return;
        idle = 0f;
        if (step == Step.PickWhite && i != (int)BlockType.White) { Sfx.Click(); return; }
        if (step == Step.PlacePink || step == Step.PlaceWhite) return;
        Sfx.Click();
        if (step == Step.PickWhite) { step = Step.PlaceWhite; SetHint(config.placeText); }
        Select((BlockType)i);
    }

    void TapWorld(Vector2 pos)
    {
        if (busy || !hasSelection) return;
        if (step != Step.PlacePink && step != Step.PlaceWhite && step != Step.Free) return;
        if (step == Step.Free) { PlaceFree(pos); return; }
        var s = SpotAt(pos);
        if (s != null) Place(s);
    }

    // Chơi tự do: đặt 1 block vào mặt vừa chạm. Trúng chỗ thiếu của nhà và đúng loại thì dùng luôn block của nhà.
    void PlaceFree(Vector2 pos)
    {
        Vector3Int c;
        idle = 0f;
        if (!builder.Target(cam.ScreenPointToRay(pos), selected, hero.transform.position, out c)) return;
        BuildSpot s = null;
        for (int i = 0; i < spots.Length; i++) if (!spots[i].Placed && spots[i].type == selected && spots[i].cell == c) { s = spots[i]; break; }
        if (s != null) { s.Place(); builder.Fill(c, selected); } else builder.Place(c, selected);
        Sfx.Place();
        Vector3 at = builder.Center(c);
        placeFx.transform.position = at; placeFx.Play();
        hero.Face(at);
        stock[(int)selected] = Mathf.Max(1, stock[(int)selected] - 1);
        RefreshCount((int)selected);
        SetHint(null);
        freePlaced++;
        if (config.freeBlocks > 0 && freePlaced >= config.freeBlocks) StartCoroutine(Finish());
    }

    void Place(BuildSpot s)
    {
        idle = 0f;
        s.Place(); Sfx.Place();
        builder.Fill(s.cell, s.type);
        placeFx.transform.position = s.Center; placeFx.Play();
        hero.Face(s.Center);
        if (step == Step.PlaceWhite) { stock[(int)s.type]--; RefreshCount((int)s.type); }

        if (step == Step.PlacePink)
        {
            if (TutorialPinkLeft()) ShowGhosts(); else StartCoroutine(ShowHotbar());
        }
        else if (step == Step.PlaceWhite)
        {
            step = Step.Free;             // từ đây không còn mũi tên / ô gợi ý
            SetHint(config.freeText);
            ShowGhosts();
            catCamera.Follow(true, 1.2f);
        }
    }

    // Xây nốt phần còn lại (nếu có) rồi hiện end card
    IEnumerator Finish()
    {
        if (step == Step.End) yield break;
        step = Step.End; busy = false;
        ClearSelection(); SetHint(null);
        panel.Hide(); dim.SetActive(false); flyIcon.gameObject.SetActive(false);
        hero.End();
        catCamera.Follow(false, 1.2f); catCamera.MoveTo(2f, 1.2f);   // lùi ra xem cả nhà xây nốt
        yield return new WaitForSeconds(0.25f);
        int left = 0;
        for (int i = 0; i < spots.Length; i++) if (!spots[i].Placed && !spots[i].auto) left++;
        var gap = new WaitForSeconds(Mathf.Min(0.09f, 2f / Mathf.Max(1, left)));   // từng block một, tổng tối đa ~2 giây
        for (int i = 0, n = 0; i < spots.Length; i++)
        {
            if (spots[i].Placed || builder.Occupied(spots[i].cell)) continue;   // chỗ người chơi đã đặt block khác thì giữ nguyên
            builder.Fill(spots[i].cell, spots[i].type);
            if (spots[i].auto) { spots[i].Place(); continue; }   // đứng cuối danh sách, lúc này đã bị che khuất
            spots[i].Place();
            if (n++ % 3 == 0) Sfx.Place();
            yield return gap;
        }
        yield return new WaitForSeconds(0.3f);
        hud.SetActive(false);
        finishFx.Play(); Sfx.Extra();
        catCamera.MoveTo(3f, 1.4f);
        yield return new WaitForSeconds(0.9f);
        endCard.SetActive(true);
        endCard.transform.SetAsLastSibling();
        cta.Activate();          // phủ nút CTA trong suốt: chạm đâu cũng mở store
    }

    // ------------------------------------------------------------------ chọn block / bóng gợi ý

    void Select(BlockType t)
    {
        selected = t; hasSelection = true;
        selectFrame.gameObject.SetActive(true);
        selectFrame.anchoredPosition = ((RectTransform)slotButtons[(int)t].transform).anchoredPosition;
        ShowGhosts();
    }

    void ClearSelection()
    {
        hasSelection = false; next = null;
        selectFrame.gameObject.SetActive(false);
        for (int i = 0; i < spots.Length; i++) spots[i].Hide();
    }

    // spot i có được đặt ở bước hiện tại không
    bool Available(int i)
    {
        if (spots[i].Placed || spots[i].auto) return false;
        if (step == Step.PlacePink) return i < pinkTutorialCount;
        return step == Step.PlaceWhite && spots[i] == FirstOf(BlockType.White);
    }

    // chỉ gợi ý đúng 1 block kế tiếp, không sáng cả mảng
    void ShowGhosts()
    {
        next = null;
        for (int i = 0; i < spots.Length; i++)
        {
            if (next == null && hasSelection && spots[i].type == selected && Available(i))
            {
                next = spots[i];
                next.ShowGhost(ghost);
            }
            else spots[i].Hide();
        }
    }

    bool TutorialPinkLeft()
    {
        for (int i = 0; i < pinkTutorialCount; i++) if (!spots[i].Placed) return true;
        return false;
    }

    BuildSpot FirstOf(BlockType t) { for (int i = 0; i < spots.Length; i++) if (!spots[i].Placed && !spots[i].auto && spots[i].type == t) return spots[i]; return null; }

    void RefreshCount(int i)
    {
        slotCounts[i].gameObject.SetActive(true);
        slotCounts[i].text = stock[i].ToString();
    }

    // Chỗ trống gần điểm chạm nhất (nới biên cho dễ bấm trên điện thoại)
    BuildSpot SpotAt(Vector2 pos)
    {
        float pad = 0.05f * Mathf.Min(Screen.width, Screen.height);
        BuildSpot best = null; float bestD = float.MaxValue;
        for (int i = 0; i < spots.Length; i++)
        {
            if (spots[i].type != selected || !Available(i)) continue;
            Vector2 min, max; ScreenRect(spots[i].WorldBounds, out min, out max);
            if (pos.x < min.x - pad || pos.x > max.x + pad || pos.y < min.y - pad || pos.y > max.y + pad) continue;
            float d = ((min + max) * 0.5f - pos).sqrMagnitude;
            if (d < bestD) { bestD = d; best = spots[i]; }
        }
        return best;
    }

    void ScreenRect(Bounds b, out Vector2 min, out Vector2 max)
    {
        Vector3 a = b.min, c = b.max;
        corners[0] = new Vector3(a.x, a.y, a.z); corners[1] = new Vector3(c.x, a.y, a.z);
        corners[2] = new Vector3(a.x, c.y, a.z); corners[3] = new Vector3(c.x, c.y, a.z);
        corners[4] = new Vector3(a.x, a.y, c.z); corners[5] = new Vector3(c.x, a.y, c.z);
        corners[6] = new Vector3(a.x, c.y, c.z); corners[7] = new Vector3(c.x, c.y, c.z);
        min = new Vector2(float.MaxValue, float.MaxValue); max = -min;
        for (int i = 0; i < 8; i++) { Vector2 p = cam.WorldToScreenPoint(corners[i]); min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
    }

    // ------------------------------------------------------------------ tay, mũi tên, chữ

    void SetHint(string s)
    {
        bool on = !string.IsNullOrEmpty(s);
        if (on) hint.text = s;
        hint.gameObject.SetActive(on);
    }

    Vector2 ToLayer(Vector2 screen)
    {
        Vector2 p; RectTransformUtility.ScreenPointToLocalPointInRectangle(uiLayer, screen, null, out p); return p;
    }

    void Update()
    {
        if (!touched && Input.GetMouseButtonDown(0))
        {
            touched = true;
            if (bgm.clip != null) { bgm.loop = true; bgm.Play(); }   // chỉ phát nhạc sau lần chạm đầu
#if LUNA || UNITY_LUNA
            Luna.Unity.LifeCycle.GameStarted();
#endif
        }
        if (step == Step.End)
        {
            if (endCard.activeSelf) endButton.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.time * 5f));
            return;
        }
        if (step != Step.Intro) playTime += Time.deltaTime;
        if (config.timeToEnd > 0f && playTime >= config.timeToEnd && !busy) { StartCoroutine(Finish()); hand.gameObject.SetActive(false); arrow.gameObject.SetActive(false); return; }

        idle += Time.deltaTime;
        if (step == Step.Free && idle > idleHint && !hint.gameObject.activeSelf) SetHint(config.freeText);
        if (hasSelection)
        {
            Color c = ghost.color; c.a = 0.6f + 0.25f * Mathf.Sin(Time.time * 5f); ghost.color = c;
        }
    }

    void LateUpdate()
    {
        bool showArrow = step != Step.End && hasSelection && next != null && !busy;
        if (arrow.gameObject.activeSelf != showArrow) arrow.gameObject.SetActive(showArrow);
        if (showArrow)
        {
            Vector2 min, max; ScreenRect(next.WorldBounds, out min, out max);
            Vector2 p = ToLayer(new Vector2((min.x + max.x) * 0.5f, max.y));
            float bob = 16f * Mathf.Abs(Mathf.Sin(Time.time * 4f));
            p.y += 14f;
            // màn ngang: không để mũi tên đè lên dòng chữ hướng dẫn
            if (hint.gameObject.activeSelf) p.y = Mathf.Min(p.y, hint.rectTransform.localPosition.y - 50f - arrow.rect.height - 16f);
            arrow.anchoredPosition = p + Vector2.up * bob;
        }
        UpdateHand();
    }

    void UpdateHand()
    {
        bool on = false; Vector2 at = Vector2.zero;
        if (!busy)
        {
            if (step == Step.OpenInventory) { on = true; at = ToLayer(dotsButton.transform.position); }
            else if (step == Step.PickPink)
            {
                on = true;
                if (!panel.PinkVisible)
                {
                    // vuốt để cuộn xuống
                    float k = Mathf.Repeat(Time.time * 0.8f, 1f);
                    Vector2 c = ToLayer(panel.viewport.TransformPoint(panel.viewport.rect.center));
                    hand.gameObject.SetActive(true);
                    hand.anchoredPosition = c + Vector2.up * Mathf.Lerp(-130f, 130f, Mathf.SmoothStep(0f, 1f, k));
                    hand.localScale = Vector3.one;
                    return;
                }
                at = ToLayer(panel.PinkCell.position);
            }
            else if (step == Step.PickWhite) { on = true; at = ToLayer(slotButtons[(int)BlockType.White].transform.position); }
            else if (step == Step.PlacePink || step == Step.PlaceWhite)
            {
                on = next != null;
                if (on) at = ToLayer(cam.WorldToScreenPoint(next.Center));
            }
        }
        if (hand.gameObject.activeSelf != on) hand.gameObject.SetActive(on);
        if (!on) return;
        float tap = Mathf.Abs(Mathf.Sin(Time.time * 4f));
        hand.anchoredPosition = at + new Vector2(6f, -14f) * tap;
        hand.localScale = Vector3.one * (1f + 0.1f * tap);
    }
}
