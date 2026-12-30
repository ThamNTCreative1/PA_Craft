using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>
    /// Hướng dẫn bằng bàn tay:
    ///  1) chạm ô đầu tiên để cầm khối -> 2) bấm nút Đặt -> 3) vuốt (hình ∞) để xoay góc nhìn -> 4) kéo joystick để di chuyển.
    /// Người chơi vừa bắt đầu thao tác đúng là tắt bước đó và chuyển ngay sang bước tiếp theo.
    /// </summary>
    public class Tutorial : MonoBehaviour
    {
        public bool tutorialEnabled = true;
        [Tooltip("Có bước hướng dẫn kéo joystick hay không")] public bool includeMoveStep = false;
        public string hintSelect = "Tap to pick up a block";
        public string hintPlace = "Tap PLACE to build!";
        public string hintLook = "SWIPE TO MOVE";
        public string hintMove = "Use the joystick to walk";

        [Header("References")]
        public RectTransform hand;
        public Image handImage;
        public Text hintLabel;
        public CanvasGroup group;
        public Hotbar hotbar;
        public RectTransform firstSlot;
        public RectTransform joystick;
        public RectTransform placeButton;
        public ThirdPersonCamera cam;
        public Transform player;
        public BlockPlacer placer;
        [Tooltip("Hình ∞ cho bước xoay góc nhìn")] public RectTransform infinity;
        [Tooltip("Chữ dưới hình ∞")] public Text infinityLabel;
        [Tooltip("Lớp phủ đen (RectTransform phủ toàn màn hình, chứa 4 mảnh Image: Top/Bottom/Left/Right)")] public RectTransform dim;

        [Header("Lớp phủ đen")]
        [Tooltip("Chừa lỗ sáng quanh ô/nút đang được chỉ")] public bool highlightTarget = true;
        [Tooltip("Khoảng chừa thêm quanh phần tử được làm sáng (px)")] public float highlightPadding = 8f;
        [Tooltip("Lỗ sáng bo tròn ở bước bấm nút Đặt (cần mảnh 'Hole' dùng sprite lỗ tròn trong Dim)")] public bool roundHoleOnPlace = true;
        [Tooltip("Giữ lớp phủ đen ở bước xoay góc nhìn")] public bool dimDuringLook = true;

        [Header("Bàn tay (tinh chỉnh vị trí/chuyển động)")]
        [Tooltip("Thời gian 1 vòng ∞ (giây)")] public float infinityCycle = 2.4f;
        [Tooltip("Biên độ theo chiều ngang hình ∞ (tỉ lệ nửa bề rộng)")] public float infinityScale = 0.92f;
        [Tooltip("Biên độ kéo joystick, theo tỉ lệ bán kính joystick")] public float joystickRadius = 0.28f;
        [Tooltip("Góc xoay bàn tay khi chạm (úp xuống từ phía trên)")] public float tapRotation = 160f;
        [Tooltip("Độ lệch bàn tay trước khi nhấn (px)")] public Vector2 tapOffset = new Vector2(8f, 30f);
        public float tapCycle = 1.1f;

        [Header("Ngưỡng bắt đầu thao tác (vượt qua là sang bước tiếp)")]
        public float lookStartPixels = 12f;
        public float moveStartInput = 0.2f;

        enum Step { Idle = 0, Select = 1, Place = 2, Look = 3, Move = 4, Done = 5 }
        Step step = Step.Idle;
        bool paused;
        float t, fade;
        float dragStart; int placedStart;
        VirtualJoystick joy;
        RectTransform highlighted;
        bool roundHole;
        RectTransform[] dimPieces; // Top, Bottom, Left, Right, Hole
        static readonly Vector3[] corners = new Vector3[4];

        void Start()
        {
            if (group != null) group.alpha = 0f;
            if (hand != null) hand.gameObject.SetActive(false);
            if (infinity != null) infinity.gameObject.SetActive(false);
            if (joystick != null) joy = joystick.GetComponent<VirtualJoystick>();
            if (infinityLabel != null) infinityLabel.text = hintLook;
            if (dim != null)
            {
                string[] names = { "Top", "Bottom", "Left", "Right", "Hole" };
                dimPieces = new RectTransform[names.Length];
                for (int i = 0; i < names.Length; i++) dimPieces[i] = dim.Find(names[i]) as RectTransform;
                dim.gameObject.SetActive(false);
            }
            // bàn tay luôn vẽ sau cùng (trên lớp phủ) - không dùng Canvas lồng (Luna lỗi sortNestedOverlayCanvases)
            if (hand != null) hand.SetAsLastSibling();
        }

        public void Begin()
        {
            if (!tutorialEnabled) { GoTo(Step.Done); return; }
            GoTo(Step.Select);
        }

        public void SetPaused(bool p) { paused = p; }

        void GoTo(Step s)
        {
            step = s; t = 0f;
            if (cam != null) dragStart = cam.DragAccum;
            if (placer != null) placedStart = placer.PlacedCount;
            bool look = s == Step.Look;
            if (hintLabel != null)
            {
                hintLabel.text = s == Step.Select ? hintSelect : s == Step.Place ? hintPlace : s == Step.Move ? hintMove : "";
                hintLabel.gameObject.SetActive(!look);
            }
            if (infinity != null) infinity.gameObject.SetActive(look);
            if (infinityLabel != null) infinityLabel.text = hintLook;
            if (hand != null) hand.gameObject.SetActive(s != Step.Done && s != Step.Idle);
            if (dim != null) dim.gameObject.SetActive(s != Step.Done && s != Step.Idle && (dimDuringLook || !look));
            Highlight(s == Step.Select ? firstSlot : s == Step.Place ? placeButton : s == Step.Move ? joystick : null);
        }

        void Highlight(RectTransform target)
        {
            highlighted = highlightTarget ? target : null;
            roundHole = roundHoleOnPlace && target != null && target == placeButton;
            LayoutDim();
        }

        // lớp phủ gồm 4 mảnh bao quanh phần tử được chỉ -> chừa 1 lỗ sáng ở giữa
        void LayoutDim()
        {
            if (dim == null || dimPieces == null || dimPieces[0] == null || dimPieces[3] == null) return;
            Rect r = dim.rect;
            float x0 = r.center.x, x1 = r.center.x, y0 = r.center.y, y1 = r.center.y;
            if (highlighted != null && highlighted.gameObject.activeInHierarchy)
            {
                highlighted.GetWorldCorners(corners);
                Vector3 a = dim.InverseTransformPoint(corners[0]);
                Vector3 b = dim.InverseTransformPoint(corners[2]);
                x0 = Mathf.Clamp(Mathf.Min(a.x, b.x) - highlightPadding, r.xMin, r.xMax);
                x1 = Mathf.Clamp(Mathf.Max(a.x, b.x) + highlightPadding, r.xMin, r.xMax);
                y0 = Mathf.Clamp(Mathf.Min(a.y, b.y) - highlightPadding, r.yMin, r.yMax);
                y1 = Mathf.Clamp(Mathf.Max(a.y, b.y) + highlightPadding, r.yMin, r.yMax);
                if (roundHole)
                {
                    // lỗ tròn: ô vuông bao quanh, phần góc do mảnh Hole (sprite lỗ tròn) che
                    float cx = (x0 + x1) * 0.5f, cy = (y0 + y1) * 0.5f, h = Mathf.Max(x1 - x0, y1 - y0) * 0.5f;
                    x0 = cx - h; x1 = cx + h; y0 = cy - h; y1 = cy + h;
                }
            }
            if (dimPieces.Length > 4 && dimPieces[4] != null)
            {
                bool showHole = roundHole && x1 > x0;
                if (dimPieces[4].gameObject.activeSelf != showHole) dimPieces[4].gameObject.SetActive(showHole);
                if (showHole) SetPiece(dimPieces[4], x0, y0, x1, y1);
            }
            SetPiece(dimPieces[0], x0, y1, x1, r.yMax);          // trên
            SetPiece(dimPieces[1], x0, r.yMin, x1, y0);          // dưới
            SetPiece(dimPieces[2], r.xMin, r.yMin, x0, r.yMax);  // trái
            SetPiece(dimPieces[3], x1, r.yMin, r.xMax, r.yMax);  // phải
        }

        static void SetPiece(RectTransform p, float xMin, float yMin, float xMax, float yMax)
        {
            p.anchorMin = p.anchorMax = new Vector2(0.5f, 0.5f);
            p.pivot = Vector2.zero;
            p.sizeDelta = new Vector2(Mathf.Max(0f, xMax - xMin), Mathf.Max(0f, yMax - yMin));
            p.localPosition = new Vector3(xMin, yMin, 0f);
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            bool visible = step != Step.Idle && step != Step.Done && !paused;
            fade = Mathf.MoveTowards(fade, visible ? 1f : 0f, dt * 5f);
            if (group != null) group.alpha = fade;
            if (step == Step.Idle || step == Step.Done || paused) return;

            // vừa bắt đầu thao tác đúng -> sang bước tiếp ngay
            bool started = false;
            if (step == Step.Select) started = hotbar != null && hotbar.SelectedItem != null;
            else if (step == Step.Place) started = placer != null && placer.PlacedCount > placedStart;
            else if (step == Step.Look) started = cam != null && cam.DragAccum - dragStart > lookStartPixels;
            else if (step == Step.Move) started = joy != null && (joy.IsPressed || joy.Value.magnitude > moveStartInput);
            if (started)
            {
                Step next = step + 1;
                if (next == Step.Move && !includeMoveStep) next = Step.Done;
                GoTo(next);
                return;
            }

            t += dt;
            AnimateHand();
            if (dim != null && dim.gameObject.activeSelf) LayoutDim();
        }

        void AnimateHand()
        {
            if (hand == null) return;
            float press;
            if (step == Step.Select) TapAt(firstSlot, out press);
            else if (step == Step.Place) TapAt(placeButton, out press);
            else if (step == Step.Look)
            {
                // bàn tay chạy theo hình ∞ (lemniscate)
                hand.localRotation = Quaternion.identity;
                Vector3 c = infinity != null ? infinity.position : new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
                float a = infinity != null ? infinity.rect.width * 0.5f * infinity.lossyScale.x * infinityScale : 200f;
                float th = (t / Mathf.Max(0.2f, infinityCycle)) * Mathf.PI * 2f;
                float sn = Mathf.Sin(th), cs = Mathf.Cos(th), d = 1f + sn * sn;
                hand.position = c + new Vector3(a * cs / d, a * sn * cs / d * 1.1f, 0f);
                press = 1f;
                SetHandAlpha(1f);
            }
            else // Move: kéo joystick lên rồi vòng tròn
            {
                hand.localRotation = Quaternion.identity;
                Vector3 c = joystick != null ? joystick.position : new Vector3(Screen.width * 0.15f, Screen.height * 0.2f, 0f);
                float r = joystick != null ? joystick.rect.width * joystick.lossyScale.x * joystickRadius : 60f;
                float ang = t * 2.4f;
                hand.position = c + new Vector3(Mathf.Sin(ang) * r * 0.6f, Mathf.Abs(Mathf.Cos(ang * 0.5f)) * r, 0f);
                press = 1f;
                SetHandAlpha(1f);
            }
            float s = 1f - press * 0.12f;
            hand.localScale = new Vector3(s, s, 1f);
        }

        void TapAt(RectTransform target, out float press)
        {
            press = 0f;
            if (target == null) return;
            float cycle = Mathf.Max(0.2f, tapCycle), k = (t % cycle) / cycle;
            press = Mathf.Clamp01(1f - Mathf.Abs(k - 0.45f) / 0.15f);
            // tay úp xuống từ phía trên (hotbar / nút đặt nằm sát mép dưới màn hình)
            hand.localRotation = Quaternion.Euler(0f, 0f, tapRotation);
            Vector3 offset = new Vector3(tapOffset.x, tapOffset.y, 0f) * (1f - press) * hand.lossyScale.y;
            hand.position = target.position + offset;
            SetHandAlpha(1f);
        }

        void SetHandAlpha(float a)
        {
            if (handImage == null) return;
            Color c = handImage.color; c.a = a; handImage.color = c;
        }
    }
}
