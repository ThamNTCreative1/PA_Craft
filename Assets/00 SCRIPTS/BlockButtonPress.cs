using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BlockButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform visual;
    [SerializeField] private Image[] blockIcons;
    private Vector3 restScale;
    private int pointerId;
    private bool held;
    public event System.Action<bool> HoldChanged;

    public Sprite PickBlockSprite()
    {
        return blockIcons[Random.Range(0, blockIcons.Length)].sprite;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (held || eventData.button != PointerEventData.InputButton.Left) return;
        held = true;
        pointerId = eventData.pointerId;
        restScale = visual.localScale;
        visual.localScale = restScale * 0.90f;
        if (HoldChanged != null) HoldChanged(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == pointerId) Release();
    }

    private void OnDisable()
    {
        Release();
    }

    private void Release()
    {
        if (!held) return;
        visual.localScale = restScale;
        held = false;
        if (HoldChanged != null) HoldChanged(false);
    }
}
