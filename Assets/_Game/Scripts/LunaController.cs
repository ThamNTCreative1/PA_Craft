using UnityEngine;

// Luna Playground settings, all in the "Default" section.
// - BGM: replace the background music (asset swap in Playground).
// - Choose card goes to store: tapping a role card opens the store immediately.
public class LunaController : MonoBehaviour
{
    [LunaPlaygroundAsset("BGM", 0, "Default")]
    public AudioClip bgm;

    [LunaPlaygroundField("Choose card goes to store", 1, "Default")]
    public bool chooseCardToStore = false;

    [SerializeField] AudioSource bgmSource;

    void Awake()
    {
        // runs before PickSideGame.Start, which starts the BGM
        if (bgmSource != null && bgm != null) bgmSource.clip = bgm;
    }
}
