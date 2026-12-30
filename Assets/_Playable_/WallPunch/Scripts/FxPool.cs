using UnityEngine;

namespace WallPunch
{
    /// <summary>Camera-facing sprite effects (dust puffs + impact flash), pooled, animated by code.</summary>
    public sealed class FxPool : MonoBehaviour
    {
        [SerializeField] private Transform _camera;
        [SerializeField] private SpriteRenderer[] _dust;
        [SerializeField] private SpriteRenderer[] _flash;
        [SerializeField] private Sprite[] _dustFrames;

        private float[] _dustT;
        private float[] _dustSize;
        private Vector3[] _dustVel;
        private float[] _flashT;
        private float[] _flashSize;
        private int _nextDust;
        private int _nextFlash;
        private System.Random _rnd = new System.Random(5);

        private const float DustLife = 0.7f;
        private const float FlashLife = 0.18f;

        private void Awake()
        {
            _dustT = new float[_dust.Length];
            _dustSize = new float[_dust.Length];
            _dustVel = new Vector3[_dust.Length];
            _flashT = new float[_flash.Length];
            _flashSize = new float[_flash.Length];
            for (int i = 0; i < _dust.Length; i++)
            {
                _dustT[i] = -1f;
                _dust[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < _flash.Length; i++)
            {
                _flashT[i] = -1f;
                _flash[i].gameObject.SetActive(false);
            }
        }

        private float Rand(float a, float b) { return a + (float)_rnd.NextDouble() * (b - a); }

        public void Impact(Vector3 pos, Vector3 normal, float scale)
        {
            for (int k = 0; k < 3; k++)
            {
                int i = _nextDust;
                _nextDust = (_nextDust + 1) % _dust.Length;
                _dustT[i] = 0f;
                _dustSize[i] = Rand(0.35f, 0.6f) * scale;
                _dustVel[i] = normal * Rand(0.3f, 0.9f) + new Vector3(Rand(-0.5f, 0.5f), Rand(0f, 0.5f), Rand(-0.5f, 0.5f));
                var sr = _dust[i];
                sr.sprite = _dustFrames[_rnd.Next(_dustFrames.Length)];
                sr.transform.position = pos + normal * 0.08f;
                sr.gameObject.SetActive(true);
            }

            int f = _nextFlash;
            _nextFlash = (_nextFlash + 1) % _flash.Length;
            _flashT[f] = 0f;
            _flashSize[f] = 0.55f * scale;
            _flash[f].transform.position = pos + normal * 0.12f;
            _flash[f].gameObject.SetActive(true);
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            Quaternion face = _camera.rotation;
            for (int i = 0; i < _dust.Length; i++)
            {
                if (_dustT[i] < 0f) continue;
                _dustT[i] += dt;
                float k = _dustT[i] / DustLife;
                var sr = _dust[i];
                if (k >= 1f)
                {
                    _dustT[i] = -1f;
                    sr.gameObject.SetActive(false);
                    continue;
                }

                Transform tr = sr.transform;
                tr.position += _dustVel[i] * dt;
                _dustVel[i] *= 1f - 2.5f * dt;
                tr.rotation = face;
                tr.localScale = Vector3.one * _dustSize[i] * (0.6f + 0.8f * k);
                sr.color = new Color(0.85f, 0.8f, 0.72f, 0.85f * (1f - k));
            }

            for (int i = 0; i < _flash.Length; i++)
            {
                if (_flashT[i] < 0f) continue;
                _flashT[i] += dt;
                float k = _flashT[i] / FlashLife;
                var sr = _flash[i];
                if (k >= 1f)
                {
                    _flashT[i] = -1f;
                    sr.gameObject.SetActive(false);
                    continue;
                }

                Transform tr = sr.transform;
                tr.rotation = face;
                tr.localScale = Vector3.one * _flashSize[i] * (0.6f + 0.9f * k);
                sr.color = new Color(1f, 1f, 1f, 1f - k);
            }
        }
    }
}
