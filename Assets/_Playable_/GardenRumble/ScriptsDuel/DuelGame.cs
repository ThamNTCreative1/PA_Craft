using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GardenRumble
{
    /// <summary>Script of the duel ad: pick a plant, pick a monster, SELECT, START, tap to fight, K.O., end card.</summary>
    public sealed class DuelGame : MonoBehaviour
    {
        private const int PickPlant = 0, PickGhoul = 1, Confirm = 2, Ready = 3, Fight = 4, Knockout = 5, Ended = 6;

        [SerializeField, LunaPlaygroundField("Hits to win", 2, "01 Gameplay")]
        private int hitsToWin = 10;

        [SerializeField, LunaPlaygroundField("Idle hint delay (seconds)", 1, "03 Tutorial")]
        private float hintDelay = 1.5f;

        [SerializeField] private RumbleFlow flow;
        [SerializeField] private DuelArena arena;
        [SerializeField] private RumbleFx fx;
        [SerializeField] private Camera cam;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private DuelPicker portrait;
        [SerializeField] private DuelPicker landscape;
        [SerializeField] private GameObject pickScreen;
        [SerializeField] private TextMeshProUGUI pickTitle;
        [SerializeField] private GameObject fightScreen;
        [SerializeField] private RectTransform fightStagePortrait;
        [SerializeField] private RectTransform fightStageLandscape;
        [SerializeField] private Image plantFace;
        [SerializeField] private Image ghoulFace;
        [Tooltip("Health fills: scaled on x, pivot on the outer end")]
        [SerializeField] private RectTransform plantBar;
        [SerializeField] private RectTransform ghoulBar;
        [SerializeField] private GameObject tapText;
        [SerializeField] private RectTransform banner;
        [SerializeField] private TextMeshProUGUI bannerText;
        [Tooltip("Where the banner sits: above the fighters in portrait, below them in landscape")]
        [SerializeField] private RectTransform bannerSpotPortrait;
        [SerializeField] private RectTransform bannerSpotLandscape;
        [SerializeField] private GameObject hud;
        [SerializeField] private RectTransform ctaButton;
        [SerializeField] private RectTransform hand;
        [SerializeField] private GameObject endCard;
        [SerializeField] private RectTransform endPanel;
        [SerializeField] private RectTransform endButton;
        [SerializeField] private TextMeshProUGUI endTitle;
        [SerializeField] private Image endPlantFace;
        [SerializeField] private Image endGhoulFace;

        [Header("Framing (world units)")]
        [SerializeField] private Vector2 pickView = new Vector2(4.4f, 2.3f);
        [SerializeField] private Vector2 fightView = new Vector2(4.6f, 2.8f);
        [SerializeField] private Vector2 fightHandSpot = new Vector2(0f, -0.55f);
        [SerializeField] private float startTime = 1.25f;
        [SerializeField] private float knockoutTime = 1.7f;
        [SerializeField] private float autoAttackDelay = 1.6f;

        private int _state = -1, _plant, _ghoul;
        private float _clock, _idle, _auto, _zoom, _cheer, _titlePop, _plantShown = 1f, _ghoulShown = 1f;
        private bool _tapped;
        private Vector3 _handScale;

        private static bool Wide { get { return Screen.width > Screen.height; } }
        private DuelPicker Picker { get { return Wide ? landscape : portrait; } }

        private void Start()
        {
            _handScale = hand.localScale;
            hand.gameObject.SetActive(false);
            endCard.SetActive(false);
            fightScreen.SetActive(false);
            pickScreen.SetActive(true);
            banner.gameObject.SetActive(false);
            flow.RoundEnded += OnEnded;
            flow.PauseChanged += OnPause;
            arena.ShowPlant(_plant, false);
            arena.ShowGhoul(_ghoul, false);
            RefreshPickers();
            Enter(PickPlant);
            _idle = 99f; // first hint straight away
        }

        private void OnPause(bool paused)
        {
            fx.SetMuted(paused);
            Time.timeScale = paused ? 0f : 1f;
        }

        // ---------------------------------------------------------------- states

        private void Enter(int state)
        {
            _state = state;
            _clock = 0f;
            _idle = 0f;
            switch (state)
            {
                case PickPlant: Title("PICK YOUR HERO"); break;
                case PickGhoul: Title("PICK A RIVAL"); break;
                case Confirm: Title("NOW TAP SELECT!"); break;
                case Ready:
                    pickScreen.SetActive(false);
                    fightScreen.SetActive(true);
                    tapText.SetActive(false);
                    plantFace.sprite = endPlantFace.sprite = arena.PlantIcon(_plant);
                    ghoulFace.sprite = endGhoulFace.sprite = arena.GhoulIcon(_ghoul);
                    Banner("START!");
                    fx.Play(RumbleFx.Boom);
                    arena.Taunt();
                    break;
                case Fight:
                    banner.gameObject.SetActive(false);
                    tapText.SetActive(true);
                    arena.Begin(hitsToWin);
                    _auto = 0f;
                    _idle = 99f;
                    break;
                case Knockout:
                    tapText.SetActive(false);
                    Banner("K.O.!");
                    fx.Play(RumbleFx.Win);
                    break;
            }
        }

        private void Title(string text)
        {
            pickTitle.text = text;
            _titlePop = 0.25f;
        }

        private void Banner(string text)
        {
            bannerText.text = text;
            banner.localScale = Vector3.zero;
            banner.gameObject.SetActive(true);
        }

        private void RefreshPickers()
        {
            portrait.Show(_plant, _ghoul);
            landscape.Show(_plant, _ghoul);
        }

        private void OnEnded()
        {
            _state = Ended;
            _clock = 0f;
            arena.Stop();
            hand.gameObject.SetActive(false);
            hud.SetActive(false);
            banner.gameObject.SetActive(false);
            endPlantFace.sprite = arena.PlantIcon(_plant);
            endGhoulFace.sprite = arena.GhoulIcon(_ghoul);
            endTitle.text = arena.GhoulDown ? "YOU WIN!" : "FIGHT ON!";
            endPanel.localScale = Vector3.zero;
            endCard.SetActive(true);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Time.deltaTime;
            _clock += dt;
            _zoom = Mathf.MoveTowards(_zoom, _state >= Ready && !pickScreen.activeSelf ? 1f : 0f, dt / 0.45f);
            FrameCamera();

            if (_state == Ended)
            {
                endPanel.localScale = Vector3.one * Overshoot(_clock / 0.35f);
                endButton.localScale = Vector3.one * (1f + Mathf.Sin(_clock * 5f) * 0.04f);
                return;
            }

            if (flow.Paused) return;
            _idle += dt;
            if (Input.GetMouseButtonDown(0)) OnTap(Input.mousePosition);
            if (_state == Ended) return;

            _titlePop = Mathf.Max(0f, _titlePop - dt);
            pickTitle.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(_titlePop / 0.25f * Mathf.PI) * 0.15f);
            _plantShown = Mathf.MoveTowards(_plantShown, arena.PlantHealth, dt * 0.9f);
            _ghoulShown = Mathf.MoveTowards(_ghoulShown, arena.GhoulHealth, dt * 0.9f);
            plantBar.localScale = new Vector3(_plantShown, 1f, 1f);
            ghoulBar.localScale = new Vector3(_ghoulShown, 1f, 1f);
            if (banner.gameObject.activeSelf)
            {
                RectTransform spot = Wide ? bannerSpotLandscape : bannerSpotPortrait;
                if (banner.parent != spot) banner.SetParent(spot, false);
            }

            if (banner.gameObject.activeSelf) banner.localScale = Vector3.one * Overshoot(_clock / 0.3f);

            if (_state == Ready && _clock >= startTime) Enter(Fight);
            else if (_state == Fight) UpdateFight(dt);
            else if (_state == Knockout) UpdateKnockout(dt);
            if (_state != Ended) UpdateHand();
        }

        private static float Overshoot(float t)
        {
            float k = Mathf.Clamp01(t) - 1f;
            return 1f + 2.7f * k * k * k + 1.7f * k * k;
        }

        private void UpdateFight(float dt)
        {
            if (arena.GhoulDown)
            {
                Enter(Knockout);
                return;
            }

            // nobody taps: the plant defends itself slowly so that the fight never stalls
            _auto += dt;
            if (_auto < autoAttackDelay) return;
            _auto = 0f;
            arena.PlayerAttack();
        }

        private void UpdateKnockout(float dt)
        {
            _cheer -= dt;
            if (_cheer <= 0f)
            {
                _cheer = 0.45f;
                arena.Cheer();
            }

            if (_clock >= knockoutTime) flow.EndGame();
        }

        private void OnTap(Vector2 p)
        {
            fx.StartMusic();
            if (RumblePanel.Contains(ctaButton, p))
            {
                flow.CtaPressed();
                return;
            }

            if (_state <= Confirm)
            {
                TapPicker(p);
                return;
            }

            if (_state != Fight) return;
            _tapped = true;
            _idle = 0f;
            _auto = 0f;
            arena.PlayerAttack();
        }

        private void TapPicker(Vector2 p)
        {
            DuelPicker picker = Picker;
            int plant = picker.HitPlant(p), ghoul = picker.HitGhoul(p);
            if (plant >= 0)
            {
                _plant = plant;
                arena.ShowPlant(plant, true);
                fx.Play(RumbleFx.Equip);
                RefreshPickers();
                if (_state == PickPlant) Enter(PickGhoul);
                else _idle = 0f;
            }
            else if (ghoul >= 0)
            {
                _ghoul = ghoul;
                arena.ShowGhoul(ghoul, true);
                fx.Play(RumbleFx.Equip);
                RefreshPickers();
                if (_state == PickGhoul) Enter(Confirm);
                else _idle = 0f;
            }
            else if (picker.HitSelect(p))
            {
                // both roles are pre-selected, so SELECT works at any time
                fx.Play(RumbleFx.Click);
                Enter(Ready);
            }
        }

        // ---------------------------------------------------------------- tutorial hand

        private void UpdateHand()
        {
            float wait = _state == PickPlant || _tapped ? hintDelay : 0.35f;
            bool show = (_state <= Confirm || _state == Fight) && _idle >= wait;
            if (hand.gameObject.activeSelf != show) hand.gameObject.SetActive(show);
            if (!show) return;

            Vector2 at;
            if (_state == Fight)
            {
                Vector3 v = cam.WorldToViewportPoint(new Vector3(fightHandSpot.x, fightHandSpot.y, 0f));
                at = new Vector2((v.x - 0.5f) * canvasRect.rect.width, (v.y - 0.5f) * canvasRect.rect.height);
            }
            else
            {
                DuelPicker picker = Picker;
                RectTransform r = _state == PickPlant ? picker.PlantSlot(1) : _state == PickGhoul ? picker.GhoulSlot(2) : picker.SelectButton;
                at = canvasRect.InverseTransformPoint(r.TransformPoint(r.rect.center));
            }

            hand.anchoredPosition = at;
            float k = Mathf.Repeat(Time.unscaledTime * 1.6f, 1f);
            hand.localScale = _handScale * (1f - (k < 0.5f ? Mathf.Sin(k * 2f * Mathf.PI) : 0f) * 0.18f);
        }

        // ---------------------------------------------------------------- camera

        /// <summary>Puts the ground line on the lower edge of the authored stage area and fits the fighters into it.</summary>
        private void FrameCamera()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float aspect = Screen.width / (float)Screen.height;
            Vector3 a = View(Picker.Stage, pickView, aspect), b = View(Wide ? fightStageLandscape : fightStagePortrait, fightView, aspect);
            float k = _zoom * _zoom * (3f - 2f * _zoom);
            Vector3 v = Vector3.Lerp(a, b, k);
            cam.orthographicSize = v.z;
            float s = arena.Shake * arena.Shake * 0.09f * (Time.timeScale > 0f ? 1f : 0f);
            cam.transform.position = new Vector3(v.x + (Random.value - 0.5f) * s, v.y + (Random.value - 0.5f) * s, -10f);
        }

        /// <returns>camera x, camera y, orthographic size</returns>
        private Vector3 View(RectTransform area, Vector2 world, float aspect)
        {
            Rect r = area.rect, c = canvasRect.rect;
            Vector3 lo = canvasRect.InverseTransformPoint(area.TransformPoint(new Vector3(r.xMin, r.yMin, 0f)));
            Vector3 hi = canvasRect.InverseTransformPoint(area.TransformPoint(new Vector3(r.xMax, r.yMax, 0f)));
            float x0 = (lo.x - c.xMin) / c.width, x1 = (hi.x - c.xMin) / c.width;
            float y0 = (lo.y - c.yMin) / c.height, y1 = (hi.y - c.yMin) / c.height;
            float size = Mathf.Max(world.x / (2f * aspect * Mathf.Max(0.05f, x1 - x0)), world.y / (2f * Mathf.Max(0.05f, y1 - y0)));
            return new Vector3((1f - x0 - x1) * size * aspect, (1f - 2f * y0) * size, size);
        }
    }
}
