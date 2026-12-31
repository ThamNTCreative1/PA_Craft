using UnityEngine;

namespace BattleHub
{
    /// <summary>Pooled square particles (dust, sparks, bullets) and the sound voices.</summary>
    public sealed class HubFx : MonoBehaviour
    {
        public const int Click = 0, Drop = 1, Equip = 2, Start = 3, Pistol = 4, Slash = 5, Punch = 6;

        [SerializeField, LunaPlaygroundField("Music volume (0-1)", 1, "06 Audio & FX")]
        private float musicVolume = 0.35f;

        [SerializeField] private AudioSource music;
        [SerializeField] private SpriteRenderer bitTemplate;
        [SerializeField] private int poolSize = 40;
        [Tooltip("Click, drop, equip, start, pistol, slash, punch")]
        [SerializeField] private AudioClip[] sounds;
        [SerializeField] private float[] volumes;
        [SerializeField] private AudioSource[] voices;

        private SpriteRenderer[] _bits;
        private Vector3[] _velocity;
        private float[] _life, _span, _size, _gravity;
        private int _next, _voice;

        private void Awake()
        {
            _bits = new SpriteRenderer[poolSize];
            _velocity = new Vector3[poolSize];
            _life = new float[poolSize];
            _span = new float[poolSize];
            _size = new float[poolSize];
            _gravity = new float[poolSize];
            for (int i = 0; i < poolSize; i++)
            {
                _bits[i] = Instantiate(bitTemplate, transform);
                _bits[i].gameObject.SetActive(false);
            }

            bitTemplate.gameObject.SetActive(false);
        }

        private int Emit(Vector3 at, Vector3 velocity, float size, float life, float gravity, Color color)
        {
            int i = _next;
            _next = (_next + 1) % poolSize;
            _velocity[i] = velocity;
            _life[i] = _span[i] = life;
            _size[i] = size;
            _gravity[i] = gravity;
            _bits[i].color = color;
            _bits[i].transform.position = at;
            _bits[i].transform.localScale = Vector3.one * size;
            _bits[i].gameObject.SetActive(true);
            return i;
        }

        public void Dust(Vector3 at, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                Emit(at + new Vector3(side * 0.3f, 0.08f, 0f), new Vector3(side * (1.2f + Random.value * 2.4f), 0.6f + Random.value * 1.8f, 0f),
                    0.14f + Random.value * 0.14f, 0.35f + Random.value * 0.2f, 6f, new Color(0.88f, 0.88f, 0.88f, 1f));
            }
        }

        public void Sparks(Vector3 at, int count, Color color, float power)
        {
            for (int i = 0; i < count; i++)
            {
                float a = Random.value * Mathf.PI * 2f, p = power * (0.4f + Random.value * 0.6f);
                Emit(at, new Vector3(Mathf.Cos(a) * p, Mathf.Sin(a) * p, 0f), 0.1f + Random.value * 0.16f, 0.25f + Random.value * 0.2f, 5f, color);
            }
        }

        public void Bullet(Vector3 at, float speed, float life)
        {
            int i = Emit(at, new Vector3(speed, 0f, 0f), 0.16f, life, 0f, new Color(1f, 0.86f, 0.3f, 1f));
            _bits[i].transform.localScale = new Vector3(0.34f, 0.12f, 1f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < _bits.Length; i++)
            {
                if (_life[i] <= 0f) continue;
                _life[i] -= dt;
                if (_life[i] <= 0f)
                {
                    _bits[i].gameObject.SetActive(false);
                    continue;
                }

                _velocity[i].y -= _gravity[i] * dt;
                _bits[i].transform.position += _velocity[i] * dt;
                if (_gravity[i] > 0f) _bits[i].transform.localScale = Vector3.one * (_size[i] * Mathf.Min(1f, _life[i] / (_span[i] * 0.6f)));
            }
        }

        public void Play(int id)
        {
            AudioSource v = voices[_voice];
            _voice = (_voice + 1) % voices.Length;
            v.clip = sounds[id];
            v.volume = volumes[id];
            v.Play();
        }

        /// <summary>Called on every tap: browsers only allow sound after the first one.</summary>
        public void StartMusic()
        {
            if (music.isPlaying) return;
            music.volume = Mathf.Clamp01(musicVolume);
            music.Play();
        }

        public void SetMuted(bool muted)
        {
            music.mute = muted;
            for (int i = 0; i < voices.Length; i++) voices[i].mute = muted;
        }
    }
}
