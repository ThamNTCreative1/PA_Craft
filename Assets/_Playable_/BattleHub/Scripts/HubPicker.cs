using UnityEngine;
using UnityEngine.UI;

namespace BattleHub
{
    [System.Serializable]
    public sealed class HubPage
    {
        public GameObject root;
        public RectTransform[] slots;
    }

    /// <summary>Bottom bar: four tabs, one page of slots per tab, yellow frame on the chosen slot.</summary>
    public sealed class HubPicker : MonoBehaviour
    {
        [SerializeField] private Image[] tabs;
        [SerializeField] private HubPage[] pages;
        [SerializeField] private RectTransform frame;
        [SerializeField] private Sprite tabNormal;
        [SerializeField] private Sprite tabSelected;

        private RectTransform _shaken;
        private Vector2 _shakenHome;
        private float _shake;

        public RectTransform Tab(int i) { return tabs[i].rectTransform; }
        public RectTransform Slot(int page, int i) { return pages[page].slots[i]; }

        public void Open(int page)
        {
            for (int i = 0; i < tabs.Length; i++) tabs[i].sprite = i == page ? tabSelected : tabNormal;
            for (int i = 0; i < pages.Length; i++) pages[i].root.SetActive(i == page);
            frame.gameObject.SetActive(false);
        }

        public void Select(int page, int i)
        {
            frame.SetParent(pages[page].slots[i], false);
            frame.gameObject.SetActive(true);
        }

        public static bool Contains(RectTransform r, Vector2 screen)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(r, screen, null);
        }

        /// <summary>Tab or slot of the open page under the finger, null if none.</summary>
        public RectTransform Hit(int page, Vector2 p)
        {
            for (int i = 0; i < tabs.Length; i++)
                if (Contains(tabs[i].rectTransform, p)) return tabs[i].rectTransform;
            RectTransform[] slots = pages[page].slots;
            for (int i = 0; i < slots.Length; i++)
                if (Contains(slots[i], p)) return slots[i];
            return null;
        }

        /// <summary>Short "not this one" shake.</summary>
        public void Refuse(RectTransform r)
        {
            if (_shaken != null) _shaken.anchoredPosition = _shakenHome;
            _shaken = r;
            _shakenHome = r.anchoredPosition;
            _shake = 0.25f;
        }

        private void Update()
        {
            if (_shaken == null) return;
            _shake -= Time.deltaTime;
            float s = _shake > 0f ? Mathf.Sin(_shake * 70f) * 8f * _shake / 0.25f : 0f;
            _shaken.anchoredPosition = _shakenHome + new Vector2(s, 0f);
            if (_shake <= 0f) _shaken = null;
        }
    }
}
