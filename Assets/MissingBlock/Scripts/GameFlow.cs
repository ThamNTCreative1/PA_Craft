using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MissingBlock
{
    /// Playable flow: walk to chests → open 2 empty ones → the 3rd one has the block → collect → CTA (Luna).
    public class GameFlow : MonoBehaviour
    {
        [Header("Refs")]
        public MBAssets assets;
        public PlayerController player;
        public Chest[] chests;

        [Header("Rules")]
        [Tooltip("Used only when there is no LunaController in the scene.")]
        public float timeLimit = 20f;
        public LunaController luna;
        public int chestsToOpen = 3;
        public string topText = "POV: you're missing one block";
        public float celebrateDelay = 0.9f;
        [Tooltip("How long an empty chest stays open before closing again.")]
        public float emptyOpenTime = 0.8f;
        [Tooltip("Tutorial shows \"Drag to move\" until the player is this close to the first chest, then \"Tap to open\".")]
        public float tutorialTapDistance = 4.5f;

        [Header("Effects")]
        public MBTreasureFX fx;

        [Header("Audio")]
        public AudioSource sfx;

        [Header("Scene UI (filled by Build UI in scene — edit freely afterwards)")]
        public Canvas canvas;
        public Hotbar hotbar;
        public TutorialGuide tutorial;
        public MBJoystick joystick;
        public MBInput input;
        public RectTransform endOverlay;
        public Button endButton;

        int opened;
        float elapsed;
        bool ended, busy, ctaSent, treasureFound, waitingCollect, lookedAround, walked;

        void Awake()
        {
            if (canvas == null) BuildUI();   // fallback: UI not baked into the scene yet
            if (EventSystem.current == null && FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            endOverlay.gameObject.SetActive(false);
            endButton.onClick.AddListener(SendCTA);
            input.joystick = joystick;
            if (fx == null) fx = FindObjectOfType<MBTreasureFX>();
            player.joystick = joystick; player.input = input;
            player.OnChestTapped += OnChestTapped;
        }

        void Start()
        {
            if (luna) timeLimit = luna.timeLimit;
            AudioClip bgm = luna ? luna.bgm : assets.music;
            bool musicOn = luna ? luna.musicEnabled : true;
            if (bgm && musicOn)
            {
                var m = gameObject.AddComponent<AudioSource>();
                m.clip = bgm; m.loop = true; m.playOnAwake = false;
                m.volume = luna ? luna.musicVolume : 0.5f;
                m.Play();
            }
            input.OnFirstLook += () => lookedAround = true;
            UpdateTutorialPhase();
            input.OnTap += OnScreenTap;
            Luna.Unity.LifeCycle.GameStarted();
        }

        /// Creates the whole HUD as real objects in the scene so it can be edited in the Editor.
        /// Running it again deletes the old Canvas and rebuilds from scratch.
        [ContextMenu("Build UI in scene")]
        public void BuildUI()
        {
            if (canvas != null) DestroyImmediate(canvas.gameObject);
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var cgo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = cgo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = cgo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0f;
            var layout = cgo.AddComponent<AdaptiveLayout>(); layout.cam = player.cam;
            var root = canvas.transform;

            // joystick (bottom-left). Touches are read by MBInput, not by the EventSystem.
            var joyImg = UIKit.Image("Joystick", root, assets.joystickFrame, new Vector2(300, 300), new Vector2(240, 470), new Vector2(0, 0), new Vector2(0.5f, 0.5f));
            var knob = UIKit.Image("Knob", joyImg.transform, assets.joystickHandle, new Vector2(130, 130), Vector2.zero);
            joystick = joyImg.gameObject.AddComponent<MBJoystick>(); joystick.knob = knob.rectTransform;
            input = cgo.AddComponent<MBInput>(); input.joystick = joystick;

            // top text
            UIKit.ShadowText("TopText", root, topText, assets.font, 42, Color.white, new Vector2(1040, 200), new Vector2(0, -150), TextAnchor.MiddleCenter, new Vector2(0.5f, 1), new Vector2(0.5f, 1));

            hotbar = cgo.AddComponent<Hotbar>(); hotbar.assets = assets; hotbar.Build(root);
            tutorial = cgo.AddComponent<TutorialGuide>(); tutorial.assets = assets; tutorial.cam = player.cam; tutorial.joystick = joystick; tutorial.Build(root);

            // crosshair in the middle of the screen
            var ch = UIKit.Image("Crosshair", root, assets.crosshair, new Vector2(64, 64), Vector2.zero);
            ch.transform.SetSiblingIndex(2);

            // CTA: invisible full-screen button shown when time is up or the block was collected
            endOverlay = UIKit.Stretch("CtaButton", root);
            var eo = endOverlay.gameObject.AddComponent<Image>(); eo.color = new Color(0, 0, 0, 0f); eo.raycastTarget = true;
            endButton = endOverlay.gameObject.AddComponent<Button>(); endButton.transition = Selectable.Transition.None;
            endOverlay.gameObject.SetActive(false);
        }

        void Update()
        {
            if (ended) return;
            elapsed += Time.deltaTime;
            if (elapsed >= timeLimit && !treasureFound) EndGame();
        }

        Chest NearestUnopened()
        {
            Chest best = null; float bd = float.MaxValue;
            foreach (var c in chests) { if (c.WasOpened) continue; float d = Vector3.Distance(player.transform.position, c.transform.position); if (d < bd) { bd = d; best = c; } }
            return best;
        }

        /// First-chest tutorial: 1) drag to look around (figure 8)  2) tap when the crosshair is on a chest
        /// 3) otherwise walk towards the chest. After the first chest no more hints.
        void UpdateTutorialPhase()
        {
            if (opened > 0 || ended) { tutorial.SetMoveHint(false); if (tutorial.Current != TutorialGuide.Phase.Collect) tutorial.Set(TutorialGuide.Phase.None); return; }
            var aimed = player.ChestUnderCrosshair();
            var next = aimed != null ? aimed : NearestUnopened();
            tutorial.TargetChest = next != null ? next.transform : null;

            TutorialGuide.Phase want;
            if (joystick != null && joystick.IsHeld && joystick.Direction.sqrMagnitude > 0.04f) walked = true;
            if (!lookedAround) want = TutorialGuide.Phase.Look;                    // gone as soon as the player starts turning
            else if (aimed != null) want = TutorialGuide.Phase.Tap;
            else if (!walked) want = TutorialGuide.Phase.Move;                     // stays until the joystick is actually dragged
            else want = TutorialGuide.Phase.None;
            if (tutorial.Current != want) tutorial.Set(want);
            tutorial.SetMoveHint(lookedAround && !walked);
        }

        void LateUpdate()
        {
            if (ended || busy || opened > 0) return;
            UpdateTutorialPhase();
        }

        bool CloseForTutorial(Chest c) { return Vector3.Distance(player.transform.position, c.transform.position) <= tutorialTapDistance; }

        void OnChestTapped(Chest chest)
        {
            if (ended || busy || chest.WasOpened) return;
            if (!player.InRange(chest))
            {
                if (opened == 0) { tutorial.TargetChest = chest.transform; tutorial.Set(TutorialGuide.Phase.Move); }
                StartCoroutine(Tween.Punch(chest.transform, 0.08f, 0.25f));
                return;
            }
            tutorial.Set(TutorialGuide.Phase.None); tutorial.SetMoveHint(false);
            Play(assets.chestOpen);
            opened++;
            bool hasBlock = opened >= chestsToOpen;
            Vector3 top = chest.transform.position + Vector3.up * 0.6f;
            if (!hasBlock)
            {
                // empty chest: no input lock and no camera snap, the player keeps looking/walking freely
                chest.Open(() => { chest.ShowEmpty(); fx.PlayEmpty(top); });
                return;
            }
            treasureFound = true;
            busy = true;
            player.ControlEnabled = false;
            input.Blocked = true; input.ReleaseAll();
            player.LookAt(chest.transform.position + Vector3.up * 0.4f);
            chest.Open(() => fx.PlayTreasure(top, WaitForCollect));
        }

        /// The diamond floats above the chest until the player taps (anywhere) to take it.
        void WaitForCollect()
        {
            if (ended) return;
            waitingCollect = true;
            input.Blocked = false; input.IgnoreFor(0.1f);
            tutorial.TargetChest = fx.diamond;
            tutorial.Set(TutorialGuide.Phase.Collect);
        }

        void OnScreenTap(Vector2 screen)
        {
            if (!waitingCollect || ended) return;
            waitingCollect = false;
            input.Blocked = true;
            tutorial.Set(TutorialGuide.Phase.None);
            StartCoroutine(CollectDiamond());
        }

        IEnumerator CollectDiamond()
        {
            Vector2 slot = RectTransformUtility.WorldToScreenPoint(null, hotbar.EmptySlotRect.position);
            yield return StartCoroutine(fx.FlyDiamondTo(slot, 0.55f));
            hotbar.FillEmptySlot(assets.missingBlockIcon);
            Play(assets.pop);
            player.SwingArm();
            StartCoroutine(hotbar.PulseEmptySlot(celebrateDelay));
            yield return new WaitForSeconds(celebrateDelay);
            EndGame();
        }

        /// Time up or block collected: stop gameplay and show the invisible CTA button.
        void EndGame()
        {
            if (ended) return;
            ended = true;
            player.ControlEnabled = false;
            input.Blocked = true; input.ReleaseAll();
            tutorial.Set(TutorialGuide.Phase.None); tutorial.SetMoveHint(false);
            endOverlay.gameObject.SetActive(true);
            endOverlay.SetAsLastSibling();
        }

        /// Click on the CTA button: end game + click to CTA (Luna handles the rest).
        void SendCTA()
        {
            if (ctaSent) return; ctaSent = true;
            Luna.Unity.LifeCycle.GameEnded();
            Luna.Unity.Playable.InstallFullGame();
        }

        /// Editor/QA helper: teleport in front of chest i and tap it.
        [ContextMenu("Debug: open next chest")]
        public void DebugOpenNext()
        {
            var c = NearestUnopened(); if (c == null) return;
            player.transform.position = c.transform.position + Vector3.back * 3f;
            OnChestTapped(c);
        }

        void Play(AudioClip clip)
        {
            if (!clip) return;
            if (!sfx) { sfx = gameObject.AddComponent<AudioSource>(); sfx.playOnAwake = false; }
            sfx.PlayOneShot(clip, luna ? luna.sfxVolume : 1f);
        }
    }
}
