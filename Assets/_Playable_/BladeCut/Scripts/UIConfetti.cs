using UnityEngine;
using UnityEngine.UI;

namespace Playable.BladeCut
{
    /// <summary>
    /// Pháo giấy dựng bằng UI (Image) để hiện ĐÈ LÊN UI Overlay (particle 3D luôn nằm dưới canvas Overlay).
    /// Hai "ống pháo" ở 2 góc dưới bắn mảnh giấy màu chéo lên giữa màn; mảnh rơi theo trọng lực, xoay, lật, mờ dần.
    /// Mảnh giấy tạo sẵn 1 lần (pool) — chỉ là hiệu ứng, không đụng bố cục các phần tử UI khác.
    /// Đặt làm con cuối cùng của panel cần phủ (RectTransform giãn toàn panel).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class UIConfetti : MonoBehaviour
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private int _count = 90;
        [SerializeField] private float _duration = 3.2f;
        [SerializeField] private Vector2 _pieceSize = new Vector2(26f, 14f);
        [Tooltip("Tốc độ bắn (đơn vị canvas / giây).")]
        [SerializeField] private Vector2 _speed = new Vector2(2600f, 3600f);
        [Tooltip("Góc bắn so với phương ngang (độ).")]
        [SerializeField] private Vector2 _angle = new Vector2(62f, 85f);
        [SerializeField] private float _gravity = 2000f;
        [SerializeField] private float _drag = 0.8f;
        [SerializeField] private Color[] _colors =
        {
            new Color(1f, 0.25f, 0.3f), new Color(1f, 0.8f, 0.15f), new Color(0.25f, 0.85f, 0.35f),
            new Color(0.2f, 0.6f, 1f), new Color(0.75f, 0.35f, 1f), new Color(1f, 0.55f, 0.15f), Color.white
        };

        private RectTransform _rect;
        private RectTransform[] _pieces;
        private Image[] _images;
        private Vector2[] _velocity;
        private float[] _spin;
        private float[] _flutter;
        private float[] _flutterSpeed;
        private float _time = -1f;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _pieces = new RectTransform[_count];
            _images = new Image[_count];
            _velocity = new Vector2[_count];
            _spin = new float[_count];
            _flutter = new float[_count];
            _flutterSpeed = new float[_count];
            for (int i = 0; i < _count; i++)
            {
                var go = new GameObject("Piece", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                var r = (RectTransform)go.transform;
                r.SetParent(_rect, false);
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
                r.sizeDelta = _pieceSize * Random.Range(0.7f, 1.3f);
                Image img = go.GetComponent<Image>();
                img.sprite = _sprite;
                img.raycastTarget = false;
                img.color = _colors[i % _colors.Length];
                go.SetActive(false);
                _pieces[i] = r;
                _images[i] = img;
            }
        }

        public void Play()
        {
            if (_pieces == null) Awake();
            Rect area = _rect.rect;
            for (int i = 0; i < _count; i++)
            {
                bool left = i % 2 == 0;
                Vector2 origin = new Vector2(left ? area.xMin : area.xMax, area.yMin);
                float a = Random.Range(_angle.x, _angle.y) * Mathf.Deg2Rad;
                float s = Random.Range(_speed.x, _speed.y) * (area.height / 1920f);
                _velocity[i] = new Vector2(Mathf.Cos(a) * (left ? 1f : -1f), Mathf.Sin(a)) * s;
                _spin[i] = Random.Range(-540f, 540f);
                _flutter[i] = Random.Range(0f, Mathf.PI * 2f);
                _flutterSpeed[i] = Random.Range(8f, 16f);
                RectTransform p = _pieces[i];
                p.anchoredPosition = origin + new Vector2(Random.Range(-30f, 30f), Random.Range(-30f, 30f));
                p.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                Color c = _colors[Random.Range(0, _colors.Length)];
                c.a = 1f;
                _images[i].color = c;
                p.gameObject.SetActive(true);
            }
            _time = 0f;
        }

        private void OnDisable()
        {
            Stop();
        }

        /// <summary>Ẩn ngay mọi mảnh giấy (gọi khi chuyển level).</summary>
        public void Stop()
        {
            _time = -1f;
            if (_pieces == null) return;
            for (int i = 0; i < _pieces.Length; i++)
                if (_pieces[i] != null) _pieces[i].gameObject.SetActive(false);
        }

        private void Update()
        {
            if (_time < 0f) return;
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            float damp = Mathf.Exp(-_drag * dt);
            float fade = Mathf.Clamp01((_duration - _time) / 0.6f);
            for (int i = 0; i < _count; i++)
            {
                Vector2 v = _velocity[i];
                v.y -= _gravity * dt;
                v *= damp;
                // Giấy rơi chậm lại như có lực cản không khí.
                if (v.y < -380f) v.y = -380f;
                _velocity[i] = v;
                RectTransform p = _pieces[i];
                p.anchoredPosition += v * dt;
                p.localRotation = Quaternion.Euler(0f, 0f, p.localEulerAngles.z + _spin[i] * dt);
                _flutter[i] += _flutterSpeed[i] * dt;
                p.localScale = new Vector3(Mathf.Cos(_flutter[i]), 1f, 1f);
                Color c = _images[i].color;
                c.a = fade;
                _images[i].color = c;
            }
            if (_time >= _duration)
            {
                _time = -1f;
                for (int i = 0; i < _count; i++) _pieces[i].gameObject.SetActive(false);
            }
        }
    }
}
