using System;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.Shooter
{
    /// <summary>
    /// Ô hotbar dùng lại từ UI cũ: chỉ đổi icon + bật/tắt "Chose". Bấm vào thì báo ShooterController đổi súng.
    /// </summary>
    public class WeaponHotbarSlot : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _selectedIndicator;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private int _highlightSortingOrder = 3;

        private Action<WeaponHotbarSlot> _onClick;

        public RectTransform ButtonRect => _button != null ? (RectTransform)_button.transform : (RectTransform)transform;

        public void Init(Sprite icon, Action<WeaponHotbarSlot> onClick)
        {
            _onClick = onClick;

            if (_icon != null && icon != null)
            {
                _icon.sprite = icon;
                _icon.preserveAspect = true;
            }

            if (_button != null)
            {
                _button.onClick.RemoveListener(HandleClick);
                _button.onClick.AddListener(HandleClick);
            }

            SetHighlighted(false);
        }

        private void HandleClick()
        {
            _onClick?.Invoke(this);
        }

        public void SetSelected(bool selected)
        {
            if (_selectedIndicator != null && _selectedIndicator.activeSelf != selected)
            {
                _selectedIndicator.SetActive(selected);
            }
        }

        /// <summary>Nổi ô hotbar lên trên màn blur lúc tutorial.</summary>
        public void SetHighlighted(bool active)
        {
            if (_canvas == null)
            {
                _canvas = GetComponent<Canvas>();
            }

            if (_canvas == null)
            {
                return;
            }

            _canvas.overrideSorting = active;
            _canvas.sortingOrder = active ? _highlightSortingOrder : 0;
        }
    }
}
