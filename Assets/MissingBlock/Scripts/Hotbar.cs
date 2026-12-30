using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Minecraft HUD hotbar at the bottom of the screen: 9 slots, one of them empty (the missing block).
    /// Built once into the scene (GameFlow ▸ "Build UI in scene"), then editable in the Inspector.
    public class Hotbar : MonoBehaviour
    {
        public MBAssets assets;
        public int emptySlot = 4;
        public float bottomMargin = 40f;

        [Header("Scene refs (filled by Build UI)")]
        public RectTransform root;
        public RectTransform[] slots = new RectTransform[9];
        public Image[] icons = new Image[9];
        public Image selector;
        public RectTransform statusRoot;
        public Image xpFill;
        public Text levelText;

        [Header("Survival HUD values")]
        public int hearts = 10;          // full hearts (of 10)
        public int food = 10;            // full drumsticks (of 10)
        public int armorPoints = 8;      // full chestplates (of 10), 0 = hide armor row
        [Range(0, 1)] public float xp = 0.6f;
        public int level = 23;

        public RectTransform EmptySlotRect => slots[emptySlot];

        public void Build(Transform canvas)
        {
            float W = UIKit.Px(182), H = UIKit.Px(22);
            var bg = UIKit.Image("Hotbar", canvas, assets.hotbar, new Vector2(W, H), new Vector2(0, bottomMargin), new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            root = bg.rectTransform;
            slots = new RectTransform[9]; icons = new Image[9];
            int f = 0;
            for (int i = 0; i < 9; i++)
            {
                float x = -W / 2 + UIKit.Px(1 + i * 20 + 10);
                slots[i] = UIKit.Rect("Slot" + i, root, new Vector2(UIKit.Px(16), UIKit.Px(16)), new Vector2(x, 0));
                var img = UIKit.Image("Icon", slots[i], null, new Vector2(UIKit.Px(16), UIKit.Px(16)), Vector2.zero);
                icons[i] = img;
                if (i == emptySlot || assets.hotbarItems == null || assets.hotbarItems.Length == 0) { img.enabled = false; continue; }
                img.sprite = assets.hotbarItems[f % assets.hotbarItems.Length]; f++;
            }
            selector = UIKit.Image("Selector", root, assets.selector, new Vector2(UIKit.Px(24), UIKit.Px(24)), new Vector2(slots[emptySlot].anchoredPosition.x, 0));
            BuildStatus();
        }

        /// Hearts, food, armor and XP bar above the hotbar (Minecraft survival HUD).
        public void BuildStatus()
        {
            if (statusRoot) DestroyImmediate(statusRoot.gameObject);
            float W = UIKit.Px(182);
            statusRoot = UIKit.Rect("Status", root, new Vector2(W, UIKit.Px(30)), Vector2.zero, new Vector2(0.5f, 1), new Vector2(0.5f, 0));
            Vector2 icon = new Vector2(UIKit.Px(9), UIKit.Px(9));
            Vector2 TL = new Vector2(0, 0), TR = new Vector2(1, 0);

            // XP bar
            var bg = UIKit.Image("XpBar", statusRoot, assets.xpBackground, new Vector2(W, UIKit.Px(5)), new Vector2(0, UIKit.Px(1)), TL, TL);
            bg.preserveAspect = false;
            xpFill = UIKit.Image("Fill", bg.transform, assets.xpFill, new Vector2(UIKit.Px(180), UIKit.Px(3)), new Vector2(UIKit.Px(1), 0), new Vector2(0, 0.5f), new Vector2(0, 0.5f));
            xpFill.preserveAspect = false; xpFill.type = Image.Type.Filled; xpFill.fillMethod = Image.FillMethod.Horizontal; xpFill.fillAmount = xp;
            levelText = UIKit.ShadowText("Level", statusRoot, level.ToString(), assets.font, (int)UIKit.Px(9), new Color(0.5f, 1f, 0.13f), new Vector2(UIKit.Px(40), UIKit.Px(10)), new Vector2(0, UIKit.Px(3)), TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), 3f);

            float row1 = UIKit.Px(9), row2 = UIKit.Px(19);
            var heartsRow = UIKit.Rect("Hearts", statusRoot, new Vector2(UIKit.Px(81), icon.y), new Vector2(0, row1), TL, TL);
            for (int i = 0; i < 10; i++) UIKit.Image("Heart" + i, heartsRow, i < hearts ? assets.heart : assets.heartEmpty, icon, new Vector2(UIKit.Px(i * 8), 0), TL, TL);
            var foodRow = UIKit.Rect("Food", statusRoot, new Vector2(UIKit.Px(81), icon.y), new Vector2(0, row1), TR, TR);
            for (int i = 0; i < 10; i++) UIKit.Image("Food" + i, foodRow, i < food ? assets.food : assets.heartEmpty, icon, new Vector2(-UIKit.Px(i * 8), 0), TR, TR);
            if (armorPoints > 0)
            {
                var armorRow = UIKit.Rect("Armor", statusRoot, new Vector2(UIKit.Px(81), icon.y), new Vector2(0, row2), TL, TL);
                for (int i = 0; i < 10; i++) UIKit.Image("Armor" + i, armorRow, i < armorPoints ? assets.armor : assets.armorEmpty, icon, new Vector2(UIKit.Px(i * 8), 0), TL, TL);
            }
        }

        /// Put the collected block into the empty slot with a pop.
        public void FillEmptySlot(Sprite sprite)
        {
            var img = icons[emptySlot];
            img.sprite = sprite; img.enabled = true;
            StartCoroutine(Tween.Punch(img.transform, 0.5f, 0.4f));
            StartCoroutine(Tween.Punch(selector.transform, 0.3f, 0.4f));
        }

        public IEnumerator PulseEmptySlot(float seconds)
        {
            float t = 0; var b = selector.transform.localScale;
            while (t < seconds) { t += Time.deltaTime; selector.transform.localScale = b * (1f + 0.08f * Mathf.Sin(t * 8f)); yield return null; }
            selector.transform.localScale = b;
        }
    }
}
