using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockGallery
{
    /// <summary>
    /// "Swipe to choose" gallery playable.
    /// 1. Gallery of grey buildings: hand shows a swipe; after the swipe it taps a random visible building.
    /// 2. The chosen building opens in a popup; the hand shows where to tap.
    /// 3. Every tap drops a paint bomb: explosion + a growing circle that reveals the coloured building.
    /// 4. When the configured part (default half) is coloured → CONTINUE / DOWNLOAD → flow.EndGame().
    /// Timeout ends the round the same way (a random building is opened if none was chosen).
    /// Critical flow runs from Update only (no tweens) — see Luna pitfalls.
    /// </summary>
    public class GalleryGame : MonoBehaviour
    {
        private enum State { Gallery, Opening, Paint, Finishing, End }

        [SerializeField, LunaPlaygroundField("Build Percent Before Choice (0-1)", 2, "01 Gameplay")]
        private float _paintTarget = 0.5f;

        [SerializeField, LunaPlaygroundField("Paint Bomb Radius (fraction of picture)", 3, "01 Gameplay")]
        private float _paintRadius = 0.2f;

        [SerializeField, LunaPlaygroundField("Hint Idle Delay (seconds)", 1, "03 Tutorial")]
        private float _hintIdleDelay = 2.5f;

        [SerializeField] private GalleryPlayableFlow _flow;

        [Header("Gallery")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private RectTransform _galleryContent;
        [SerializeField] private RectTransform _topBar;
        [SerializeField] private RectTransform[] _cells;
        [SerializeField] private Sprite[] _greySprites;
        [SerializeField] private Sprite[] _colorSprites;
        // per building: N*N chars, '1' = opaque cell of the picture (row 0 = top)
        [SerializeField] private string[] _opaqueMasks;
        [SerializeField] private int _maskSize = 32;
        [SerializeField] private float _cellSize = 480f;
        [SerializeField] private float _cellSpacing = 40f;
        [SerializeField] private float _galleryPaddingTop = 40f;
        [SerializeField] private float _galleryPaddingBottom = 60f;
        [SerializeField] private float _dragThreshold = 25f;
        [SerializeField] private GameObject _swipeText;

        [Header("Popup")]
        [SerializeField] private Image _dim;
        [SerializeField] private float _dimAlpha = 0.5f;
        [SerializeField] private RectTransform _popup;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private RectTransform _picture;
        [SerializeField] private Image _pictureGrey;
        [SerializeField] private RectTransform[] _spots;
        [SerializeField] private Image[] _spotColors;
        [SerializeField] private Image[] _explosions;
        [SerializeField] private Image[] _smokes;
        [SerializeField] private Sprite[] _explosionFrames;
        [SerializeField] private Sprite[] _smokeFrames;
        [SerializeField] private GameObject _tapText;
        [SerializeField] private RectTransform[] _choiceButtons;
        [SerializeField] private float _openDuration = 0.35f;
        [SerializeField] private float _finishDelay = 0.35f;

        [Header("Hand")]
        [SerializeField] private RectTransform _hand;
        [SerializeField] private Image _handImage;
        [SerializeField] private Sprite[] _handFrames;
        [SerializeField] private float _handFps = 30f;
        [SerializeField] private float _handTapSpeed = 4f;
        [SerializeField] private float _swipeDistance = 520f;
        [SerializeField] private float _swipeDuration = 1.1f;

        [Header("Audio")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _paintClip;
        [SerializeField] private AudioClip _selectClip;
        [SerializeField] private AudioClip _finishClip;

        private State _state = State.Gallery;
        private float _stateTime;

        // gallery scroll
        private int _columns;
        private float _scroll;
        private float _scrollMax;
        private float _velocity;
        private bool _pressing;
        private bool _dragging;
        private Vector2 _pressPos;
        private float _pressScroll;
        private float _pressTime;
        private float _lastMoveY;
        private bool _swiped;
        private float _settleTime;
        private int _hintCell = -1;
        private int _lastWidth = -1;
        private int _lastHeight = -1;
        private Vector2 _lastCanvasSize;
        private Vector2 _handBasePos;
        private Vector3 _handBaseScale = Vector3.one;

        // painting
        private int _chosen = -1;
        private bool[] _opaque;
        private bool[] _painted;
        private int _opaqueCount;
        private int _paintedCount;
        private int _spotsUsed;
        private float _lastInputTime;
        private readonly List<Bomb> _bombs = new List<Bomb>();
        private int _fxNext;
        private Vector3 _panelBaseScale = Vector3.one;
        private Vector3[] _buttonBaseScales;
        private float _endTime;

        private class Bomb
        {
            public float Start;
            public float Radius;
            public RectTransform Spot;   // null when the spot pool is exhausted
            public Image Explosion;
            public Image Smoke;
            public bool Done;
        }

        private const float SpotDelay = 0.1f;
        private const float SpotGrow = 0.3f;
        private const float ExplosionFps = 30f;
        private const float SmokeFps = 18f;

        private void Awake()
        {
            if (_hand != null)
            {
                _handBasePos = _hand.anchoredPosition;
                _handBaseScale = _hand.localScale;
            }

            if (_panel != null) _panelBaseScale = _panel.localScale;
            int n = _choiceButtons != null ? _choiceButtons.Length : 0;
            _buttonBaseScales = new Vector3[n];
            for (int i = 0; i < n; i++) _buttonBaseScales[i] = _choiceButtons[i] != null ? _choiceButtons[i].localScale : Vector3.one;
        }

        private void Start()
        {
            if (_flow != null)
            {
                _flow.RoundEnded += OnRoundEnded;
                _flow.PauseChanged += OnPauseChanged;
            }

            for (int i = 0; i < _cells.Length; i++)
            {
                Image img = _cells[i].GetChild(0).GetComponent<Image>();
                if (img != null && i < _greySprites.Length) img.sprite = _greySprites[i];
            }

            if (_popup != null) _popup.gameObject.SetActive(false);
            if (_music != null)
            {
                _music.loop = true;
                _music.Play();
            }

            SetDim(0f);
            HideFx();
            _lastInputTime = Time.time;
            SetState(State.Gallery);
            LayoutGallery();
        }

        private void OnDestroy()
        {
            if (_flow != null)
            {
                _flow.RoundEnded -= OnRoundEnded;
                _flow.PauseChanged -= OnPauseChanged;
            }
        }

        private void Update()
        {
            if (_flow != null && _flow.Paused) return;
            if (Screen.width != _lastWidth || Screen.height != _lastHeight || _canvasRect.rect.size != _lastCanvasSize) LayoutGallery();

            float now = Time.time;
            switch (_state)
            {
                case State.Gallery:
                    UpdateGallery(now);
                    break;
                case State.Opening:
                    UpdateOpening(now);
                    break;
                case State.Paint:
                    UpdatePaintInput(now);
                    break;
                case State.Finishing:
                    if (now - _stateTime >= _finishDelay && _bombs.Count == 0)
                    {
                        if (_flow != null) _flow.EndGame();
                        else OnRoundEnded();
                    }

                    break;
                case State.End:
                    AnimateEnd(now);
                    break;
            }

            UpdateBombs(now);
            UpdateScrollPhysics();
            UpdateHand(now);
        }

        private void SetState(State s)
        {
            _state = s;
            _stateTime = Time.time;
        }

        // ------------------------------------------------------------------ gallery

        private void LayoutGallery()
        {
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;
            if (_canvasRect == null || _galleryContent == null || _cells == null) return;
            Vector2 size = _canvasRect.rect.size;
            _lastCanvasSize = size;
            if (size.x <= 0f || size.y <= 0f) return;

            float step = _cellSize + _cellSpacing;
            _columns = Mathf.Max(2, Mathf.FloorToInt((size.x - _cellSpacing) / step));
            int rows = (_cells.Length + _columns - 1) / _columns;
            float width = _columns * _cellSize + (_columns - 1) * _cellSpacing;
            float top = TopBarBottom();
            for (int i = 0; i < _cells.Length; i++)
            {
                int c = i % _columns;
                int r = i / _columns;
                float x = -width * 0.5f + _cellSize * 0.5f + c * step;
                float y = -(top + _galleryPaddingTop + _cellSize * 0.5f + r * step);
                _cells[i].anchoredPosition = new Vector2(x, y);
                _cells[i].sizeDelta = new Vector2(_cellSize, _cellSize);
            }

            float contentHeight = top + _galleryPaddingTop + rows * step - _cellSpacing + _galleryPaddingBottom;
            _scrollMax = Mathf.Max(0f, contentHeight - size.y);
            _scroll = Mathf.Clamp(_scroll, 0f, _scrollMax);
            ApplyScroll();
            _hintCell = -1;
        }

        /// <summary>Distance (canvas units) from the canvas top to the bottom edge of the top bar.</summary>
        private float TopBarBottom()
        {
            if (_topBar == null) return 0f;
            Vector3[] corners = new Vector3[4];
            _topBar.GetWorldCorners(corners);
            Vector3 local = _canvasRect.InverseTransformPoint(corners[0]);
            float fromTop = _canvasRect.rect.height * (1f - _canvasRect.pivot.y) - local.y;
            return Mathf.Clamp(fromTop, 0f, _canvasRect.rect.height * 0.5f);
        }

        private void ApplyScroll()
        {
            _galleryContent.anchoredPosition = new Vector2(0f, _scroll);
        }

        private Vector2 PointerCanvas()
        {
            Vector2 size = _canvasRect.rect.size;
            float sw = Mathf.Max(1, Screen.width);
            float sh = Mathf.Max(1, Screen.height);
            return new Vector2(Input.mousePosition.x / sw * size.x, Input.mousePosition.y / sh * size.y);
        }

        private void UpdateGallery(float now)
        {
            if (Input.GetMouseButtonDown(0))
            {
                _pressing = true;
                _dragging = false;
                _pressPos = PointerCanvas();
                _pressScroll = _scroll;
                _pressTime = now;
                _lastMoveY = _pressPos.y;
                _velocity = 0f;
                _lastInputTime = now;
            }

            if (_pressing && Input.GetMouseButton(0))
            {
                Vector2 p = PointerCanvas();
                float dy = p.y - _pressPos.y;
                if (!_dragging && Mathf.Abs(dy) > _dragThreshold) _dragging = true;
                if (_dragging)
                {
                    float target = _pressScroll + dy;
                    // rubber band past the ends
                    if (target < 0f) target *= 0.4f;
                    else if (target > _scrollMax) target = _scrollMax + (target - _scrollMax) * 0.4f;
                    _scroll = target;
                    float dt = Mathf.Max(Time.deltaTime, 0.001f);
                    _velocity = Mathf.Lerp(_velocity, (p.y - _lastMoveY) / dt, 0.5f);
                    ApplyScroll();
                    _hintCell = -1;
                }

                _lastMoveY = p.y;
                _lastInputTime = now;
            }

            if (_pressing && !Input.GetMouseButton(0))
            {
                _pressing = false;
                if (_dragging)
                {
                    _dragging = false;
                    if (Mathf.Abs(PointerCanvas().y - _pressPos.y) > 80f || Mathf.Abs(_scroll - _pressScroll) > 80f) _swiped = true;
                    _settleTime = now;
                }
                else if (now - _pressTime < 0.6f)
                {
                    int cell = CellUnderPointer();
                    if (cell >= 0) Choose(cell);
                }
            }
        }

        private void UpdateScrollPhysics()
        {
            if (_pressing && _dragging) return;
            float dt = Time.deltaTime;
            if (Mathf.Abs(_velocity) > 1f)
            {
                _scroll += _velocity * dt;
                _velocity *= Mathf.Exp(-4f * dt);
                if (_scroll < 0f || _scroll > _scrollMax) _velocity *= Mathf.Exp(-20f * dt);
            }
            else
            {
                _velocity = 0f;
            }

            // spring back inside the limits
            float clamped = Mathf.Clamp(_scroll, 0f, _scrollMax);
            if (clamped != _scroll) _scroll = Mathf.Lerp(_scroll, clamped, 1f - Mathf.Exp(-12f * dt));
            if (Mathf.Abs(_scroll - clamped) < 0.5f) _scroll = clamped;
            ApplyScroll();
        }

        private int CellUnderPointer()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(_cells[i], Input.mousePosition, null)) return i;
            }

            return -1;
        }

        /// <summary>A random cell fully inside the visible gallery area (below the top bar).</summary>
        private int PickVisibleCell()
        {
            float top = TopBarBottom();
            float viewH = _canvasRect.rect.height;
            int count = 0;
            int pick = -1;
            for (int i = 0; i < _cells.Length; i++)
            {
                // cell centre measured from the canvas top
                float y = -_cells[i].anchoredPosition.y - _scroll;
                if (y - _cellSize * 0.5f < top || y + _cellSize * 0.5f > viewH) continue;
                count++;
                if (Random.Range(0, count) == 0) pick = i;
            }

            return pick >= 0 ? pick : 0;
        }

        // ------------------------------------------------------------------ choose / open

        private void Choose(int index)
        {
            if (_state != State.Gallery) return;
            _chosen = Mathf.Clamp(index, 0, _cells.Length - 1);
            PrepareMask(_chosen);
            if (_pictureGrey != null) _pictureGrey.sprite = _greySprites[_chosen];
            for (int i = 0; i < _spotColors.Length; i++) _spotColors[i].sprite = _colorSprites[_chosen];
            for (int i = 0; i < _spots.Length; i++) _spots[i].gameObject.SetActive(false);
            _spotsUsed = 0;
            if (_swipeText != null) _swipeText.SetActive(false);
            if (_tapText != null) _tapText.SetActive(false);
            SetButtonsVisible(false);
            if (_popup != null) _popup.gameObject.SetActive(true);
            if (_panel != null) _panel.localScale = _panelBaseScale * 0.6f;
            PlaySfx(_selectClip);
            if (_state == State.Gallery) SetState(State.Opening);
        }

        private void UpdateOpening(float now)
        {
            float t = Mathf.Clamp01((now - _stateTime) / _openDuration);
            SetDim(t * _dimAlpha);
            if (_panel != null) _panel.localScale = _panelBaseScale * Mathf.LerpUnclamped(0.6f, 1f, EaseOutBack(t));
            if (t >= 1f)
            {
                _lastInputTime = now - _hintIdleDelay; // show the tap hint right away
                if (_tapText != null) _tapText.SetActive(true);
                SetState(State.Paint);
            }
        }

        private void PrepareMask(int index)
        {
            int n = _maskSize * _maskSize;
            _opaque = new bool[n];
            _painted = new bool[n];
            _opaqueCount = 0;
            _paintedCount = 0;
            string m = index < _opaqueMasks.Length ? _opaqueMasks[index] : null;
            for (int i = 0; i < n; i++)
            {
                bool o = m != null && i < m.Length && m[i] == '1';
                _opaque[i] = o;
                if (o) _opaqueCount++;
            }

            if (_opaqueCount == 0)
            {
                for (int i = 0; i < n; i++) _opaque[i] = true;
                _opaqueCount = n;
            }
        }

        // ------------------------------------------------------------------ painting

        private void UpdatePaintInput(float now)
        {
            if (!Input.GetMouseButtonDown(0)) return;
            _lastInputTime = now;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_picture, Input.mousePosition, null, out local))
            {
                local = Vector2.zero;
            }

            Vector2 p = PaintTarget(local);
            DropBomb(p, now);
            if (_tapText != null) _tapText.SetActive(false);
            if (Progress() >= Mathf.Clamp01(_paintTarget)) SetState(State.Finishing);
        }

        private float Progress()
        {
            return _opaqueCount > 0 ? _paintedCount / (float)_opaqueCount : 1f;
        }

        /// <summary>Tap point when it is on an unpainted part of the building, else the nearest unpainted cell.</summary>
        private Vector2 PaintTarget(Vector2 local)
        {
            int cell = CellAt(local);
            if (cell >= 0 && _opaque[cell] && !_painted[cell]) return local;
            int best = NearestUnpainted(local);
            return best >= 0 ? CellCenter(best) : local;
        }

        private void DropBomb(Vector2 p, float now)
        {
            Vector2 size = _picture.rect.size;
            float radius = Mathf.Clamp(_paintRadius, 0.05f, 1f) * Mathf.Min(size.x, size.y);
            MarkPainted(p, radius);

            Bomb b = new Bomb();
            b.Start = now;
            b.Radius = radius;
            if (_spotsUsed < _spots.Length)
            {
                RectTransform spot = _spots[_spotsUsed++];
                spot.SetAsLastSibling();
                spot.anchoredPosition = p;
                spot.sizeDelta = Vector2.zero;
                RectTransform colorRect = _spotColors[_spotsUsed - 1].rectTransform;
                colorRect.sizeDelta = size;
                colorRect.anchoredPosition = -p;
                spot.gameObject.SetActive(true);
                b.Spot = spot;
            }

            if (_explosions.Length > 0)
            {
                int k = _fxNext++ % _explosions.Length;
                b.Explosion = _explosions[k];
                b.Smoke = k < _smokes.Length ? _smokes[k] : null;
                PlaceFx(b.Explosion, p, radius * 1.25f);
                PlaceFx(b.Smoke, p, radius * 1.1f);
            }

            _bombs.Add(b);
            PlaySfx(_paintClip);
        }

        private void PlaceFx(Image img, Vector2 p, float size)
        {
            if (img == null) return;
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition = p;
            rt.sizeDelta = new Vector2(size, size);
            rt.SetAsLastSibling();
            img.gameObject.SetActive(true);
        }

        private void UpdateBombs(float now)
        {
            for (int i = _bombs.Count - 1; i >= 0; i--)
            {
                Bomb b = _bombs[i];
                float t = now - b.Start;
                bool fxDone = AnimateFrames(b.Explosion, _explosionFrames, t, ExplosionFps);
                bool smokeDone = AnimateFrames(b.Smoke, _smokeFrames, t - 0.05f, SmokeFps);
                float g = Mathf.Clamp01((t - SpotDelay) / SpotGrow);
                if (b.Spot != null)
                {
                    float d = 2f * b.Radius * EaseOutBack(g);
                    b.Spot.sizeDelta = new Vector2(d, d);
                }

                if (fxDone && smokeDone && g >= 1f)
                {
                    if (b.Spot != null) b.Spot.sizeDelta = new Vector2(2f * b.Radius, 2f * b.Radius);
                    _bombs.RemoveAt(i);
                }
            }
        }

        /// <summary>Shows frame t*fps of the sequence; hides the image and returns true when finished.</summary>
        private static bool AnimateFrames(Image img, Sprite[] frames, float t, float fps)
        {
            if (img == null || frames == null || frames.Length == 0) return true;
            if (t < 0f)
            {
                if (img.gameObject.activeSelf) img.color = new Color(1f, 1f, 1f, 0f);
                return false;
            }

            int f = Mathf.FloorToInt(t * fps);
            if (f >= frames.Length)
            {
                if (img.gameObject.activeSelf) img.gameObject.SetActive(false);
                return true;
            }

            img.color = Color.white;
            if (img.sprite != frames[f]) img.sprite = frames[f];
            return false;
        }

        private void MarkPainted(Vector2 p, float radius)
        {
            float r2 = radius * radius;
            for (int i = 0; i < _opaque.Length; i++)
            {
                if (!_opaque[i] || _painted[i]) continue;
                if ((CellCenter(i) - p).sqrMagnitude <= r2)
                {
                    _painted[i] = true;
                    _paintedCount++;
                }
            }
        }

        private int CellAt(Vector2 local)
        {
            Vector2 size = _picture.rect.size;
            int x = Mathf.FloorToInt((local.x / size.x + 0.5f) * _maskSize);
            int row = Mathf.FloorToInt((0.5f - local.y / size.y) * _maskSize);
            if (x < 0 || row < 0 || x >= _maskSize || row >= _maskSize) return -1;
            return row * _maskSize + x;
        }

        private Vector2 CellCenter(int index)
        {
            Vector2 size = _picture.rect.size;
            int x = index % _maskSize;
            int row = index / _maskSize;
            return new Vector2(((x + 0.5f) / _maskSize - 0.5f) * size.x, (0.5f - (row + 0.5f) / _maskSize) * size.y);
        }

        private int NearestUnpainted(Vector2 p)
        {
            int best = -1;
            float bestD = float.MaxValue;
            for (int i = 0; i < _opaque.Length; i++)
            {
                if (!_opaque[i] || _painted[i]) continue;
                float d = (CellCenter(i) - p).sqrMagnitude;
                if (d < bestD)
                {
                    bestD = d;
                    best = i;
                }
            }

            return best;
        }

        /// <summary>Hint spot: the unpainted cell nearest to the centre of the unpainted part.</summary>
        private Vector2 HintPoint()
        {
            Vector2 sum = Vector2.zero;
            int n = 0;
            for (int i = 0; i < _opaque.Length; i++)
            {
                if (!_opaque[i] || _painted[i]) continue;
                sum += CellCenter(i);
                n++;
            }

            if (n == 0) return Vector2.zero;
            int best = NearestUnpainted(sum / n);
            return best >= 0 ? CellCenter(best) : sum / n;
        }

        // ------------------------------------------------------------------ end

        private void OnRoundEnded()
        {
            if (_state == State.End) return;
            if (_chosen < 0)
            {
                // timeout in the gallery: open a random building straight away
                Choose(PickVisibleCell());
            }

            if (_popup != null) _popup.gameObject.SetActive(true);
            SetDim(_dimAlpha);
            if (_panel != null) _panel.localScale = _panelBaseScale;
            if (_tapText != null) _tapText.SetActive(false);
            if (_swipeText != null) _swipeText.SetActive(false);
            SetButtonsVisible(true);
            PlaySfx(_finishClip);
            _endTime = Time.time;
            SetState(State.End);
        }

        private void AnimateEnd(float now)
        {
            float t = now - _endTime;
            if (_choiceButtons == null) return;
            for (int i = 0; i < _choiceButtons.Length; i++)
            {
                if (_choiceButtons[i] == null) continue;
                // staggered pop-in, then a gentle pulse
                float k = Mathf.Clamp01((t - i * 0.12f) / 0.3f);
                float s = EaseOutBack(k);
                if (k >= 1f) s = 1f + Mathf.Sin((t - i * 0.12f - 0.3f) * 5f) * 0.04f;
                _choiceButtons[i].localScale = _buttonBaseScales[i] * s;
            }
        }

        private void SetButtonsVisible(bool visible)
        {
            if (_choiceButtons == null) return;
            for (int i = 0; i < _choiceButtons.Length; i++)
            {
                if (_choiceButtons[i] == null) continue;
                _choiceButtons[i].gameObject.SetActive(visible);
                _choiceButtons[i].localScale = visible ? Vector3.zero : _buttonBaseScales[i];
            }
        }

        // ------------------------------------------------------------------ hand

        private void UpdateHand(float now)
        {
            if (_hand == null) return;
            bool show = false;
            bool tapAnim = true;
            switch (_state)
            {
                case State.Gallery:
                    if (_pressing) break;
                    if (!_swiped)
                    {
                        // swipe up demo from the authored position
                        show = true;
                        tapAnim = false;
                        float cycle = (now - _stateTime) % (_swipeDuration + 0.4f);
                        float k = Mathf.Clamp01(cycle / _swipeDuration);
                        float e = k * k * (3f - 2f * k);
                        _hand.anchoredPosition = _handBasePos + new Vector2(0f, Mathf.Lerp(-0.5f, 0.5f, e) * _swipeDistance);
                        SetHandAlpha(k < 0.85f ? 1f : Mathf.Lerp(1f, 0f, (k - 0.85f) / 0.15f));
                        if (_handFrames != null && _handFrames.Length > 0) _handImage.sprite = _handFrames[0];
                    }
                    else if (now - _settleTime > 0.35f && Mathf.Abs(_velocity) < 60f)
                    {
                        if (_hintCell < 0) _hintCell = PickVisibleCell();
                        show = true;
                        RectTransform cell = _cells[_hintCell];
                        _hand.position = cell.TransformPoint(new Vector3(0f, 0f, 0f));
                    }

                    break;

                case State.Paint:
                    if (now - _lastInputTime >= _hintIdleDelay && _bombs.Count == 0)
                    {
                        show = true;
                        _hand.position = _picture.TransformPoint(HintPoint());
                        if (_tapText != null && !_tapText.activeSelf && _spotsUsed == 0) _tapText.SetActive(true);
                    }

                    break;
            }

            if (_hand.gameObject.activeSelf != show) _hand.gameObject.SetActive(show);
            if (!show) return;
            float scale = 1f;
            if (tapAnim)
            {
                SetHandAlpha(1f);
                if (_handFrames != null && _handFrames.Length > 1)
                {
                    int f = Mathf.FloorToInt(now * _handFps) % _handFrames.Length;
                    _handImage.sprite = _handFrames[f];
                }
                else
                {
                    // single static hand sprite: press motion by scale (shrinks toward the fingertip pivot)
                    if (_handFrames != null && _handFrames.Length == 1) _handImage.sprite = _handFrames[0];
                    scale = Mathf.Lerp(0.82f, 1f, Mathf.Abs(Mathf.Sin(now * _handTapSpeed)));
                }
            }

            _hand.localScale = _handBaseScale * scale;
        }

        private void SetHandAlpha(float a)
        {
            if (_handImage != null) _handImage.color = new Color(1f, 1f, 1f, a);
        }

        // ------------------------------------------------------------------ misc

        private void HideFx()
        {
            for (int i = 0; i < _explosions.Length; i++) _explosions[i].gameObject.SetActive(false);
            for (int i = 0; i < _smokes.Length; i++) _smokes[i].gameObject.SetActive(false);
            for (int i = 0; i < _spots.Length; i++) _spots[i].gameObject.SetActive(false);
            if (_hand != null) _hand.gameObject.SetActive(false);
        }

        private void SetDim(float a)
        {
            if (_dim == null) return;
            Color c = _dim.color;
            c.a = a;
            _dim.color = c;
            bool on = a > 0.001f;
            if (_dim.gameObject.activeSelf != on) _dim.gameObject.SetActive(on);
        }

        private void OnPauseChanged(bool paused)
        {
            if (_sfx != null) _sfx.mute = paused;
            if (_music != null) _music.mute = paused;
        }

        private void PlaySfx(AudioClip clip)
        {
            if (_sfx != null && clip != null) _sfx.PlayOneShot(clip);
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
