using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Full-screen touch layer of the gameplay HUD: drag = look around (player cannot move),
/// a short tap = shoot at the tapped point.
/// </summary>
public sealed class CFZAAimInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private CFZAPlayable playable;
    [SerializeField] private float tapThreshold = 28f;
    private float travelled;

    public void SetPlayable(CFZAPlayable value) { playable = value; }

    public void OnPointerDown(PointerEventData eventData) { travelled = 0f; }

    public void OnDrag(PointerEventData eventData)
    {
        travelled += eventData.delta.magnitude;
        playable.Look(eventData.delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (travelled < tapThreshold) playable.FireAtScreenPoint(eventData.position);
    }
}
