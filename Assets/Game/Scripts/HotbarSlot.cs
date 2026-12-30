using UnityEngine;
using UnityEngine.EventSystems;

namespace CherryGame
{
    public class HotbarSlot : MonoBehaviour, IPointerDownHandler
    {
        public Hotbar hotbar;
        public int index;
        public void OnPointerDown(PointerEventData e) { if (hotbar) hotbar.Select(index); }
    }
}
