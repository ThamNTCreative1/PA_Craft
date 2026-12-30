using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CherryGame
{
    /// <summary>Nút "Đặt khối": hiện icon vật phẩm đang cầm, mờ đi khi không có ô hợp lệ.</summary>
    public class PlaceButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public BlockPlacer placer;
        public Hotbar hotbar;
        public Image icon;
        public Image background;
        public float pressScale = 0.88f;

        RectTransform rt;
        float scale = 1f, targetScale = 1f;

        void Start()
        {
            rt = (RectTransform)transform;
            if (hotbar != null)
            {
                hotbar.OnSelected += OnItemChanged;
                OnItemChanged(hotbar.SelectedItem);
            }
        }

        void OnDestroy() { if (hotbar != null) hotbar.OnSelected -= OnItemChanged; }

        void OnItemChanged(ItemDefinition it)
        {
            if (icon == null) return;
            bool show = it != null && it.placeable && it.icon != null;
            icon.enabled = show;
            if (show) icon.sprite = it.icon;
        }

        public void OnPointerDown(PointerEventData e)
        {
            targetScale = pressScale;
            if (placer != null) placer.TryPlace();
        }

        public void OnPointerUp(PointerEventData e) { targetScale = 1f; }

        void Update()
        {
            scale = Mathf.Lerp(scale, targetScale, 1f - Mathf.Exp(-20f * Time.deltaTime));
            if (rt != null) rt.localScale = new Vector3(scale, scale, 1f);
            if (background != null && placer != null)
            {
                Color c = background.color;
                c.a = placer.HasTarget ? 1f : 0.45f;
                background.color = c;
            }
        }
    }
}
