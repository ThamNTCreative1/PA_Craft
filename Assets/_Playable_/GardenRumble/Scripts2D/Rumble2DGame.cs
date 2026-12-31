using TMPro;
using UnityEngine;

namespace GardenRumble
{
    /// <summary>Script of the ad: pick a unit, drop 8, open the guns, pick one, drop 8, short finale, end card.</summary>
    public sealed class Rumble2DGame : MonoBehaviour
    {
        private const int PickUnit = 0, DropUnits = 1, OpenGuns = 2, PickGun = 3, DropGuns = 4, Finale = 5, Ended = 6;

        [SerializeField, LunaPlaygroundField("Character taps", 2, "01 Gameplay")]
        private int unitTaps = 8;

        [SerializeField, LunaPlaygroundField("Gun taps", 3, "01 Gameplay")]
        private int gunTaps = 8;

        [SerializeField, LunaPlaygroundField("Idle hint delay (seconds)", 1, "03 Tutorial")]
        private float hintDelay = 1.6f;

        [SerializeField] private RumbleFlow flow;
        [SerializeField] private Rumble2DBattle battle;
        [SerializeField] private RumbleFx fx;
        [SerializeField] private Camera cam;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField] private RumblePanel portrait;
        [SerializeField] private RumblePanel landscape;
        [SerializeField] private TextMeshProUGUI hintText;
        [SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private GameObject hud;
        [Tooltip("Container of the texts: starts right of the picker in landscape")]
        [SerializeField] private RectTransform textArea;
        [SerializeField] private float safeSide = 110f;
        [SerializeField] private RectTransform ctaButton;
        [SerializeField] private RectTransform hand;
        [SerializeField] private GameObject endCard;
        [SerializeField] private RectTransform endPanel;
        [SerializeField] private RectTransform endButton;

        [Header("Camera framing (world units)")]
        [SerializeField] private float viewWidth = 7.4f;
        [SerializeField] private float viewHeight = 6.3f;
        [Tooltip("World height shown at the lower edge of the free area")]
        [SerializeField] private float bottomY = -0.95f;
        [SerializeField] private float finaleTime = 2.4f;
        [SerializeField] private Vector2 handSpot = new Vector2(-0.9f, 3.9f);
        [Tooltip("Opening line-up: unit index, world x, world y")]
        [SerializeField] private Vector3[] opening = { new Vector3(1f, -2.5f, 0f), new Vector3(2f, -2.3f, 2.2f), new Vector3(5f, 1.7f, 0f), new Vector3(7f, 2f, 2.75f), new Vector3(6f, 3f, 0f) };

        private int _state = -1;
        private int _unit = -1, _gun = -1;
        private int _drops, _ignored;
        private bool _gunPage;
        private float _idle, _finale, _endTime, _popText, _shake;
        private int _w, _h, _reframe;
        private Vector3 _camPosition, _handScale;

        private RumblePanel Panel { get { return Screen.width > Screen.height ? landscape : portrait; } }

        private void Start()
        {
            _handScale = hand.localScale;
            hand.gameObject.SetActive(false);
            endCard.SetActive(false);
            flow.RoundEnded += OnEnded;
            flow.PauseChanged += OnPause;
            // opening line-up: two defenders facing the first pests
            for (int i = 0; i < opening.Length; i++) battle.PlaceUnit((int)opening[i].x, new Vector3(opening[i].y, opening[i].z, 0f));
            Enter(PickUnit);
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
            _idle = 0f;
            _ignored = 0;
            switch (state)
            {
                case PickUnit: Say("TAP A CHARACTER"); break;
                case DropUnits: Say("TAP TO DROP!"); break;
                case OpenGuns:
                    Say("NOW GRAB A GUN!");
                    _idle = 99f;
                    break;
                case PickGun:
                    Say("CHOOSE YOUR GUN");
                    _idle = 99f;
                    break;
                case DropGuns:
                    Say("DROP THE GUNS!");
                    _drops = 0;
                    battle.StartFrenzy();
                    break;
                case Finale:
                    Say("FIRE!!!");
                    _finale = finaleTime;
                    break;
            }

            RefreshPanels();
            RefreshCount();
        }

        private void Say(string text)
        {
            hintText.text = text;
            _popText = 0.25f;
        }

        private void RefreshPanels()
        {
            portrait.Show(_gunPage, _unit, _gun);
            landscape.Show(_gunPage, _unit, _gun);
        }

        private void RefreshCount()
        {
            bool units = _state == DropUnits, guns = _state == DropGuns;
            countText.gameObject.SetActive(units || guns);
            countText.text = _drops + "/" + (units ? unitTaps : gunTaps);
        }

        private void OnEnded()
        {
            _state = Ended;
            _endTime = 0f;
            hand.gameObject.SetActive(false);
            hud.SetActive(false);
            endCard.SetActive(true);
            endPanel.localScale = Vector3.zero;
            fx.Play(RumbleFx.Win);
        }

        // ---------------------------------------------------------------- loop

        private void Update()
        {
            // the picker switches layout in its own Update: measure again for a few frames after a rotation
            if (Screen.width != _w || Screen.height != _h) _reframe = 4;
            if (_reframe > 0)
            {
                _reframe--;
                FrameCamera();
            }

            float dt = Time.deltaTime;
            UpdateShake(dt);
            if (_popText > 0f) _popText = Mathf.Max(0f, _popText - dt);
            hintText.rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(_popText / 0.25f * Mathf.PI) * 0.22f);

            if (_state == Ended)
            {
                _endTime += dt;
                float k = Mathf.Clamp01(_endTime / 0.35f) - 1f;
                endPanel.localScale = Vector3.one * (1f + 2.7f * k * k * k + 1.7f * k * k);
                endButton.localScale = Vector3.one * (1f + Mathf.Sin(_endTime * 5f) * 0.04f);
                return;
            }

            if (flow.Paused) return;
            _idle += dt;
            if (Input.GetMouseButtonDown(0)) OnTap(Input.mousePosition);
            if (_state == Finale)
            {
                _finale -= dt;
                if (_finale <= 0f) flow.EndGame();
            }

            if (_state != Ended) UpdateHand();
        }

        private void OnTap(Vector2 p)
        {
            fx.StartMusic();
            if (RumblePanel.Contains(ctaButton, p))
            {
                flow.CtaPressed();
                return;
            }

            if (_state == Finale) return;
            RumblePanel panel = Panel;
            if (RumblePanel.Contains(panel.Area, p)) TapPanel(panel, p);
            else TapGarden(p);
        }

        private void TapPanel(RumblePanel panel, Vector2 p)
        {
            if (panel.HitGunTab(p))
            {
                // open at any time: the hint leads here after the characters, but an early tap must work too
                _gunPage = true;
                fx.Play(RumbleFx.Click);
                if (_state <= OpenGuns) Enter(PickGun);
                else RefreshPanels();
                return;
            }

            if (panel.HitUnitTab(p))
            {
                _gunPage = false;
                _idle = 0f;
                fx.Play(RumbleFx.Click);
                RefreshPanels();
                return;
            }

            int slot = panel.HitSlot(_gunPage, p);
            if (slot < 0) return;
            fx.Play(RumbleFx.Equip);
            if (_gunPage) _gun = slot;
            else _unit = slot;
            if (_state == PickUnit) Enter(DropUnits);
            else if (_state == PickGun && _gunPage) Enter(DropGuns);
            else RefreshPanels();
        }

        private void TapGarden(Vector2 p)
        {
            // impatient players tap the garden without choosing: choose for them instead of doing nothing
            if (_state == PickUnit)
            {
                _unit = 0;
                Enter(DropUnits);
            }
            else if (_state == OpenGuns)
            {
                if (++_ignored < 4) return;
                _gunPage = true;
                Enter(PickGun);
                return;
            }
            else if (_state == PickGun && _gunPage)
            {
                _gun = 0;
                Enter(DropGuns);
            }

            if (!_gunPage && _unit < 0) _unit = 0;
            RefreshPanels();
            Vector3 at;
            if (!GroundPoint(p, out at)) return;
            _idle = 0f;
            battle.Fighting = true;
            if (_gunPage) battle.DropGun(_gun, at);
            else battle.DropUnit(_unit, at);

            bool counts = _state == DropUnits || _gunPage;
            if (!counts) return;
            _drops++;
            RefreshCount();
            if (_state == DropUnits && _drops >= unitTaps) Enter(OpenGuns);
            else if (_state == DropGuns && _drops >= gunTaps) Enter(Finale);
        }

        private bool GroundPoint(Vector2 p, out Vector3 at)
        {
            at = cam.ScreenToWorldPoint(new Vector3(p.x, p.y, 10f));
            at.z = 0f;
            return true;
        }

        // ---------------------------------------------------------------- tutorial hand

        private void UpdateHand()
        {
            bool show = _state != Finale && _idle >= hintDelay;
            if (hand.gameObject.activeSelf != show) hand.gameObject.SetActive(show);
            if (!show) return;

            RumblePanel panel = Panel;
            Vector3 at;
            if (_state == PickUnit) at = canvasRect.InverseTransformPoint(Center(panel.Slot(false, 0)));
            else if (_state == OpenGuns || (!_gunPage && _state >= PickGun)) at = canvasRect.InverseTransformPoint(Center(panel.GunTab));
            else if (_state == PickGun) at = canvasRect.InverseTransformPoint(Center(panel.Slot(true, 1)));
            else
            {
                Vector3 v = cam.WorldToViewportPoint(new Vector3(handSpot.x, handSpot.y, 0f));
                at = new Vector3((v.x - 0.5f) * canvasRect.rect.width, (v.y - 0.5f) * canvasRect.rect.height, 0f);
            }

            hand.anchoredPosition = new Vector2(at.x, at.y);
            float k = Mathf.Repeat(Time.unscaledTime * 1.6f, 1f);
            float press = k < 0.5f ? Mathf.Sin(k * 2f * Mathf.PI) : 0f;
            hand.localScale = _handScale * (1f - press * 0.18f);
        }

        private static Vector3 Center(RectTransform r)
        {
            return r.TransformPoint(r.rect.center);
        }

        // ---------------------------------------------------------------- camera

        /// <summary>Fits the garden into the part of the screen that the picker leaves free.</summary>
        private void FrameCamera()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            _w = Screen.width;
            _h = Screen.height;
            bool wide = _w > _h;
            Canvas.ForceUpdateCanvases();
            Rect panel = (wide ? landscape : portrait).Area.rect;
            float left = wide ? Mathf.Clamp01(panel.width / canvasRect.rect.width) : 0f;
            float bottom = wide ? 0f : Mathf.Clamp01(panel.height / canvasRect.rect.height);
            float top = wide ? 0f : 0.07f;

            textArea.offsetMin = new Vector2(wide ? panel.width - safeSide : 0f, 0f);

            float aspect = _w / (float)_h;
            float byWidth = viewWidth / (2f * aspect * (1f - left));
            float byHeight = viewHeight / (2f * (1f - bottom - top));
            float size = Mathf.Max(byWidth, byHeight);
            cam.orthographicSize = size;
            _camPosition = new Vector3(-left * size * aspect, bottomY + (1f - 2f * bottom) * size, -10f);
            cam.transform.position = _camPosition;
        }

        private void UpdateShake(float dt)
        {
            float want = _state == DropGuns || _state == Finale ? 1f : 0f;
            _shake = Mathf.MoveTowards(_shake, want, dt * 2f);
            float a = 0.018f * _shake;
            cam.transform.position = _camPosition + new Vector3((Random.value - 0.5f) * a, (Random.value - 0.5f) * a, 0f);
        }
    }
}
