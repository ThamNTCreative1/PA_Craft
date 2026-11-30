using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Playable.TowerShoot
{
    /// <summary>
    /// Luồng chơi "Tower Shoot":
    ///  1. Nhân vật vác bazooka đứng trước tháp Jenga cầu vồng. Bàn tay + chữ hướng dẫn chỉ nút bắn.
    ///  2. Mỗi lần chạm nút bắn → 1 quả rocket bay vào tháp: nổ, khối bị đẩy lùi, mảnh vụn văng, tháp nghiêng dần.
    ///  3. Phát thứ _shotsToTopple (Luna field, mặc định 10) trúng tháp → tháp đổ → end card → chạm để CTA.
    ///  4. Hết End Time của GameManager (15s) mà chưa đổ → end card "TIME'S UP!" (GameManager tự mở store sau 1s).
    /// Nút Download luôn mở store.
    /// </summary>
    public sealed class TowerShootController : MonoBehaviour
    {
        private enum State { Playing, Collapsing, Ended }

        [Header("Refs")]
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private ShooterCamera _camera;
        [SerializeField] private TowerShootHud _hud;
        [SerializeField] private Button _shootButton;
        [SerializeField] private Button _downloadButton;
        [SerializeField] private JengaTower _tower;
        [Tooltip("Súng — giật lùi khi bắn.")]
        [SerializeField] private Transform _gun;
        [Tooltip("Gốc nhân vật (chân) — giật lùi + ngả người ra sau mỗi phát bắn.")]
        [SerializeField] private Transform _character;
        [SerializeField] private Transform _muzzle;
        [Tooltip("Rocket mẫu (inactive trong scene) — nhân bản mỗi lần bắn.")]
        [SerializeField] private Rocket _rocketTemplate;

        [Header("Gameplay")]
        [LunaPlaygroundField("Shots To Topple", 1, "Gameplay")]
        [SerializeField] private int _shotsToTopple = 10;
        [SerializeField] private float _fireCooldown = 0.16f;
        [SerializeField] private float _rocketSpeed = 42f;
        [SerializeField] private float _rocketArc = 0.6f;
        [SerializeField] private float _endCardDelay = 2f;
        [Tooltip("Không bắn trong bấy nhiêu giây thì hiện lại hướng dẫn.")]
        [SerializeField] private float _idleHintDelay = 2.5f;
        [SerializeField] private float _collapseForce = 9f;

        [Header("Recoil")]
        [SerializeField] private Vector3 _gunKick = new Vector3(0f, 0.05f, -0.28f);
        [Tooltip("Độ (trục X âm = nòng hếch lên).")]
        [SerializeField] private float _gunPitch = -12f;
        [SerializeField] private float _bodyKick = 0.14f;
        [Tooltip("Độ ngả người ra sau (quanh chân).")]
        [SerializeField] private float _bodyLean = 7f;
        [SerializeField] private float _recoilDuration = 0.3f;

        [Header("FX")]
        [SerializeField] private GameObject _muzzleFx;
        [SerializeField] private float _muzzleFxScale = 0.4f;
        [SerializeField] private GameObject _hitFx;
        [SerializeField] private GameObject _collapseFx;
        [SerializeField] private GameObject _dustFx;

        [Header("Audio")]
        [SerializeField] private AudioClip _fireClip;
        [SerializeField] private AudioClip _whooshClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _blockClip;
        [SerializeField] private AudioClip _collapseClip;
        [SerializeField] private AudioClip _crumbleClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField] private AudioClip _cheerClip;
        [SerializeField] private AudioClip _timeUpClip;
        [SerializeField] private AudioClip _clickClip;

        private State _state = State.Playing;
        private int _fired;
        private int _hits;
        private float _cooldown;
        private float _idle;
        private Vector3 _gunRest;
        private Quaternion _gunRestRotation;
        private Vector3 _bodyRest;
        private Quaternion _bodyRestRotation;

        private int Total => Mathf.Max(1, _shotsToTopple);

        private void Start()
        {
            _gunRest = _gun.localPosition;
            _gunRestRotation = _gun.localRotation;
            if (_character != null)
            {
                _bodyRest = _character.localPosition;
                _bodyRestRotation = _character.localRotation;
            }
            if (_rocketTemplate != null) _rocketTemplate.gameObject.SetActive(false);
            _shootButton.onClick.AddListener(OnShoot);
            if (_downloadButton != null) _downloadButton.onClick.AddListener(OnDownload);
            if (_gameManager != null) _gameManager.GameEnded += OnGameEnded;
        }

        private void OnDestroy()
        {
            if (_gameManager != null) _gameManager.GameEnded -= OnGameEnded;
            if (_gun != null) _gun.DOKill();
            if (_character != null) _character.DOKill();
        }

        private void Update()
        {
            if (_cooldown > 0f) _cooldown -= Time.deltaTime;
            if (_state != State.Playing || _fired >= Total) return;
            _idle += Time.deltaTime;
            if (_idle >= _idleHintDelay) _hud.ShowTutorial(true);
        }

        private void OnDownload()
        {
            Play(_clickClip, 0.8f);
            if (_gameManager != null) _gameManager.ShowCTA();
        }

        // ------------------------------------------------------------------ shoot

        private void OnShoot()
        {
            if (_state != State.Playing || _fired >= Total || _cooldown > 0f) return;
            _cooldown = _fireCooldown;
            _idle = 0f;
            _fired++;
            bool final = _fired >= Total;
            _hud.ShowTutorial(false);
            _hud.PunchShoot();
            if (final) _hud.SetShootEnabled(false);

            Play(_fireClip, 0.9f);
            Play(_whooshClip, 0.5f);
            _camera.Shake(0.06f, 0.15f);
            Spawn(_muzzleFx, _muzzle.position, _muzzle.rotation, 2f, _muzzleFxScale);
            Recoil();

            Vector3 target = _tower.RandomTarget(final);
            Rocket rocket = Object.Instantiate(_rocketTemplate);
            rocket.gameObject.SetActive(true);
            rocket.Launch(_muzzle.position, target, _rocketSpeed, _rocketArc, point => OnRocketHit(point, final));
        }

        /// <summary>Súng giật lùi + hếch nòng; người lùi nửa bước + ngả ra sau rồi về tư thế cũ (tay bám theo súng qua ArmPose).</summary>
        private void Recoil()
        {
            _gun.DOKill(true);
            _gun.localPosition = _gunRest;
            _gun.localRotation = _gunRestRotation;
            _gun.DOPunchPosition(_gunKick, _recoilDuration, 4, 0.5f);
            _gun.DOPunchRotation(new Vector3(_gunPitch, 0f, 0f), _recoilDuration, 4, 0.5f);
            if (_character == null) return;
            _character.DOKill(true);
            _character.localPosition = _bodyRest;
            _character.localRotation = _bodyRestRotation;
            _character.DOPunchPosition(new Vector3(0f, 0f, -_bodyKick), _recoilDuration * 1.2f, 3, 0.6f);
            _character.DOPunchRotation(new Vector3(-_bodyLean, 0f, 0f), _recoilDuration * 1.2f, 3, 0.6f);
        }

        private void OnRocketHit(Vector3 point, bool final)
        {
            Spawn(_hitFx, point, Quaternion.identity, 3f);
            if (_tower.Collapsed) return;
            _hits++;

            if (final || _hits >= Total)
            {
                Collapse(point);
                return;
            }
            Play(_hitClip, 0.85f);
            Play(_blockClip, 0.7f);
            _camera.Shake(0.14f, 0.25f);
            _tower.Hit(point, (float)_hits / Total);
        }

        private void Collapse(Vector3 point)
        {
            // Hết giờ trước khi phát cuối tới nơi thì end card đã hiện — vẫn cho tháp đổ phía sau cho đẹp.
            if (_state == State.Playing) _state = State.Collapsing;
            _tower.Collapse(point, _collapseForce);
            Spawn(_collapseFx, point, Quaternion.identity, 4f);
            Play(_hitClip, 1f);
            Play(_collapseClip, 1f);
            Play(_crumbleClip, 0.9f);
            _camera.Shake(0.45f, 0.6f);
            DOVirtual.DelayedCall(0.55f, () =>
            {
                Spawn(_dustFx, new Vector3(_tower.transform.position.x, 0.05f, _tower.transform.position.z + 2f), Quaternion.identity, 3f);
                Play(_blockClip, 0.9f);
            }, false);
            DOVirtual.DelayedCall(0.9f, () =>
            {
                Play(_winClip, 0.9f);
                Play(_cheerClip, 0.7f);
            }, false);
            DOVirtual.DelayedCall(_endCardDelay, ShowWin, false);
        }

        private void ShowWin()
        {
            if (_state == State.Ended) return;
            _state = State.Ended;
            _hud.ShowEndCard(true);
            if (_gameManager != null) _gameManager.EndGame();
        }

        /// <summary>Hết End Time (Luna). Đang đổ tháp thì coi như thắng.</summary>
        private void OnGameEnded()
        {
            if (_state == State.Ended) return;
            bool win = _state == State.Collapsing;
            _state = State.Ended;
            _hud.ShowEndCard(win);
            if (!win) Play(_timeUpClip, 0.9f);
        }

        // ------------------------------------------------------------------ helpers

        private static void Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float life, float scale = 1f)
        {
            if (prefab == null) return;
            // Gọi qua Object.* vì hàm static — compiler của Luna không tự hiểu Destroy/Instantiate của MonoBehaviour.
            GameObject go = Object.Instantiate(prefab, position, rotation);
            if (scale != 1f) go.transform.localScale *= scale;
            if (life > 0f) Object.Destroy(go, life);
        }

        private static void Play(AudioClip clip, float volume)
        {
            if (clip == null || AudioManager.Instance == null) return;
            AudioManager.Instance.PlayOneShot(clip, volume);
        }
    }
}
