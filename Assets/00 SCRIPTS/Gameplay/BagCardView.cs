using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Saeeh
{
    public sealed class BagCardView : MonoBehaviour
    {
        [SerializeField] internal Image icon;
        [SerializeField] internal TMP_Text itemName, weight;
        [SerializeField] internal Button button;
        [SerializeField] internal EventTrigger dragEvents;
    }
}
