using UnityEngine;
using UnityEngine.UI;

namespace GardenRumble
{
    /// <summary>One hand-laid-out role screen (portrait or landscape): plant slots, ghoul slots, SELECT.</summary>
    public sealed class DuelPicker : MonoBehaviour
    {
        [SerializeField] private Image[] plantSlots;
        [SerializeField] private Image[] ghoulSlots;
        [SerializeField] private RectTransform selectButton;
        [Tooltip("Free area in which the two chosen fighters are shown")]
        [SerializeField] private RectTransform stage;
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite selectedSprite;

        public RectTransform Stage { get { return stage; } }
        public RectTransform SelectButton { get { return selectButton; } }
        public RectTransform PlantSlot(int index) { return plantSlots[index].rectTransform; }
        public RectTransform GhoulSlot(int index) { return ghoulSlots[index].rectTransform; }

        public void Show(int plant, int ghoul)
        {
            for (int i = 0; i < plantSlots.Length; i++) plantSlots[i].sprite = i == plant ? selectedSprite : normalSprite;
            for (int i = 0; i < ghoulSlots.Length; i++) ghoulSlots[i].sprite = i == ghoul ? selectedSprite : normalSprite;
        }

        public int HitPlant(Vector2 p) { return Hit(plantSlots, p); }
        public int HitGhoul(Vector2 p) { return Hit(ghoulSlots, p); }
        public bool HitSelect(Vector2 p) { return RumblePanel.Contains(selectButton, p); }

        private static int Hit(Image[] slots, Vector2 p)
        {
            for (int i = 0; i < slots.Length; i++)
                if (RumblePanel.Contains(slots[i].rectTransform, p)) return i;
            return -1;
        }
    }
}
