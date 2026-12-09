using UnityEngine;

// Re-applies the portrait/landscape layout when the canvas size changes.
public class LayoutWatcher : MonoBehaviour
{
    [SerializeField] PickSideGame game;

    void OnRectTransformDimensionsChange()
    {
        if (game != null && game.isActiveAndEnabled) game.ApplyLayout();
    }
}
