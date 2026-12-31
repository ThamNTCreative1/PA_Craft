using UnityEngine;

namespace GardenRumble
{
    /// <summary>Pooled voxel debris, muzzle flashes and sounds.</summary>
    public sealed class RumbleFx : MonoBehaviour
    {
        public const int Drop = 0, Shoot = 1, Death = 2, Win = 3, Boom = 4, Click = 5, Punch = 6, Equip = 7;

        [Tooltip("Cube templates by colour: dust, plant, pest, spark")]
        [SerializeField] private GameObject[] bitTemplates;
        [SerializeField] private int bitsPerColour = 26;
        [Tooltip("Drop, shoot, death, win, boom, click, punch, equip")]
        [SerializeField] private AudioClip[] sounds;
        [SerializeField] private float[] volumes;
        [SerializeField] private float[] minGap;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource[] voices;

        private Transform[] _bits;
        private Vector3[] _velocity;
        private float[] _life, _size;
        private int[] _next;
        private float[] _lastPlay;
        private int _voice;

        private void Awake()
        {
            int n = bitTemplates.Length * bitsPerColour;
            _bits = new Transform[n];
            _velocity = new Vector3[n];
            _life = new float[n];
            _size = new float[n];
            _next = new int[bitTemplates.Length];
            _lastPlay = new float[sounds.Length];
            for (int i = 0; i < _lastPlay.Length; i++) _lastPlay[i] = -10f;
            for (int i = 0; i < n; i++)
            {
                _bits[i] = Instantiate(bitTemplates[i / bitsPerColour], transform).transform;
                _bits[i].gameObject.SetActive(false);
            }
        }

        public void Burst(int colour, Vector3 at, int count, float power, float size)
        {
            for (int k = 0; k < count; k++)
            {
                int i = colour * bitsPerColour + _next[colour];
                _next[colour] = (_next[colour] + 1) % bitsPerColour;
                float a = Random.value * Mathf.PI * 2f;
                float p = power * (0.5f + Random.value * 0.6f);
                _velocity[i] = new Vector3(Mathf.Cos(a) * p, p * (0.8f + Random.value * 0.8f), Mathf.Sin(a) * p);
                _life[i] = 0.55f;
                _size[i] = size * (0.7f + Random.value * 0.6f);
                _bits[i].position = at;
                _bits[i].localScale = Vector3.one * _size[i];
                _bits[i].gameObject.SetActive(true);
            }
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

                _velocity[i].y -= 11f * dt;
                Vector3 p = _bits[i].position + _velocity[i] * dt;
                if (p.y < 0.04f)
                {
                    p.y = 0.04f;
                    _velocity[i] = new Vector3(_velocity[i].x * 0.6f, Mathf.Abs(_velocity[i].y) * 0.35f, _velocity[i].z * 0.6f);
                }

                _bits[i].position = p;
                _bits[i].localScale = Vector3.one * (_size[i] * Mathf.Min(1f, _life[i] / 0.25f));
            }
        }

        public void Play(int id)
        {
            if (Time.time - _lastPlay[id] < minGap[id]) return;
            _lastPlay[id] = Time.time;
            AudioSource v = voices[_voice];
            _voice = (_voice + 1) % voices.Length;
            v.clip = sounds[id];
            v.volume = volumes[id];
            v.pitch = 0.94f + Random.value * 0.12f;
            v.Play();
        }

        public void StartMusic()
        {
            if (!music.isPlaying) music.Play();
        }

        public void SetMuted(bool muted)
        {
            music.mute = muted;
            for (int i = 0; i < voices.Length; i++) voices[i].mute = muted;
        }
    }
}
