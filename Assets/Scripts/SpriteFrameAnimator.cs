using UnityEngine;
using UnityEngine.UI;

// Plays a looping sprite sequence on a UI Image (Luna-safe, no Animator, no allocation).
public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] Image target;
    [SerializeField] Sprite[] frames;
    [Tooltip("Seconds per frame. Empty or shorter than frames -> uses defaultDuration.")]
    [SerializeField] float[] durations;
    [SerializeField] float defaultDuration = 0.1f;

    int index;
    float timer;

    void Awake()
    {
        if (target == null) target = GetComponent<Image>();
        if (target != null && frames != null && frames.Length > 0) target.sprite = frames[0];
    }

    void Update()
    {
        if (target == null || frames == null || frames.Length < 2) return;
        float dt = Time.deltaTime;
        if (dt > 0.1f) dt = 0.1f;
        timer += dt;
        float d = Duration(index);
        while (timer >= d)
        {
            timer -= d;
            index++;
            if (index >= frames.Length) index = 0;
            target.sprite = frames[index];
            d = Duration(index);
        }
    }

    float Duration(int i)
    {
        float d = (durations != null && i < durations.Length) ? durations[i] : defaultDuration;
        return d > 0.01f ? d : 0.01f;
    }
}
