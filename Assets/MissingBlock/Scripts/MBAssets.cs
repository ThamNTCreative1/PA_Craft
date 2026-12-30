using UnityEngine;

namespace MissingBlock
{
    /// All sprites/sounds the playable UI needs, so scripts can build UI at runtime.
    [CreateAssetMenu(menuName = "MissingBlock/Assets")]
    public class MBAssets : ScriptableObject
    {
        [Header("Minecraft UI")]
        public Sprite panel;       // 9-sliced inventory panel
        public Sprite slot;        // 18x18 inventory slot
        public Sprite hotbar;      // 182x22 hotbar
        public Sprite selector;    // 24x24 selected-slot frame
        public Sprite hand;        // tutorial pointer
        public Sprite arrow;       // ground/world arrow
        public Sprite close;       // X button on the chest panel
        public Sprite crosshair;   // "+" in the middle of the screen

        [Header("Survival HUD")]
        public Sprite heart, heartEmpty, food, armor, armorEmpty;
        public Sprite xpBackground, xpFill;
        public Sprite joystickFrame;
        public Sprite joystickHandle;

        [Header("Items")]
        public Sprite missingBlockIcon;   // the block found in the last chest
        public Sprite[] hotbarItems;      // 8 filler items shown in the hotbar

        [Header("Audio")]
        public AudioClip music;
        public AudioClip chestOpen;
        public AudioClip chestClose;
        public AudioClip pop;
        public AudioClip step;

        public Font font;

        /// Minecraft draws UI at 1 px = PixelScale canvas units.
        public const float PixelScale = 4f;
    }
}
