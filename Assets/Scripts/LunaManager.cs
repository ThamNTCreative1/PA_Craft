using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class LunaManager : MonoBehaviour
{
    public static LunaManager ins;
    [LunaPlaygroundField("Time")]           public int timeEndCreative=30;
    [LunaPlaygroundAsset("Video")]          public VideoClip videoClip;
    [LunaPlaygroundField("Video Volume")]           public float videoVolume;
    
    [LunaPlaygroundAsset("Music Clip")]          public AudioClip musicClip;
   
    [LunaPlaygroundField("Music Volume")]           public float musicVolume;
    [LunaPlaygroundAsset("Texture 1")] public Texture2D texture1;
    [LunaPlaygroundField("Color Texture 1")]          public Color colorTexture1;
    [LunaPlaygroundAsset("Texture 2")]          public Texture2D texture2;
    [LunaPlaygroundField("Color Texture 2")]          public Color colorTexture2;
    public RawImage image1, image2;
    [LunaPlaygroundField("Time Show Select Weapon")]     public float timeShowSelectWeapon=2f;

    public bool isCretivePause;
    public Button[] lstBtnInstall;
    public GameObject EndCard;

    [SerializeField] private Button _endCardButton;
    private bool _ended;
    public VideoPlayer video;
    public AudioSource musicSource;
    private void Awake()
    {
        ins = this;
    }

    private void Start()
    {
        Luna.Unity.LifeCycle.OnPause += PauseGameplay;
        Luna.Unity.LifeCycle.OnResume += ResumeGameplay;
        _endCardButton.gameObject.SetActive(false);
        _endCardButton.onClick.AddListener(OnClickEndCard);
        video.clip = videoClip;
        //video.audioOutputMode = VideoAudioOutputMode.Direct;
        video.EnableAudioTrack(0, true);
        video.SetDirectAudioVolume(0, videoVolume);
        
        musicSource.clip = musicClip;
        musicSource.volume = musicVolume;
        musicSource.Play();
        image1.texture = texture1;
        image2.texture = texture2;
        image1.color = colorTexture1;
        image2.color = colorTexture2;
    }
    
    private void OnDestroy()
    {
        Luna.Unity.LifeCycle.OnPause -= PauseGameplay;
        Luna.Unity.LifeCycle.OnResume -= ResumeGameplay;
        if (_endCardButton != null) _endCardButton.onClick.RemoveListener(OnClickEndCard);
        if (ins == this) ins = null;
    }

    public void PauseGameplay()
    {
        Debug.Log("Pause game");
        Time.timeScale = 0;
    }

    public void ResumeGameplay()
    {
        Debug.Log("Load game");
        Time.timeScale = 1;
    }

    public void ShowEndCard()
    {
        if (_ended) return;
        _ended = true;
        isCretivePause = true;
        _endCardButton.interactable = false;
        _endCardButton.gameObject.SetActive(true);
        Luna.Unity.LifeCycle.GameEnded();
    }

    private void LateUpdate()
    {
        // Let the EventSystem finish the selection or held touch before enabling the CTA.
        if (_ended && !_endCardButton.interactable && Input.touchCount == 0 && !Input.GetMouseButton(0))
            _endCardButton.interactable = true;
    }

    private void OnClickEndCard()
    {
        if (!_ended || !_endCardButton.interactable) return;
        Luna.Unity.Playable.InstallFullGame();
    }
}
