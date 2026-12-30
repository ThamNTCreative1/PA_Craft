using UnityEngine;

namespace CherryGame
{
    public enum PlaceShape { Cube = 0, Slab = 1, Door = 2 }

    /// <summary>Định nghĩa 1 vật phẩm trên hotbar. Thay icon / prefab ở đây khi có asset chính thức.</summary>
    [CreateAssetMenu(menuName = "Cherry Game/Item Definition", fileName = "NewItem")]
    public class ItemDefinition : ScriptableObject
    {
        public string displayName = "Item";
        public Sprite icon;
        [Tooltip("Prefab hiển thị khi cầm và khi đặt xuống (khối 1x1, tâm ở giữa)")] public GameObject heldPrefab;

        [Header("Tư thế cầm (local trong socket tay phải)")]
        public Vector3 heldPosition = new Vector3(0f, -0.06f, 0.12f);
        public Vector3 heldEuler = new Vector3(0f, 45f, 0f);
        public float heldScale = 0.3f;

        [Header("Đặt xuống")]
        public bool placeable = true;
        public PlaceShape shape = PlaceShape.Cube;
        [Tooltip("Âm thanh khi đặt (để trống = âm mặc định)")] public AudioClip placeSound;
    }
}
