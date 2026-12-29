using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlastTNT
{
    /// <summary>
    /// Blast TNT playable.
    /// 1. A hand shows the player to tap the TNT stacked on the stand in front of the cannon.
    /// 2. Each tap fires one ball at the tapped point; hit TNT (and every block it was holding up) falls,
    ///    explodes on the ground and kills the monsters around it.
    /// 3. Three rounds with different layouts. Out of balls with TNT left → FAIL. A monster reaching the
    ///    cannon → FAIL. All rounds cleared → WIN. Every end goes through <see cref="BlastFlow.EndGame"/>.
    /// Critical flow runs from Update with plain SetActive (no tweens) — see Luna pitfalls.
    /// </summary>
    public class BlastGame : MonoBehaviour
    {
        private enum State { Intro, Play, RoundClear, Finishing, End }

        private enum Result { None, Win, Fail, TimeUp, Cta }

        [SerializeField, LunaPlaygroundField("Balls", 2, "01 Gameplay")]
        private int _ballCount = 20;

        [SerializeField, LunaPlaygroundField("Refill Balls Each Round", 3, "01 Gameplay")]
        private bool _refillEachRound = false;

        [SerializeField, LunaPlaygroundField("Monster Speed (blocks per second)", 4, "01 Gameplay")]
        private float _monsterSpeed = 0.7f;

        [SerializeField, LunaPlaygroundField("Monsters On Field (round 1)", 5, "01 Gameplay")]
        private int _monstersFirstRound = 3;

        [SerializeField, LunaPlaygroundField("Extra Monsters Per Round", 6, "01 Gameplay")]
        private int _monstersPerRoundStep = 1;

        [SerializeField, LunaPlaygroundField("Explosion Radius (blocks)", 7, "01 Gameplay")]
        private float _explosionRadius = 3.2f;

        [SerializeField, LunaPlaygroundField("Hand Delay (seconds)", 1, "03 Tutorial")]
        private float _handDelay = 0.4f;

        [SerializeField, LunaPlaygroundField("Idle Hint (seconds)", 2, "03 Tutorial")]
        private float _idleHint = 3.5f;

        [SerializeField, LunaPlaygroundField("End Card Delay (seconds)", 1, "05 End Card")]
        private float _endCardDelay = 1.2f;

        [SerializeField, LunaPlaygroundField("Music Volume (0-1)", 1, "06 Audio & FX")]
        private float _musicVolume = 0.7f;

        [SerializeField, LunaPlaygroundField("Camera Shake (0-2)", 2, "06 Audio & FX")]
        private float _shakeStrength = 1f;

        [Header("Rounds")]
        [Tooltip("Layout index (TntStack.Layouts) for each round")]
        [SerializeField] private int[] _roundLayouts = { 0, 1, 2 };
        [SerializeField] private float _roundClearPause = 1.1f;
        [SerializeField] private float _failGrace = 0.6f;

        [Header("World")]
        [SerializeField] private BlastFlow _flow;
        [SerializeField] private BlastLayout _layout;
        [SerializeField] private TntStack _stack;
        [SerializeField] private Cannon _cannon;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform[] _ballPool;
        [SerializeField] private float _ballSpeed = 30f;
        [SerializeField] private float _ballArc = 0.5f;
        [SerializeField] private float _shotCooldown = 0.2f;
        [Tooltip("Ball size (world units) when it leaves the barrel")]
        [SerializeField] private float _ballStartScale = 0.4f;
        [Tooltip("Ball size when it reaches the target (it shrinks during the flight)")]
        [SerializeField] private float _ballEndScale = 0.22f;

        [Header("Monsters")]
        [SerializeField] private Mob[] _mobPool;
        [SerializeField] private Mob _towerSkeleton;
        [SerializeField] private float _reachDistance = 2.3f;
        [SerializeField] private Vector2 _spawnNearZ = new Vector2(6.5f, 9f);
        [SerializeField] private Vector2 _spawnFarZ = new Vector2(13f, 16f);
        [SerializeField] private Vector2 _spawnX = new Vector2(2.6f, 6.5f);
        [SerializeField] private float _spawnInterval = 2.4f;
        [SerializeField] private int _spawnNearCount = 2;
        [SerializeField] private float _killForce = 5f;

        [Header("FX")]
        [SerializeField] private FxPool _explosionFx;
        [SerializeField] private FxPool _puffFx;
        [SerializeField] private FxPool _smokeFx;

        [Header("UI")]
        [SerializeField] private RectTransform _canvasRect;
        [SerializeField] private RectTransform _hand;
        [SerializeField] private GameObject _tip;
        [SerializeField] private GameObject _hud;
        [SerializeField] private TMP_Text _ballText;
        [SerializeField] private RectTransform _ballCounter;
        [SerializeField] private TMP_Text _roundText;
        [SerializeField] private RectTransform _banner;
        [SerializeField] private TMP_Text _bannerText;
        [SerializeField] private RectTransform _ctaButton;
        [SerializeField] private GameObject _dangerOverlay;
        [SerializeField] private GameObject _endcard;
        [SerializeField] private GameObject _winLogo;
        [SerializeField] private GameObject _failLogo;
        [SerializeField] private GameObject _timeLogo;
        [SerializeField] private RectTransform _endButton;
        [SerializeField] private TMP_Text _endKillsText;
        [SerializeField] private TMP_Text _endRoundText;
        [SerializeField] private TMP_Text _endBallsText;

        [Header("Audio")]
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _sfx;
        [SerializeField] private AudioClip _shootClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _boomClip;
        [SerializeField] private AudioClip _mobDeathClip;
        [SerializeField] private AudioClip _roundClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField] private AudioClip _failClip;

        private class Shot
        {
            public Transform Ball;
            public Vector3 From;
            public Vector3 To;
            public float Time;
            public float Duration;
            public int Cell;
            public bool Flying;
            public bool Loose;
            public Vector3 Velocity;
            public float Life;
        }

        private State _state = State.Intro;
        private Result _result = Result.None;
        private int _round;
        private int _ballsLeft;
        private int _kills;
        private float _stateTime;
        private float _lastTapTime;
        private float _lastShotTime = -10f;
        private float _failTimer;
        private bool _firstShot;
        private bool _paused;
        private bool _endcardShown;
        private float _spawnTimer;
        private int _spawnSide;
        private int _shotsInFlight;
        private Vector3 _counterBaseScale = Vector3.one;
        private Vector3 _handBaseScale = Vector3.one;
        private Vector3 _endButtonBaseScale = Vector3.one;
        private Vector3 _bannerBaseScale = Vector3.one;
        private float _counterPunch;
        private float _bannerTime = -10f;
        private float _bannerDuration;
        private readonly List<Shot> _shots = new List<Shot>();

        // ------------------------------------------------------------------ setup

        private void Awake()
        {
            if (_camera == null) _camera = Camera.main;
            if (_ballCounter != null) _counterBaseScale = _ballCounter.localScale;
            if (_hand != null) _handBaseScale = _hand.localScale;
            if (_endButton != null) _endButtonBaseScale = _endButton.localScale;
            if (_banner != null) _bannerBaseScale = _banner.localScale;
            for (int i = 0; i < _ballPool.Length; i++)
            {
                Shot s = new Shot();
                s.Ball = _ballPool[i];
                s.Ball.gameObject.SetActive(false);
                _shots.Add(s);
            }
        }

        private void OnEnable()
        {
            if (_flow != null)
            {
                _flow.RoundEnded += OnFlowEnded;
                _flow.PauseChanged += OnPauseChanged;
            }
        }

        private void OnDisable()
        {
            if (_flow != null)
            {
                _flow.RoundEnded -= OnFlowEnded;
                _flow.PauseChanged -= OnPauseChanged;
            }
        }

        private void Start()
        {
            Mob.Frozen = false;
            for (int i = 0; i < _mobPool.Length; i++) _mobPool[i].gameObject.SetActive(false);
            if (_towerSkeleton != null) _towerSkeleton.Idle();

            _stack.Landed = OnTntLanded;
            _stack.PickTarget = PickTarget;
            _ballsLeft = Mathf.Max(1, _ballCount);
            _round = 0;
            _stack.Build(LayoutFor(0));

            if (_endcard != null) _endcard.SetActive(false);
            if (_hud != null) _hud.SetActive(true);
            if (_dangerOverlay != null) _dangerOverlay.SetActive(false);
            SetHand(false);
            if (_music != null)
            {
                _music.volume = Mathf.Clamp01(_musicVolume);
                _music.Play();
            }

            StartRoundMonsters(0, true);
            ShowBanner("ROUND 1/" + RoundCount, 1.4f);
            UpdateHud();
            _state = State.Intro;
            _stateTime = Time.time;
            _lastTapTime = Time.time;
        }

        private int RoundCount { get { return Mathf.Max(1, _roundLayouts.Length); } }

        private int LayoutFor(int round)
        {
            if (_roundLayouts == null || _roundLayouts.Length == 0) return 0;
            return _roundLayouts[Mathf.Clamp(round, 0, _roundLayouts.Length - 1)];
        }

        // ------------------------------------------------------------------ main loop

        private void Update()
        {
            if (_paused) return;
            float now = Time.time;

            // corner DOWNLOAD works in every state (play, round change, end card): straight to the store
            bool ctaTap = Input.GetMouseButtonDown(0) && IsOver(_ctaButton);
            if (ctaTap) OnCtaPressed();

            switch (_state)
            {
                case State.Intro:
                case State.Play:
                    if (!ctaTap) HandleInput(now);
                    if (_state == State.Play) UpdatePlay(now);
                    break;
                case State.RoundClear:
                    if (now - _stateTime >= _roundClearPause) NextRound();
                    break;
                case State.Finishing:
                    if (!_endcardShown && now - _stateTime >= _endCardDelay) ShowEndcard();
                    break;
                case State.End:
                    break;
            }

            UpdateShots(Time.deltaTime);
            UpdateMobs(now);
            UpdateHand(now);
            AnimateUi(now);
        }

        private void HandleInput(float now)
        {
            if (!Input.GetMouseButtonDown(0)) return;
            _lastTapTime = now;
            if (_stack.Spawning || now - _lastShotTime < _shotCooldown || _ballsLeft <= 0) return;
            Fire(Input.mousePosition);
            if (_state == State.Intro)
            {
                _state = State.Play;
                _stateTime = now;
                StartMobsWalking();
            }
        }

        private void UpdatePlay(float now)
        {
            // keep the field busy: a new monster walks in whenever there is room for one
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = _spawnInterval;
                if (AliveMobs() < MaxMobs(_round)) SpawnMob(false);
            }

            if (_stack.Spawning) return;
            bool settled = _stack.FallingCount == 0 && _shotsInFlight == 0;
            if (_stack.Remaining == 0 && settled)
            {
                RoundCleared();
                return;
            }

            if (_ballsLeft <= 0 && settled && _stack.Remaining > 0)
            {
                _failTimer += Time.deltaTime;
                if (_failTimer >= _failGrace) Finish(Result.Fail);
            }
            else
            {
                _failTimer = 0f;
            }
        }

        // ------------------------------------------------------------------ shooting

        private void Fire(Vector3 screen)
        {
            Shot shot = null;
            for (int i = 0; i < _shots.Count; i++)
            {
                if (!_shots[i].Flying && !_shots[i].Loose)
                {
                    shot = _shots[i];
                    break;
                }
            }

            if (shot == null) return;
            Ray ray = _camera.ScreenPointToRay(screen);
            int cell;
            Vector3 hit;
            Vector3 target;
            if (_stack.Raycast(ray, out cell, out hit))
            {
                target = hit;
            }
            else
            {
                cell = -1;
                float stackZ = _stack.transform.position.z;
                float dz = ray.direction.z;
                float t = dz > 0.01f ? (stackZ - ray.origin.z) / dz : 15f;
                target = ray.origin + ray.direction * Mathf.Clamp(t, 2f, 40f);
                if (target.y < 0.3f) target.y = 0.3f;
            }

            _cannon.AimAt(target, true);
            _cannon.Fire();
            Vector3 from = _cannon.MuzzlePosition;
            shot.From = from;
            shot.To = target;
            shot.Cell = cell;
            shot.Time = 0f;
            shot.Duration = Mathf.Clamp(Vector3.Distance(from, target) / _ballSpeed, 0.12f, 0.5f);
            shot.Flying = true;
            shot.Loose = false;
            shot.Ball.position = from;
            shot.Ball.localScale = Vector3.one * _ballStartScale;
            shot.Ball.gameObject.SetActive(true);
            _shotsInFlight++;

            _ballsLeft--;
            _lastShotTime = Time.time;
            _firstShot = true;
            _counterPunch = 1f;
            UpdateHud();
            PlaySfx(_shootClip);
            if (_smokeFx != null) _smokeFx.Play(from + _cannon.MuzzleForward * 0.2f, 0.8f);
            Shake(0.25f);
        }

        private void UpdateShots(float dt)
        {
            for (int i = 0; i < _shots.Count; i++)
            {
                Shot s = _shots[i];
                if (s.Flying)
                {
                    s.Time += dt;
                    float t = Mathf.Clamp01(s.Time / s.Duration);
                    Vector3 p = Vector3.Lerp(s.From, s.To, t) + Vector3.up * (_ballArc * 4f * t * (1f - t));
                    s.Ball.position = p;
                    s.Ball.localScale = Vector3.one * Mathf.Lerp(_ballStartScale, _ballEndScale, t);
                    s.Ball.Rotate(720f * dt, 0f, 0f, Space.Self);
                    if (t >= 1f) Arrive(s);
                }
                else if (s.Loose)
                {
                    s.Life += dt;
                    s.Velocity.y -= 22f * dt;
                    Vector3 p = s.Ball.position + s.Velocity * dt;
                    if (p.y < 0.3f)
                    {
                        p.y = 0.3f;
                        s.Velocity = new Vector3(s.Velocity.x * 0.5f, Mathf.Abs(s.Velocity.y) * 0.35f, s.Velocity.z * 0.5f);
                    }

                    s.Ball.position = p;
                    if (s.Life > 1.1f)
                    {
                        float k = Mathf.Clamp01((s.Life - 1.1f) / 0.25f);
                        s.Ball.localScale = Vector3.one * (_ballEndScale * (1f - k));
                        if (k >= 1f)
                        {
                            s.Loose = false;
                            s.Ball.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        private void Arrive(Shot s)
        {
            s.Flying = false;
            _shotsInFlight = Mathf.Max(0, _shotsInFlight - 1);
            Vector3 dir = (s.To - s.From).normalized;
            if (s.Cell >= 0 && _stack.IsAlive(s.Cell))
            {
                _stack.Hit(s.Cell, dir, s.To);
                PlaySfx(_hitClip);
                if (_puffFx != null) _puffFx.Play(s.To, 0.6f);
                // drop off the block
                s.Velocity = new Vector3(dir.x, 0f, dir.z) * 0.8f + Vector3.up * 1.5f;
            }
            else
            {
                // missed (or the block already fell): keep flying
                s.Velocity = dir * _ballSpeed * 0.6f;
            }

            s.Loose = true;
            s.Life = 0f;
        }

        // ------------------------------------------------------------------ TNT / explosions

        private void OnTntLanded(Vector3 ground)
        {
            if (_explosionFx != null) _explosionFx.Play(ground + Vector3.up * 0.6f, 1f);
            PlaySfx(_boomClip);
            Shake(0.7f);
            if (_state == State.Finishing || _state == State.End) return;
            bool killed = false;
            float r2 = _explosionRadius * _explosionRadius;
            for (int i = 0; i < _mobPool.Length; i++)
            {
                Mob m = _mobPool[i];
                if (!m.Alive) continue;
                Vector3 d = m.transform.position - ground;
                d.y = 0f;
                if (d.sqrMagnitude > r2) continue;
                m.Kill(ground, _killForce);
                _kills++;
                killed = true;
            }

            if (killed) PlaySfx(_mobDeathClip);
        }

        /// <summary>Spread falling TNT over the monsters (fewest claims first, then nearest).</summary>
        private Vector3 PickTarget(Vector3 from, int seed)
        {
            Mob best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < _mobPool.Length; i++)
            {
                Mob m = _mobPool[i];
                if (!m.Alive || !m.gameObject.activeSelf) continue;
                Vector3 d = m.transform.position - from;
                d.y = 0f;
                float dist = d.magnitude;
                if (dist > 11f) continue;
                float score = m.Claims * 6f + dist;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = m;
                }
            }

            if (best != null)
            {
                best.Claims++;
                Vector3 lead = best.Walking ? best.transform.forward * (_monsterSpeed * 0.6f) : Vector3.zero;
                return best.transform.position + lead + new Vector3(Random.Range(-0.5f, 0.5f), 0f, Random.Range(-0.5f, 0.5f));
            }

            return from + new Vector3(Random.Range(-3.5f, 3.5f), 0f, Random.Range(1.5f, 4f));
        }

        // ------------------------------------------------------------------ monsters

        private int MaxMobs(int round)
        {
            return Mathf.Max(1, _monstersFirstRound + round * _monstersPerRoundStep);
        }

        private int AliveMobs()
        {
            int n = 0;
            for (int i = 0; i < _mobPool.Length; i++)
            {
                if (_mobPool[i].Alive) n++;
            }

            return n;
        }

        private void StartRoundMonsters(int round, bool idle)
        {
            int near = Mathf.Min(_spawnNearCount, MaxMobs(round) - AliveMobs());
            for (int i = 0; i < near; i++) SpawnMob(true);
            _spawnTimer = _spawnInterval * 0.5f;
            if (idle)
            {
                for (int i = 0; i < _mobPool.Length; i++)
                {
                    if (_mobPool[i].Alive) _mobPool[i].StopWalking();
                }
            }
        }

        private void StartMobsWalking()
        {
            for (int i = 0; i < _mobPool.Length; i++)
            {
                Mob m = _mobPool[i];
                if (m.Alive) m.Walk(TargetFor(m.transform.position), _monsterSpeed);
            }
        }

        private void SpawnMob(bool near)
        {
            // rotate through the kinds so every wave mixes zombies, creepers and skeletons
            Mob mob = null;
            int kindWanted = (_spawnSide / 2) % 3;
            for (int pass = 0; pass < 2 && mob == null; pass++)
            {
                for (int i = 0; i < _mobPool.Length; i++)
                {
                    Mob m = _mobPool[i];
                    if (m.gameObject.activeSelf) continue;
                    if (pass == 0 && (int)m.Kind != kindWanted) continue;
                    mob = m;
                    break;
                }
            }

            if (mob == null) return;
            float side = (_spawnSide % 2 == 0) ? -1f : 1f;
            _spawnSide++;
            Vector2 zr = near ? _spawnNearZ : _spawnFarZ;
            Vector3 p = new Vector3(side * Random.Range(_spawnX.x, _spawnX.y), 0f, Random.Range(zr.x, zr.y));
            mob.Spawn(p, TargetFor(p), _monsterSpeed);
            if (_puffFx != null) _puffFx.Play(p + Vector3.up * 0.8f, 1f);
        }

        private Vector3 TargetFor(Vector3 from)
        {
            Vector3 c = _cannon.transform.position;
            return new Vector3(c.x + Mathf.Sign(from.x) * 0.9f, 0f, c.z);
        }

        private void UpdateMobs(float now)
        {
            bool danger = false;
            Vector3 c = _cannon.transform.position;
            for (int i = 0; i < _mobPool.Length; i++)
            {
                Mob m = _mobPool[i];
                if (!m.gameObject.activeSelf) continue;
                if (m.DeathFinished)
                {
                    if (_puffFx != null) _puffFx.Play(m.transform.position + Vector3.up * 0.6f, 1.2f);
                    m.Hide();
                    continue;
                }

                if (!m.Alive) continue;
                float dz = m.transform.position.z - c.z;
                if (dz < _reachDistance + 4f) danger = true;
                if (_state == State.Play && m.Walking && dz <= _reachDistance)
                {
                    m.Attack();
                    Finish(Result.Fail);
                }
            }

            // release the TNT claims when nothing is falling
            if (_stack.FallingCount == 0)
            {
                for (int i = 0; i < _mobPool.Length; i++) _mobPool[i].Claims = 0;
            }

            if (_dangerOverlay != null)
            {
                bool show = danger && _state == State.Play && Mathf.Repeat(now * 2.5f, 1f) < 0.6f;
                if (_dangerOverlay.activeSelf != show) _dangerOverlay.SetActive(show);
            }
        }

        // ------------------------------------------------------------------ rounds / end

        private void RoundCleared()
        {
            _state = State.RoundClear;
            _stateTime = Time.time;
            SetHand(false);
            PlaySfx(_roundClip);
            bool last = _round + 1 >= RoundCount;
            if (last)
            {
                Finish(Result.Win);
                return;
            }

            ShowBanner("GREAT!", 1f);
        }

        private void NextRound()
        {
            _round++;
            if (_refillEachRound) _ballsLeft = Mathf.Max(1, _ballCount);
            _stack.Build(LayoutFor(_round));
            StartRoundMonsters(_round, false);
            ShowBanner("ROUND " + (_round + 1) + "/" + RoundCount, 1.2f);
            UpdateHud();
            _state = State.Play;
            _stateTime = Time.time;
            _lastTapTime = Time.time;
            _failTimer = 0f;
        }

        private void Finish(Result result)
        {
            if (_result != Result.None) return;
            _result = result;
            EnterFinishing();
            _flow.EndGame();
        }

        private void OnFlowEnded()
        {
            // time-out or in-game CTA (win / fail already set the result before calling EndGame)
            if (_result != Result.None) return;
            _result = _flow.TimedOut ? Result.TimeUp : Result.Cta;
            EnterFinishing();
            if (_result == Result.Cta)
            {
                // corner PLAY NOW: the store opens straight away, no end card
                _endcardShown = true;
                _state = State.End;
            }
        }

        private void EnterFinishing()
        {
            _state = State.Finishing;
            _stateTime = Time.time;
            SetHand(false);
            if (_dangerOverlay != null) _dangerOverlay.SetActive(false);
            for (int i = 0; i < _mobPool.Length; i++)
            {
                Mob m = _mobPool[i];
                if (!m.Alive) continue;
                if (_result == Result.Win)
                {
                    m.Kill(m.transform.position + m.transform.forward, _killForce * 0.6f);
                    _kills++;
                }
                else if (_result != Result.Fail) m.StopWalking();
            }

            if (_result == Result.Win)
            {
                ShowBanner("VICTORY!", 1.4f);
                PlaySfx(_winClip);
            }
            else if (_result == Result.Fail)
            {
                ShowBanner(_ballsLeft <= 0 ? "OUT OF BALLS!" : "THEY GOT YOU!", 1.4f);
                PlaySfx(_failClip);
                Shake(1f);
            }
            else if (_result == Result.TimeUp)
            {
                ShowBanner("TIME UP!", 1.4f);
                PlaySfx(_failClip);
            }
        }

        private void ShowEndcard()
        {
            _endcardShown = true;
            _state = State.End;
            if (_hud != null) _hud.SetActive(false);
            if (_banner != null) _banner.gameObject.SetActive(false);
            if (_winLogo != null) _winLogo.SetActive(_result == Result.Win);
            if (_failLogo != null) _failLogo.SetActive(_result == Result.Fail);
            if (_timeLogo != null) _timeLogo.SetActive(_result == Result.TimeUp);
            if (_endKillsText != null) _endKillsText.text = _kills.ToString();
            if (_endRoundText != null) _endRoundText.text = (_round + 1) + "/" + RoundCount;
            if (_endBallsText != null) _endBallsText.text = _ballsLeft.ToString();
            if (_endcard != null) _endcard.SetActive(true);
            _stateTime = Time.time;
        }

        private void OnCtaPressed()
        {
            _flow.CtaPressed();
        }

        private void OnPauseChanged(bool paused)
        {
            _paused = paused;
            Mob.Frozen = paused;
            _stack.SetPaused(paused);
            _cannon.SetPaused(paused);
            if (_explosionFx != null) _explosionFx.SetPaused(paused);
            if (_puffFx != null) _puffFx.SetPaused(paused);
            if (_smokeFx != null) _smokeFx.SetPaused(paused);
            if (_music != null) _music.mute = paused;
            if (_sfx != null) _sfx.mute = paused;
        }

        // ------------------------------------------------------------------ tutorial / UI

        private void UpdateHand(float now)
        {
            bool show = false;
            Vector3 world = Vector3.zero;
            if (_state == State.Intro)
            {
                show = !_stack.Spawning && now - _stateTime >= _handDelay;
            }
            else if (_state == State.Play)
            {
                show = !_stack.Spawning && now - _lastTapTime >= _idleHint && _ballsLeft > 0;
            }

            if (show) show = _stack.HintCell(out world);
            SetHand(show);
            if (!show || _hand == null || _canvasRect == null) return;

            if (_state == State.Intro && !_firstShot) _cannon.AimAt(world, false);
            Vector3 vp = _camera.WorldToViewportPoint(world);
            if (vp.z <= 0f) return;
            Vector2 size = _canvasRect.rect.size;
            _hand.anchoredPosition = new Vector2(vp.x * size.x, vp.y * size.y);
            float tap = Mathf.Abs(Mathf.Sin(now * 4f));
            _hand.localScale = _handBaseScale * Mathf.Lerp(0.85f, 1f, tap);
        }

        private void SetHand(bool visible)
        {
            if (_hand != null && _hand.gameObject.activeSelf != visible) _hand.gameObject.SetActive(visible);
            bool tip = visible && !_firstShot;
            if (_tip != null && _tip.activeSelf != tip) _tip.SetActive(tip);
        }

        private void UpdateHud()
        {
            if (_ballText != null) _ballText.text = _ballsLeft.ToString();
            if (_roundText != null) _roundText.text = "ROUND " + (_round + 1) + "/" + RoundCount;
        }

        private void ShowBanner(string text, float duration)
        {
            if (_banner == null) return;
            if (_bannerText != null) _bannerText.text = text;
            _bannerTime = Time.time;
            _bannerDuration = duration;
            _banner.gameObject.SetActive(true);
        }

        private void AnimateUi(float now)
        {
            if (_ballCounter != null)
            {
                _counterPunch = Mathf.MoveTowards(_counterPunch, 0f, Time.deltaTime * 5f);
                _ballCounter.localScale = _counterBaseScale * (1f + _counterPunch * 0.15f);
            }

            if (_banner != null && _banner.gameObject.activeSelf)
            {
                float t = now - _bannerTime;
                if (t > _bannerDuration && _state != State.Finishing)
                {
                    _banner.gameObject.SetActive(false);
                }
                else
                {
                    float pop = t < 0.18f ? Mathf.Lerp(0.3f, 1.12f, t / 0.18f) : (t < 0.3f ? Mathf.Lerp(1.12f, 1f, (t - 0.18f) / 0.12f) : 1f);
                    _banner.localScale = _bannerBaseScale * pop;
                }
            }

            if (_state == State.End)
            {
                float t = now - _stateTime;
                if (_endButton != null) _endButton.localScale = _endButtonBaseScale * (1f + Mathf.Sin(t * 5f) * 0.06f);
            }
        }

        private bool IsOver(RectTransform rt)
        {
            if (rt == null || !rt.gameObject.activeInHierarchy) return false;
            return RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition, null);
        }

        private void Shake(float amount)
        {
            if (_layout != null) _layout.Shake(amount * _shakeStrength);
        }

        private void PlaySfx(AudioClip clip)
        {
            if (_sfx != null && clip != null) _sfx.PlayOneShot(clip);
        }
    }
}
