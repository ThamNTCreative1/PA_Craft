using GardenRumble;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BattleHub
{
    /// <summary>
    /// Script of the ad, every step pointed at by the tutorial hand:
    /// fighter 1 -> green side, fighter 2 -> red side, melee tab -> weapon -> fighter 1, gun tab -> weapon -> fighter 2, BATTLE -> end.
    /// </summary>
    public sealed class HubGame : MonoBehaviour
    {
        private const int PickGreen = 0, PlaceGreen = 1, PickRed = 2, PlaceRed = 3, MeleeTab = 4, PickMelee = 5, ArmGreen = 6, GunTab = 7, PickGun = 8, ArmRed = 9, Battle = 10, Ended = 11;
        private const int FighterPage = 0, MeleePage = 1, GunPage = 2;

        [SerializeField, LunaPlaygroundField("Hand delay (seconds)", 1, "03 Tutorial")]
        private float handDelay = 0.35f;

        [SerializeField, LunaPlaygroundField("End card delay after BATTLE (seconds)", 1, "05 End Card")]
        private float endCardDelay = 1.25f;

        [SerializeField] private RumbleFlow flow;
        [SerializeField] private HubFx fx;
        [SerializeField] private HubPicker picker;
        [SerializeField] private HubFighter green;
        [SerializeField] private HubFighter red;
        [SerializeField] private Camera cam;
        [SerializeField] private RectTransform canvasRect;

        [Header("Guided choices (slot index)")]
        [SerializeField] private int greenSlot = 0;
        [SerializeField] private int redSlot = 1;
        [SerializeField] private int meleeSlot = 1;
        [SerializeField] private int gunSlot = 1;

        [Header("Field")]
        [Tooltip("Ground line of the world sits on the lower edge of this area")]
        [SerializeField] private RectTransform stage;
        [SerializeField] private Vector2 worldView = new Vector2(12f, 8.2f);
        [Tooltip("Distance of the fighters from the middle: portrait, landscape")]
        [SerializeField] private Vector2 sideDistance = new Vector2(4f, 5.6f);
        [SerializeField] private GameObject greenTarget;
        [SerializeField] private GameObject redTarget;
        [SerializeField] private Transform greenSpot;
        [SerializeField] private Transform redSpot;
        [SerializeField] private float armHeight = 3.6f;

        [Header("UI")]
        [SerializeField] private GameObject hud;
        [SerializeField] private RectTransform ctaButton;
        [SerializeField] private TextMeshProUGUI hint;
        [SerializeField] private TextMeshProUGUI greenCount;
        [SerializeField] private TextMeshProUGUI redCount;
        [SerializeField] private RectTransform battleButton;
        [Tooltip("Fingertip position on BATTLE, keep the hand clear of the label")]
        [SerializeField] private RectTransform battleHandSpot;
        [SerializeField] private RectTransform hand;
        [SerializeField] private Image flash;
        [SerializeField] private GameObject endCard;
        [SerializeField] private RectTransform endPanel;
        [SerializeField] private RectTransform endButton;

        private int _step = -1, _page, _shots;
        private float _side;
        private float _clock, _hintPop, _flash;
        private bool _clash, _slashed, _hit;
        private Vector3 _handScale;

        private void Start()
        {
            _handScale = hand.localScale;
            FrameCamera();
            hand.gameObject.SetActive(false);
            endCard.SetActive(false);
            battleButton.gameObject.SetActive(false);
            flash.gameObject.SetActive(false);
            green.gameObject.SetActive(false);
            red.gameObject.SetActive(false);
            flow.RoundEnded += OnEnded;
            flow.PauseChanged += OnPause;
            OpenPage(FighterPage);
            Enter(PickGreen);
        }

        private void OnPause(bool paused)
        {
            fx.SetMuted(paused);
            Time.timeScale = paused ? 0f : 1f;
        }

        private void OpenPage(int page)
        {
            _page = page;
            picker.Open(page);
        }

        // ---------------------------------------------------------------- steps

        private void Enter(int step)
        {
            _step = step;
            _clock = 0f;
            greenTarget.SetActive(step == PlaceGreen);
            redTarget.SetActive(step == PlaceRed);
            string text = HintText(step);
            hint.gameObject.SetActive(text.Length > 0);
            if (text.Length > 0)
            {
                hint.text = text;
                _hintPop = 0.25f;
            }

            if (step == Battle) battleButton.gameObject.SetActive(true);
        }

        private static string HintText(int step)
        {
            switch (step)
            {
                case PickGreen: return "TAP TO CHOOSE";
                case PickRed: return "CHOOSE A RIVAL";
                case PlaceGreen:
                case PlaceRed: return "PLACE IT HERE";
                case MeleeTab:
                case GunTab: return "GET A WEAPON";
                case PickMelee:
                case PickGun: return "TAP TO CHOOSE";
                case ArmGreen:
                case ArmRed: return "GIVE THE WEAPON";
                default: return "";
            }
        }

        /// <summary>Bar button wanted by the current step, null for field and battle steps.</summary>
        private RectTransform WantedButton()
        {
            switch (_step)
            {
                case PickGreen: return picker.Slot(FighterPage, greenSlot);
                case PickRed: return picker.Slot(FighterPage, redSlot);
                case MeleeTab: return picker.Tab(MeleePage);
                case PickMelee: return picker.Slot(MeleePage, meleeSlot);
                case GunTab: return picker.Tab(GunPage);
                case PickGun: return picker.Slot(GunPage, gunSlot);
                case Battle: return battleButton;
                default: return null;
            }
        }

        private void OnTap(Vector2 p)
        {
            fx.StartMusic();
            if (HubPicker.Contains(ctaButton, p))
            {
                flow.CtaPressed();
                return;
            }

            RectTransform wanted = WantedButton();
            if (wanted != null)
            {
                if (HubPicker.Contains(wanted, p))
                {
                    PressWanted();
                    return;
                }
            }
            else if (OnWantedSide(p))
            {
                UseField();
                return;
            }

            RectTransform other = picker.Hit(_page, p);
            if (other != null) picker.Refuse(other);
            _clock = Mathf.Max(_clock, handDelay); // show the hand straight away
        }

        private bool OnWantedSide(Vector2 p)
        {
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(p.x, p.y, 10f));
            bool left = _step == PlaceGreen || _step == ArmGreen;
            return w.y > 0.7f && (left ? w.x < 0f : w.x > 0f);
        }

        private void PressWanted()
        {
            switch (_step)
            {
                case PickGreen: Choose(FighterPage, greenSlot); break;
                case PickRed: Choose(FighterPage, redSlot); break;
                case PickMelee: Choose(MeleePage, meleeSlot); break;
                case PickGun: Choose(GunPage, gunSlot); break;
                case MeleeTab: SwitchTab(MeleePage); break;
                case GunTab: SwitchTab(GunPage); break;
                case Battle:
                    fx.Play(HubFx.Start);
                    _clash = true;
                    flow.EndGame();
                    break;
            }
        }

        private void Choose(int page, int slot)
        {
            fx.Play(HubFx.Click);
            picker.Select(page, slot);
            Enter(_step + 1);
        }

        private void SwitchTab(int page)
        {
            fx.Play(HubFx.Click);
            OpenPage(page);
            Enter(_step + 1);
        }

        private void UseField()
        {
            bool left = _step == PlaceGreen || _step == ArmGreen;
            HubFighter fighter = left ? green : red;
            if (_step == PlaceGreen || _step == PlaceRed)
            {
                fighter.Drop();
                (left ? greenCount : redCount).text = "1";
            }
            else
            {
                fighter.Equip();
                fx.Play(HubFx.Equip);
            }

            Enter(_step + 1);
        }

        private void OnEnded()
        {
            _step = Ended;
            _clock = 0f;
            hand.gameObject.SetActive(false);
            battleButton.gameObject.SetActive(false);
            hint.gameObject.SetActive(false);
            picker.gameObject.SetActive(false);
            greenTarget.SetActive(false);
            redTarget.SetActive(false);
            if (!_clash) ShowEndCard();
        }

        private void ShowEndCard()
        {
            hud.SetActive(false);
            endPanel.localScale = Vector3.zero;
            endCard.SetActive(true);
            _clock = 0f;
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            float dt = Time.deltaTime;
            FrameCamera();
            _clock += dt;
            if (green.TakeLanding()) Land(green);
            if (red.TakeLanding()) Land(red);
            UpdateFlash(dt);
            if (_step == Ended)
            {
                UpdateEnd();
                return;
            }

            if (flow.Paused) return;
            _hintPop = Mathf.Max(0f, _hintPop - dt);
            hint.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(_hintPop / 0.25f * Mathf.PI) * 0.15f);
            if (_step == Battle) battleButton.localScale = Vector3.one * Overshoot(_clock / 0.3f);
            if (Input.GetMouseButtonDown(0)) OnTap(Input.mousePosition);
            if (_step != Ended) UpdateHand();
        }

        private void Land(HubFighter f)
        {
            fx.Play(HubFx.Drop);
            fx.Dust(f.Home, 10);
        }

        private static float Overshoot(float t)
        {
            float k = Mathf.Clamp01(t) - 1f;
            return 1f + 2.7f * k * k * k + 1.7f * k * k;
        }

        private void UpdateFlash(float dt)
        {
            if (_flash <= 0f) return;
            _flash = Mathf.Max(0f, _flash - dt / 0.35f);
            flash.color = new Color(1f, 1f, 1f, _flash * 0.9f);
            if (_flash <= 0f) flash.gameObject.SetActive(false);
        }

        private void UpdateEnd()
        {
            if (endCard.activeSelf)
            {
                endPanel.localScale = Vector3.one * Overshoot(_clock / 0.35f);
                endButton.localScale = Vector3.one * (1f + Mathf.Sin(_clock * 5f) * 0.04f);
                return;
            }

            // the round is already over here, this is only what is seen behind the call to action
            UpdateClash();
            if (_clock >= endCardDelay) ShowEndCard();
        }

        private void UpdateClash()
        {
            if (_clock < Time.deltaTime * 1.5f) green.Act("run");
            float run = Mathf.Clamp01((_clock - 0.05f) / 0.6f);
            green.MoveTo(Mathf.Lerp(green.Home.x, red.Home.x - 3.1f, run * run * (3f - 2f * run)));
            if (_shots < 2 && _clock >= 0.12f + _shots * 0.24f)
            {
                _shots++;
                red.Act("shoot");
                fx.Play(HubFx.Pistol);
                fx.Sparks(red.TipPosition, 5, new Color(1f, 0.8f, 0.25f, 1f), 3f);
                fx.Bullet(red.TipPosition, -14f, 0.22f);
            }

            if (!_slashed && _clock >= 0.6f)
            {
                _slashed = true;
                green.Act("slash");
                fx.Play(HubFx.Slash);
            }

            if (_hit || _clock < 0.84f) return;
            _hit = true;
            fx.Play(HubFx.Punch);
            fx.Sparks(red.Home + new Vector3(-0.3f, 3.4f, 0f), 18, new Color(1f, 0.95f, 0.7f, 1f), 9f);
            flash.gameObject.SetActive(true);
            _flash = 1f;
        }

        // ---------------------------------------------------------------- tutorial hand

        private void UpdateHand()
        {
            bool show = _clock >= handDelay;
            if (hand.gameObject.activeSelf != show) hand.gameObject.SetActive(show);
            if (!show) return;

            RectTransform wanted = WantedButton();
            Vector2 at;
            if (wanted != null)
            {
                RectTransform spot = _step == Battle ? battleHandSpot : wanted;
                at = canvasRect.InverseTransformPoint(spot.TransformPoint(spot.rect.center));
            }
            else
            {
                bool place = _step == PlaceGreen || _step == PlaceRed;
                float side = _step == PlaceGreen || _step == ArmGreen ? -1f : 1f;
                Vector3 v = cam.WorldToViewportPoint(new Vector3(side * _side, place ? greenSpot.position.y : armHeight, 0f));
                at = new Vector2((v.x - 0.5f) * canvasRect.rect.width, (v.y - 0.5f) * canvasRect.rect.height);
            }

            hand.anchoredPosition = at;
            float k = Mathf.Repeat(Time.unscaledTime * 1.6f, 1f);
            hand.localScale = _handScale * (1f - (k < 0.5f ? Mathf.Sin(k * 2f * Mathf.PI) : 0f) * 0.18f);
        }

        // ---------------------------------------------------------------- camera

        /// <summary>Wider duel in landscape, also when the phone is turned mid-round.</summary>
        private void Spread(float side)
        {
            _side = side;
            green.SetHome(-side);
            red.SetHome(side);
            greenSpot.position = new Vector3(-side, greenSpot.position.y, 0f);
            redSpot.position = new Vector3(side, redSpot.position.y, 0f);
        }

        /// <summary>Fits the field into the authored stage area, ground on its lower edge.</summary>
        private void FrameCamera()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float aspect = Screen.width / (float)Screen.height;
            float side = aspect > 1f ? sideDistance.y : sideDistance.x;
            if (side != _side) Spread(side);
            Rect r = stage.rect, c = canvasRect.rect;
            Vector3 lo = canvasRect.InverseTransformPoint(stage.TransformPoint(new Vector3(r.xMin, r.yMin, 0f)));
            Vector3 hi = canvasRect.InverseTransformPoint(stage.TransformPoint(new Vector3(r.xMax, r.yMax, 0f)));
            float w = Mathf.Max(0.05f, (hi.x - lo.x) / c.width), h = Mathf.Max(0.05f, (hi.y - lo.y) / c.height);
            float size = Mathf.Max(worldView.x / (2f * aspect * w), worldView.y / (2f * h));
            float y0 = (lo.y - c.yMin) / c.height;
            cam.orthographicSize = size;
            cam.transform.position = new Vector3(0f, (1f - 2f * y0) * size, -10f);
        }
    }
}
