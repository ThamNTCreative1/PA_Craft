using UnityEngine;

namespace DefeatPlayable
{
    /// <summary>
    /// Grenade dropped from above onto the plank centre; explodes once on arrival (sprite-sheet explosion).
    /// Driven from Update (no tweens) so it behaves the same in the Luna build.
    /// </summary>
    public class Bomb : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _grenade;
        [SerializeField] private SpriteRenderer _explosion;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _fps = 24f;
        [SerializeField] private float _fallTime = 0.55f;
        [SerializeField] private float _fallHeight = 6f;
        [SerializeField] private float _spinSpeed = 540f;

        private enum Step
        {
            Idle,
            Falling,
            Exploding,
            Done
        }

        private Step _step = Step.Idle;
        private Vector3 _from;
        private Vector3 _to;
        private float _t;

        public void Drop(Vector2 target)
        {
            gameObject.SetActive(true);
            _to = new Vector3(target.x, target.y, transform.position.z);
            _from = _to + Vector3.up * _fallHeight;
            transform.position = _from;
            if (_grenade != null)
            {
                _grenade.gameObject.SetActive(true);
                _grenade.transform.localRotation = Quaternion.identity;
            }

            if (_explosion != null) _explosion.gameObject.SetActive(false);
            _t = 0f;
            _step = Step.Falling;
        }

        private void Update()
        {
            if (_step == Step.Falling)
            {
                _t += Time.deltaTime;
                float k = Mathf.Clamp01(_t / _fallTime);
                transform.position = Vector3.LerpUnclamped(_from, _to, k * k);
                if (_grenade != null) _grenade.transform.Rotate(0f, 0f, -_spinSpeed * Time.deltaTime);
                if (k >= 1f) Explode();
            }
            else if (_step == Step.Exploding)
            {
                _t += Time.deltaTime;
                int frame = Mathf.FloorToInt(_t * _fps);
                if (_frames == null || frame >= _frames.Length)
                {
                    _step = Step.Done;
                    gameObject.SetActive(false);
                    return;
                }

                if (_explosion != null) _explosion.sprite = _frames[frame];
            }
        }

        private void Explode()
        {
            _step = Step.Exploding;
            _t = 0f;
            if (_grenade != null) _grenade.gameObject.SetActive(false);
            if (_explosion != null)
            {
                _explosion.gameObject.SetActive(true);
                if (_frames != null && _frames.Length > 0) _explosion.sprite = _frames[0];
            }

            DefeatGame game = DefeatGame.Instance;
            if (game != null) game.OnBombExploded(transform.position);
        }
    }
}
