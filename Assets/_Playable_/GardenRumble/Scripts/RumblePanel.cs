using UnityEngine;
using UnityEngine.UI;

namespace GardenRumble
{
    /// <summary>One hand-laid-out picker (portrait or landscape): two tabs and their slots.</summary>
    public sealed class RumblePanel : MonoBehaviour
    {
        [SerializeField] private RectTransform area;
        [SerializeField] private Image unitTab;
        [SerializeField] private Image gunTab;
        [SerializeField] private GameObject unitPage;
        [SerializeField] private GameObject gunPage;
        [SerializeField] private Image[] unitSlots;
        [SerializeField] private Image[] gunSlots;
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite selectedSprite;

        public RectTransform Area { get { return area; } }
        public RectTransform GunTab { get { return gunTab.rectTransform; } }

        public RectTransform Slot(bool guns, int index)
        {
            return (guns ? gunSlots : unitSlots)[index].rectTransform;
        }

        public void Show(bool guns, int unit, int gun)
        {
            unitPage.SetActive(!guns);
            gunPage.SetActive(guns);
            unitTab.sprite = guns ? normalSprite : selectedSprite;
            gunTab.sprite = guns ? selectedSprite : normalSprite;
            for (int i = 0; i < unitSlots.Length; i++) unitSlots[i].sprite = i == unit ? selectedSprite : normalSprite;
            for (int i = 0; i < gunSlots.Length; i++) gunSlots[i].sprite = i == gun ? selectedSprite : normalSprite;
        }

        public static bool Contains(RectTransform r, Vector2 screen)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(r, screen, null);
        }

        public bool HitUnitTab(Vector2 p) { return Contains(unitTab.rectTransform, p); }
        public bool HitGunTab(Vector2 p) { return Contains(gunTab.rectTransform, p); }

        public int HitSlot(bool guns, Vector2 p)
        {
            Image[] slots = guns ? gunSlots : unitSlots;
            for (int i = 0; i < slots.Length; i++)
                if (Contains(slots[i].rectTransform, p)) return i;
            return -1;
        }
    }
}
