using System;
using DG.Tweening;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Playable.BladeCut
{
    /// <summary>
    /// Luồng chơi "Blade Cut":
    ///  Level 1 (bãi đá): 1 quái thủ thế. Level 2 (đồi cỏ): 3 quái. Quái chỉ phòng thủ, không đánh.
    ///  Kéo (joystick nổi) để di chuyển; lại gần quái là kiếm TỰ chém — 1 nhát là chết.
    ///  Hạ hết quái → "LEVEL COMPLETED" + pháo giấy → chuyển cảnh trắng sang level kế.
    ///  Level 3 (sân thượng thành phố): quái khổng lồ. Chạm theo hướng dẫn → mở store (CTA) ngay, nhân vật lao lên
    ///  chém hạ khổng lồ → "LEVEL COMPLETED" → end card (chạm bất kỳ đâu để mở store).
    ///  Hết End Time của GameManager mà chưa xong → end card.
    /// </summary>
    public sealed class BladeCutController : MonoBehaviour
    {
        [Serializable]
        public sealed class Level
        {
            public GameObject Root;
            public Transform PlayerSpawn;
            public Fighter[] Enemies;
            [Tooltip("Level khổng lồ: chạm để chém → CTA (không di chuyển).")]
            public bool Giant;
            public string Hint = "DRAG TO USE BLADE CUT";
            public Color Background = new Color(0.62f, 0.8f, 0.95f);
            [Tooltip("Giới hạn đi lại: minX, maxX, minZ, maxZ.")]
            public Vector4 Arena = new Vector4(-5f, 5f, -2f, 14f);
            public FollowCamera.Framing Framing = new FollowCamera.Framing();
        }

        private enum State { Playing, Transition, Final, Ended }

        [SerializeField] private GameManager _gameManager;
        [SerializeField] private FollowCamera _camera;
        [SerializeField] private Camera _cameraComponent;
        [SerializeField] private BladeCutHud _hud;
        [SerializeField] private Fighter _player;
        [SerializeField] private Level[] _levels;

        [SerializeField] private float _moveSpeed = 5.5f;
        [SerializeField] private float _turnSpeed = 14f;
        [Tooltip("Tầm tự chém (m) với quái cỡ thường; nhân theo scale quái.")]
        [SerializeField] private float _attackRange = 1.7f;
        [SerializeField] private float _bodyRadius = 0.55f;
        [SerializeField] private float _idleHintDelay = 2f;
        [SerializeField] private float _levelCompleteHold = 1.9f;
        [SerializeField] private float _endCardDelay = 2.2f;

        [SerializeField] private GameObject _slashFx;
        [SerializeField] private GameObject _bloodFx;
        [SerializeField] private GameObject _bigBloodFx;
        [SerializeField] private GameObject _dustFx;

        [SerializeField] private AudioClip _swingClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _dieClip;
        [SerializeField] private AudioClip _giantFallClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField] private AudioClip _cheerClip;
        [SerializeField] private AudioClip _whooshClip;

        private State _state = State.Ended;
        private int _index = -1;
        private int _alive;
        private bool _dragging;
        private Vector2 _dragOrigin;
        private float _idle;
        private Vector3 _moveDir;

        private Level Current => _levels[_index];

        private void Start()
        {
            if (_gameManager != null) _gameManager.GameEnded += OnGameEnded;
            LoadLevel(0);
        }

        private void OnDestroy()
        {
            if (_gameManager != null) _gameManager.GameEnded -= OnGameEnded;
            if (_player != null) _player.transform.DOKill();
        }

        // ------------------------------------------------------------------ levels

        private void LoadLevel(int index)
        {
            _index = index;
            for (int i = 0; i < _levels.Length; i++)
                if (_levels[i].Root != null) _levels[i].Root.SetActive(i == index);

            Level lv = Current;
            Transform p = _player.transform;
            p.DOKill();
            p.position = lv.PlayerSpawn.position;
            p.rotation = lv.PlayerSpawn.rotation;
            _player.SetSpeed(0f);
            _moveDir = Vector3.zero;
            _alive = 0;
            for (int i = 0; i < lv.Enemies.Length; i++)
                if (lv.Enemies[i] != null && !lv.Enemies[i].IsDead) _alive++;

            _camera.SetFraming(lv.Framing, true);
            if (_cameraComponent != null) _cameraComponent.backgroundColor = lv.Background;
            _hud.SetLevel(index + 1);
            _hud.SetJoystickVisible(true);
            _hud.ShowHint(true, lv.Giant ? BladeCutHud.Hint.Tap : BladeCutHud.Hint.Drag, lv.Hint);
            _idle = 0f;
            _dragging = false;
            _state = State.Playing;
        }

        private void LevelWon()
        {
            if (_state != State.Playing) return;
            _state = State.Transition;
            EndDrag();
            _player.SetSpeed(0f);
            _hud.ShowHint(false, BladeCutHud.Hint.Drag, null);
            _hud.SetJoystickVisible(false);
            DOVirtual.DelayedCall(0.45f, Celebrate, false);
            DOVirtual.DelayedCall(0.45f + _levelCompleteHold, () =>
            {
                if (_state != State.Transition) return;
                _hud.Fade(1f, 0.3f, () =>
                {
                    if (_state != State.Transition) return;
                    _hud.ShowLevelComplete(false);
                    LoadLevel(_index + 1);
                    _hud.Fade(0f, 0.35f, null);
                });
            }, false);
        }

        private void Celebrate()
        {
            _hud.ShowLevelComplete(true);
            // Pháo giấy là UI (UIConfetti trong Level Complete) — vẽ đè lên lớp đen, tự dọn khi chuyển level.
            Play(_winClip, 0.9f);
            Play(_cheerClip, 0.7f);
        }

        // ------------------------------------------------------------------ update

        private void Update()
        {
            if (_state != State.Playing) return;
            if (Current.Giant)
            {
                if (Input.GetMouseButtonDown(0)) FinalStrike();
                return;
            }
            HandleInput();
            MovePlayer();
            FaceEnemies();
            AutoAttack();
            if (!_dragging)
            {
                _idle += Time.deltaTime;
                if (_idle >= _idleHintDelay) _hud.ShowHint(true, BladeCutHud.Hint.Drag, Current.Hint);
            }
        }

        private void HandleInput()
        {
            Vector2 pos = Input.mousePosition;
            if (Input.GetMouseButtonDown(0))
            {
                _dragging = true;
                _dragOrigin = pos;
                _idle = 0f;
                _hud.ShowHint(false, BladeCutHud.Hint.Drag, null);
                _hud.JoystickBegin(pos);
            }
            if (_dragging && Input.GetMouseButton(0))
            {
                float radius = Mathf.Max(1f, _hud.DragRadiusPixels);
                Vector2 d = (pos - _dragOrigin) / radius;
                if (d.sqrMagnitude > 1f) d.Normalize();
                _hud.JoystickDrag(d);
                // Camera luôn nhìn +Z nên trục màn hình = trục thế giới.
                _moveDir = d.magnitude > 0.12f ? new Vector3(d.x, 0f, d.y) : Vector3.zero;
                _idle = 0f;
            }
            if (_dragging && !Input.GetMouseButton(0)) EndDrag();
        }

        private void EndDrag()
        {
            _dragging = false;
            _moveDir = Vector3.zero;
            _hud.JoystickEnd();
        }

        private void MovePlayer()
        {
            Transform p = _player.transform;
            bool attacking = _player.IsSlashing;
            float speed = _moveDir.magnitude;
            _player.SetSpeed(attacking ? speed * 0.4f : speed);
            if (speed < 0.01f) return;

            Vector3 next = p.position + _moveDir * (_moveSpeed * (attacking ? 0.35f : 1f) * Time.deltaTime);
            Vector4 a = Current.Arena;
            next.x = Mathf.Clamp(next.x, a.x, a.y);
            next.z = Mathf.Clamp(next.z, a.z, a.w);
            // Không đi xuyên qua quái còn sống.
            Fighter[] enemies = Current.Enemies;
            for (int i = 0; i < enemies.Length; i++)
            {
                Fighter e = enemies[i];
                if (e == null || e.IsDead) continue;
                Vector3 delta = next - e.transform.position;
                delta.y = 0f;
                float min = _bodyRadius * (1f + e.transform.lossyScale.x);
                if (delta.sqrMagnitude < min * min && delta.sqrMagnitude > 0.0001f)
                    next = e.transform.position + delta.normalized * min + Vector3.up * (next.y - e.transform.position.y);
            }
            p.position = next;
            if (!attacking) Turn(p, _moveDir);
        }

        private void FaceEnemies()
        {
            Vector3 target = _player.transform.position;
            Fighter[] enemies = Current.Enemies;
            for (int i = 0; i < enemies.Length; i++)
            {
                Fighter e = enemies[i];
                if (e == null || e.IsDead) continue;
                Turn(e.transform, target - e.transform.position, 0.35f);
            }
        }

        private void AutoAttack()
        {
            if (_player.IsSlashing) return;
            Fighter best = null;
            float bestDist = float.MaxValue;
            Vector3 pp = _player.transform.position;
            Fighter[] enemies = Current.Enemies;
            for (int i = 0; i < enemies.Length; i++)
            {
                Fighter e = enemies[i];
                if (e == null || e.IsDead) continue;
                Vector3 d = e.transform.position - pp;
                d.y = 0f;
                float dist = d.magnitude;
                if (dist <= _attackRange * e.transform.lossyScale.x && dist < bestDist)
                {
                    best = e;
                    bestDist = dist;
                }
            }
            if (best == null) return;
            Fighter target = best;
            Vector3 look = target.transform.position - pp;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f) _player.transform.rotation = Quaternion.LookRotation(look);
            if (_player.Slash(() => Kill(target, false))) Play(_swingClip, 0.9f);
        }

        // ------------------------------------------------------------------ kill

        private void Kill(Fighter enemy, bool giant)
        {
            if (enemy == null || enemy.IsDead) return;
            Vector3 chest = enemy.transform.position + Vector3.up * (1.2f * enemy.transform.lossyScale.y);
            Vector3 dir = enemy.transform.position - _player.transform.position;
            dir.y = 0f;
            Quaternion facing = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : Quaternion.identity;
            float s = enemy.transform.lossyScale.x;
            enemy.Die(_player.transform.position, giant ? 1.3f : 0.6f, giant ? 1.5f : 1.3f);
            Spawn(_slashFx, chest - dir.normalized * 0.4f * s, facing, 2f, giant ? s * 0.8f : 1.2f);
            Spawn(giant ? _bigBloodFx : _bloodFx, chest, facing, 3f, giant ? s * 0.6f : 1f);
            Play(_hitClip, 1f);
            Play(_dieClip, 0.6f);
            _camera.Shake(giant ? 0.5f : 0.18f, giant ? 0.6f : 0.25f);
            float fall = giant ? 1.0f : 0.45f;
            DOVirtual.DelayedCall(fall, () =>
            {
                Vector3 ground = enemy.transform.position;
                ground.y = 0.05f;
                Spawn(_dustFx, ground, Quaternion.identity, 3f, giant ? 3f : 1f);
                if (giant)
                {
                    Play(_giantFallClip, 1f);
                    _camera.Shake(0.6f, 0.7f);
                }
            }, false);

            if (giant) return;
            _alive--;
            if (_alive <= 0) LevelWon();
        }

        /// <summary>Level 3: chạm → CTA ngay; nhân vật lao tới chém hạ khổng lồ → Level Completed → end card.</summary>
        private void FinalStrike()
        {
            if (_state != State.Playing) return;
            _state = State.Final;
            if (_gameManager != null) _gameManager.ShowCTA();
            _hud.ShowHint(false, BladeCutHud.Hint.Tap, null);
            _hud.SetJoystickVisible(false);

            Fighter[] giants = Current.Enemies;
            Fighter main = giants.Length > 0 ? giants[0] : null;
            Transform p = _player.transform;
            Vector3 target = main != null ? main.transform.position : p.position + Vector3.forward * 5f;
            Vector3 dir = target - p.position;
            dir.y = 0f;
            float reach = main != null ? _attackRange * 0.55f * main.transform.lossyScale.x : 1f;
            Vector3 stop = target - dir.normalized * reach;
            stop.y = p.position.y;
            if (dir.sqrMagnitude > 0.0001f) p.rotation = Quaternion.LookRotation(dir);
            Play(_whooshClip, 0.8f);
            _player.SetSpeed(1f);

            // Lao tới + bật nhảy lên chém.
            float dash = Mathf.Clamp(Vector3.Distance(p.position, stop) / 11f, 0.25f, 0.7f);
            Sequence seq = DOTween.Sequence();
            seq.Append(p.DOMove(stop, dash).SetEase(Ease.InQuad));
            seq.Join(p.DOMoveY(stop.y + 1.6f, dash * 0.5f).SetEase(Ease.OutQuad).SetDelay(dash * 0.5f));
            seq.AppendCallback(() =>
            {
                _player.SetSpeed(0f);
                Play(_swingClip, 1f);
                _player.Slash(() =>
                {
                    for (int i = 0; i < giants.Length; i++)
                    {
                        Fighter g = giants[i];
                        if (g == null) continue;
                        if (i == 0) Kill(g, true);
                        else DOVirtual.DelayedCall(0.18f * i, () => Kill(g, true), false);
                    }
                });
            });
            seq.Append(p.DOMoveY(stop.y, 0.35f).SetEase(Ease.InQuad).SetDelay(0.15f));
            seq.AppendInterval(0.6f);
            seq.AppendCallback(Celebrate);
            seq.AppendInterval(_endCardDelay);
            seq.AppendCallback(ShowEndCard);
        }

        private void ShowEndCard()
        {
            if (_state == State.Ended) return;
            _state = State.Ended;
            EndDrag();
            _hud.ShowLevelComplete(false);
            _hud.ShowEndCard("YOU WIN!", "SLICE THROUGH EVERY LEVEL!");
            if (_gameManager != null) _gameManager.EndGame();
        }

        /// <summary>Hết End Time (Luna) → end card.</summary>
        private void OnGameEnded()
        {
            if (_state == State.Ended) return;
            bool won = _state == State.Final;
            _state = State.Ended;
            EndDrag();
            _player.SetSpeed(0f);
            _hud.ShowLevelComplete(false);
            _hud.ShowEndCard(won ? "YOU WIN!" : "TIME'S UP!", won ? "SLICE THROUGH EVERY LEVEL!" : "PLAY NOW AND SLICE THEM ALL!");
        }

        // ------------------------------------------------------------------ helpers

        private void Turn(Transform t, Vector3 dir, float weight = 1f)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            Quaternion want = Quaternion.LookRotation(dir);
            t.rotation = Quaternion.Slerp(t.rotation, want, Mathf.Clamp01(_turnSpeed * weight * Time.deltaTime));
        }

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
