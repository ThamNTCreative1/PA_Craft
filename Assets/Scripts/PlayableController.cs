using UnityEngine;
using UnityEngine.UI;

// Any tap on screen -> CTA (full-screen transparent button on top).
// Idle animations: highlighted block pulse, tutorial hand tap, Play Now pulse.
public class PlayableController : MonoBehaviour
{
    [SerializeField] Button ctaButton;
    [SerializeField] RectTransform highlightCell;
    [SerializeField] RectTransform hand;
    [SerializeField] RectTransform playNow;

    [LunaPlaygroundField("Show tutorial hand", 3, "Default")]
    public bool showHand = true;

    Vector2 handBase;
    bool ended;

    void Start()
    {
        Luna.Unity.LifeCycle.GameStarted();
        if (ctaButton != null) ctaButton.onClick.AddListener(OnCta);
        if (hand != null)
        {
            handBase = hand.anchoredPosition;
            hand.gameObject.SetActive(showHand);
        }
    }

    void Update()
    {
        float t = Time.time;
        float k = (Mathf.Sin(t * 6f) + 1f) * 0.5f;
        if (highlightCell != null)
        {
            float s = 1f + 0.08f * k;
            highlightCell.localScale = new Vector3(s, s, 1f);
        }
        if (hand != null)
        {
            hand.anchoredPosition = handBase + new Vector2(14f, -14f) * k;
        }
        if (playNow != null)
        {
            float p = 1f + 0.05f * Mathf.Sin(t * 4f);
            playNow.localScale = new Vector3(p, p, 1f);
        }
    }

    public void OnCta()
    {
        Debug.Log("[Playable] CTA -> InstallFullGame");
        EndGame();
        Luna.Unity.Playable.InstallFullGame();
    }

    public void EndGame()
    {
        if (ended) return;
        ended = true;
        Luna.Unity.LifeCycle.GameEnded();
    }
}
