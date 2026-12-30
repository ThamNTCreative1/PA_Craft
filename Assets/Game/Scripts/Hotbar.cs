using UnityEngine;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>Hotbar 9 ô kiểu Minecraft. Chạm/bấm vào ô để chọn (trong editor: thêm phím 1–9 và lăn chuột).</summary>
    public class Hotbar : MonoBehaviour
    {
        public ItemDefinition[] items = new ItemDefinition[9];
        public RectTransform[] slots = new RectTransform[9];
        public Image[] icons = new Image[9];
        public RectTransform selector;
        public BlockCharacter character;
        public Text itemNameLabel;
        [Tooltip("-1 = bắt đầu tay không")] public int selected = -1;
        public float labelDuration = 2f;

        [Header("Bố cục ô (chuột phải component > Xếp lại ô)")]
        public float slotSize = 100f;
        public float slotSpacing = 100f;
        public float iconSize = 78f;
        public float selectorSize = 120f;

        /// <summary>Gọi mỗi khi đổi vật phẩm đang cầm.</summary>
        public System.Action<ItemDefinition> OnSelected;

        float labelTimer;
        CanvasRenderer labelRenderer;

        public ItemDefinition SelectedItem
        {
            get { return selected >= 0 && selected < items.Length ? items[selected] : null; }
        }

#if !UNITY_LUNA
        static readonly KeyCode[] NumberKeys =
        {
            KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5,
            KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9
        };
#endif

        /// <summary>Xếp các ô thẳng hàng, căn giữa theo slotSpacing (chỉ chạy khi gọi từ menu, không ép lúc chơi).</summary>
        [ContextMenu("Xếp lại ô")]
        public void Relayout()
        {
            int n = slots.Length;
            float start = -(n - 1) * slotSpacing * 0.5f;
            for (int i = 0; i < n; i++)
            {
                if (slots[i] == null) continue;
                slots[i].anchoredPosition = new Vector2(start + i * slotSpacing, 0f);
                slots[i].sizeDelta = new Vector2(slotSize, slotSize);
                if (i < icons.Length && icons[i] != null) icons[i].rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
            }
            if (selector != null)
            {
                selector.sizeDelta = new Vector2(selectorSize, selectorSize);
                if (n > 0 && slots[0] != null) selector.anchoredPosition = slots[Mathf.Clamp(selected, 0, n - 1)].anchoredPosition;
            }
        }

        void Start()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;
                HotbarSlot s = slots[i].GetComponent<HotbarSlot>();
                if (s == null) s = slots[i].gameObject.AddComponent<HotbarSlot>();
                s.hotbar = this;
                s.index = i;
            }
            if (itemNameLabel != null) labelRenderer = itemNameLabel.canvasRenderer;
            Refresh();
            if (selected < 0) Deselect(); else Select(selected);
        }

        public void Refresh()
        {
            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i] == null) continue;
                ItemDefinition it = i < items.Length ? items[i] : null;
                bool has = it != null && it.icon != null;
                icons[i].sprite = has ? it.icon : null;
                icons[i].enabled = has;
            }
        }

        /// <summary>Bỏ chọn: tay không, ẩn khung chọn.</summary>
        public void Deselect()
        {
            selected = -1;
            if (selector != null) selector.gameObject.SetActive(false);
            if (character != null) character.SetHeldItem(null);
            if (OnSelected != null) OnSelected(null);
        }

        public void Select(int index)
        {
            int n = slots.Length;
            if (n == 0) return;
            bool changed = selected != ((index % n) + n) % n;
            selected = ((index % n) + n) % n;
            if (selector != null && !selector.gameObject.activeSelf) selector.gameObject.SetActive(true);
            if (changed && GameAudio.Instance != null) GameAudio.Instance.PlayClick();
            if (selector != null && slots[selected] != null) selector.anchoredPosition = slots[selected].anchoredPosition;
            ItemDefinition it = SelectedItem;
            if (character != null) character.SetHeldItem(it);
            if (itemNameLabel != null)
            {
                itemNameLabel.text = it != null ? it.displayName : "";
                labelTimer = labelDuration;
                if (labelRenderer != null) labelRenderer.SetAlpha(1f);
            }
            if (OnSelected != null) OnSelected(it);
        }

        void Update()
        {
#if !UNITY_LUNA
            for (int i = 0; i < NumberKeys.Length; i++)
                if (Input.GetKeyDown(NumberKeys[i])) Select(i);
            float wheel = Input.mouseScrollDelta.y;
            if (wheel > 0.5f) Select(selected - 1);
            else if (wheel < -0.5f) Select(selected + 1);
#endif
            if (labelTimer > 0f && labelRenderer != null)
            {
                labelTimer -= Time.deltaTime;
                labelRenderer.SetAlpha(Mathf.Clamp01(labelTimer / 0.5f));
            }
        }
    }
}
