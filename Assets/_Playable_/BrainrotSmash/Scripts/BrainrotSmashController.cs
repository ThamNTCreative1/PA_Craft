using DG.Tweening;
using Playable.BladeCut;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Playable.BrainrotSmash
{
    /// <summary>
    /// Luồng chơi "Brainrot Smash":
    ///  Hướng dẫn chạm + kéo (joystick nổi) để di chuyển. Lại gần quái là vợt TỰ đập; 5 cú → quái ngã, máu chảy.
    ///  Quái chạy trốn khi bị đuổi; khi 1 con chết, con còn lại hoảng loạn chạy vòng quanh bãi.
    ///  Hạ đủ 2 quái → "COMPLETE!" + pháo giấy → end card "INSTALL NOW" (chạm bất kỳ đâu để mở store).
    ///  Hết End Time của GameManager mà chưa xong → end card.
    /// </summary>
    public sealed class BrainrotSmashController : MonoBehaviour
    {
        private enum State { Playing, Complete, Ended }

        [SerializeField] private GameManager _gameManager;
        [SerializeField] private FollowCamera _camera;
        [SerializeField] private BrainrotSmashHud _hud;
        [SerializeField] private RacketHero _player;
        [SerializeField] private BrainrotMonster[] _monsters;
        [Tooltip("Giới hạn đi lại: minX, maxX, minZ, maxZ.")]
        [SerializeField] private Vector4 _arena = new Vector4(-7f, 7f, -3f, 13f);
        [SerializeField] private FollowCamera.Framing _framing = new FollowCamera.Framing();

        [SerializeField] private float _moveSpeed = 5.5f;
        [SerializeField] private float _turnSpeed = 14f;
        [Tooltip("Tầm tự đập tính từ mép thân quái (m).")]
        [SerializeField] private float _attackReach = 1.1f;
        [SerializeField] private float _bodyRadius = 0.45f;
        [SerializeField] private float _idleHintDelay = 2f;
        [SerializeField] private float _completeHold = 2f;

        [SerializeField] private GameObject _hitFx;
        [SerializeField] private GameObject _sparkFx;
        [SerializeField] private GameObject _bloodHitFx;
        [SerializeField] private GameObject _killFx;
        [SerializeField] private GameObject _bloodBurstFx;
        [SerializeField] private GameObject _bloodPoolFx;
        [SerializeField] private GameObject _bloodFlowFx;

        [SerializeField] private AudioClip _swingClip;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _dieClip;
        [SerializeField] private AudioClip _winClip;
        [SerializeField] private AudioClip _cheerClip;

        private State _state = State.Ended;
        private int _killed;
        private bool _dragging;
        private Vector2 _dragOrigin;
        private float _idle;
        private Vector3 _moveDir;

        private void Start()
        {
            if (_gameManager != null) _gameManager.GameEnded += OnGameEnded;
            for (int i = 0; i < _monsters.Length; i++)
                if (_monsters[i] != null) _monsters[i].Init(_player.transform, _arena);
            _camera.SetFraming(_framing, true);
            _hud.SetProgress(0, _monsters.Length, false);
            _hud.SetJoystickVisible(true);
            _hud.ShowHint(true);
            _state = State.Playing;
        }

        private void OnDestroy()
        {
            if (_gameManager != null) _gameManager.GameEnded -= OnGameEnded;
        }

        // ------------------------------------------------------------------ update

        private void Update()
        {
            if (_state != State.Playing) return;
            HandleInput();
            MovePlayer();
            AutoSmash();
            if (!_dragging)
            {
                _idle += Time.deltaTime;
                if (_idle >= _idleHintDelay) _hud.ShowHint(true);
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
                _hud.ShowHint(false);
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
            bool smashing = _player.IsSmashing;
            float speed = _moveDir.magnitude;
            _player.SetSpeed(smashing ? speed * 0.4f : speed);
            if (speed < 0.01f) return;

            Vector3 next = p.position + _moveDir * (_moveSpeed * (smashing ? 0.45f : 1f) * Time.deltaTime);
            next.x = Mathf.Clamp(next.x, _arena.x, _arena.y);
            next.z = Mathf.Clamp(next.z, _arena.z, _arena.w);
            // Không đi xuyên qua quái còn sống.
            for (int i = 0; i < _monsters.Length; i++)
            {
                BrainrotMonster m = _monsters[i];
                if (m == null || m.IsDead) continue;
                Vector3 delta = next - m.transform.position;
                delta.y = 0f;
                float min = _bodyRadius + m.Radius * 0.8f;
                if (delta.sqrMagnitude < min * min && delta.sqrMagnitude > 0.0001f)
                {
                    Vector3 pushed = m.transform.position + delta.normalized * min;
                    next = new Vector3(pushed.x, next.y, pushed.z);
                }
            }
            p.position = next;
            if (!smashing) Turn(p, _moveDir);
        }

        private void AutoSmash()
        {
            if (_player.IsSmashing) return;
            BrainrotMonster target = Nearest(true);
            if (target == null) return;
            Vector3 look = target.transform.position - _player.transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f) _player.transform.rotation = Quaternion.LookRotation(look);
            if (_player.Smash(() => Strike(target))) Play(_swingClip, 0.7f);
        }

        private BrainrotMonster Nearest(bool inReach)
        {
            BrainrotMonster best = null;
            float bestGap = float.MaxValue;
            Vector3 pp = _player.transform.position;
            for (int i = 0; i < _monsters.Length; i++)
            {
                BrainrotMonster m = _monsters[i];
                if (m == null || m.IsDead) continue;
                Vector3 d = m.transform.position - pp;
                d.y = 0f;
                float gap = d.magnitude - m.Radius;
                if (inReach && gap > _attackReach) continue;
                if (gap < bestGap)
                {
                    best = m;
                    bestGap = gap;
                }
            }
            return best;
        }

        // ------------------------------------------------------------------ hit / kill

        private void Strike(BrainrotMonster m)
        {
            if (m == null || m.IsDead || _state != State.Playing) return;
            // Quái có thể đã chạy ra khỏi tầm trong lúc vung vợt — cho phép dư một chút.
            Vector3 d = m.transform.position - _player.transform.position;
            d.y = 0f;
            if (d.magnitude - m.Radius > _attackReach * 1.6f) return;

            Vector3 dir = d.sqrMagnitude > 0.0001f ? d.normalized : _player.transform.forward;
            Vector3 point = m.transform.position - dir * (m.Radius * 0.6f) + Vector3.up * (m.Height * 0.6f);
            bool killed = m.Hit(_player.transform.position);
            Spawn(_hitFx, point, Quaternion.LookRotation(-dir), 2f, 1f);
            Spawn(_sparkFx, point, Quaternion.identity, 2f, 0.8f);
            Spawn(_bloodHitFx, point, Quaternion.LookRotation(dir), 2f, 0.7f);
            Play(_hitClip, 1f);
            _camera.Shake(killed ? 0.3f : 0.12f, killed ? 0.35f : 0.15f);
            if (killed) Kill(m, dir);
        }

        private void Kill(BrainrotMonster m, Vector3 dir)
        {
            Vector3 body = m.transform.position + Vector3.up * (m.Height * 0.5f);
            Spawn(_killFx, body + Vector3.up * 0.5f, Quaternion.identity, 2.5f, 1.3f);
            Spawn(_bloodBurstFx, body, Quaternion.LookRotation(dir), 3f, 1.2f);
            Play(_dieClip, 0.8f);
            // Máu chảy loang ra mặt đất sau khi quái ngã.
            BrainrotMonster dead = m;
            DOVirtual.DelayedCall(0.35f, () =>
            {
                if (dead == null) return;
                Vector3 ground = dead.transform.position;
                ground.y = 0.03f;
                Spawn(_bloodPoolFx, ground, Quaternion.identity, 0f, 1.6f);
                Spawn(_bloodFlowFx, ground + Vector3.up * (dead.Height * 0.3f), Quaternion.identity, 4f, 1f);
            }, false);

            _killed++;
            _hud.SetProgress(_killed, _monsters.Length, true);
            for (int i = 0; i < _monsters.Length; i++)
                if (_monsters[i] != null && !_monsters[i].IsDead) _monsters[i].Panic();
            if (_killed >= _monsters.Length) Complete();
        }

        // ------------------------------------------------------------------ end

        private void Complete()
        {
            if (_state != State.Playing) return;
            _state = State.Complete;
            EndDrag();
            _player.SetSpeed(0f);
            DOVirtual.DelayedCall(0.6f, () =>
            {
                if (_state != State.Complete) return;
                _player.Celebrate();
                _hud.ShowComplete(true);
                Play(_winClip, 0.9f);
                Play(_cheerClip, 0.7f);
            }, false);
            DOVirtual.DelayedCall(0.6f + _completeHold, ShowEndCard, false);
        }

        private void ShowEndCard()
        {
            if (_state == State.Ended) return;
            _state = State.Ended;
            EndDrag();
            _hud.ShowComplete(false);
            _hud.ShowEndCard("COMPLETE!");
            if (_gameManager != null) _gameManager.EndGame();
        }

        /// <summary>Hết End Time (Luna) → end card.</summary>
        private void OnGameEnded()
        {
            if (_state == State.Ended) return;
            bool won = _state == State.Complete;
            _state = State.Ended;
            EndDrag();
            _player.SetSpeed(0f);
            _hud.ShowComplete(false);
            _hud.ShowEndCard(won ? "COMPLETE!" : "TIME'S UP!");
        }

        // ------------------------------------------------------------------ helpers

        private void Turn(Transform t, Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            Quaternion want = Quaternion.LookRotation(dir);
            t.rotation = Quaternion.Slerp(t.rotation, want, Mathf.Clamp01(_turnSpeed * Time.deltaTime));
        }

        private static void Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float life, float scale)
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
