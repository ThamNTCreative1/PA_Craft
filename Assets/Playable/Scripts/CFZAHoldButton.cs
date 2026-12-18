using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Press-and-hold button (FIRE). Fires OnPressed on touch down; Held stays true while touched.</summary>
public sealed class CFZAHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public System.Action OnPressed;
    private bool held;
    private Vector3 baseScale = Vector3.one;

    public bool Held { get { return held; } }

    private void Awake() { baseScale = transform.localScale; }

    public void OnPointerDown(PointerEventData eventData)
    {
        held = true;
        transform.localScale = baseScale * 0.9f;
        if (OnPressed != null) OnPressed();
    }

    public void OnPointerUp(PointerEventData eventData) { Release(); }
    public void OnPointerExit(PointerEventData eventData) { Release(); }

    private void OnDisable() { Release(); }

    private void Release()
    {
        held = false;
        transform.localScale = baseScale;
    }
}
