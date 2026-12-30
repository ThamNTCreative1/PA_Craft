using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// White and sky-blue cubes streaming from the farmer's feet while flying, plus a ring of them at take-off and
    /// touch-down. One shared mesh.
    /// </summary>
    public class FlyTrail : MonoBehaviour
    {
        [Tooltip("BlockCraft/VertexGlow")]
        [SerializeField] private Material _material;
        [SerializeField] private float _life = 0.8f;
        [SerializeField] private float _cubeSize = 0.16f;

        private const int Max = 64;

        private static readonly Color[] Tints =
        {
            new Color(1f, 1f, 1f), new Color(0.714f, 0.925f, 1f), new Color(0.498f, 0.847f, 1f),
            new Color(0.31f, 0.765f, 1f), new Color(0.624f, 0.91f, 1f),
        };

        private class Cube
        {
            public bool Live;
            public Vector3 Position, Velocity;
            public float Rx, Ry, Spin, Scale, Age;
            public Color Tint;
        }

        private Cube[] _cubes;
        private int _next;
        private float _pending;
        private Mesh _mesh;
        private GameObject _object;
        private Vector3[] _vertices;
        private Color[] _colors;

        private void Awake()
        {
            _cubes = new Cube[Max];
            _vertices = new Vector3[Max * 24];
            _colors = new Color[Max * 24];
            var triangles = new int[Max * 36];
            for (int i = 0; i < Max; i++) _cubes[i] = new Cube();
            for (int i = 0; i < _vertices.Length; i++)
            {
                _vertices[i] = Vector3.zero;
                _colors[i] = new Color(1f, 1f, 1f, 0f);
            }

            for (int q = 0; q < Max * 6; q++)
            {
                int v = q * 4, t = q * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }

            _mesh = new Mesh();
            _mesh.name = "FlyTrail";
            _mesh.vertices = _vertices;
            _mesh.colors = _colors;
            _mesh.triangles = triangles;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200f);
            _object = new GameObject("FlyTrailMesh");
            _object.transform.SetParent(transform, false);
            _object.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _object.AddComponent<MeshRenderer>().sharedMaterial = _material;
            _object.SetActive(false);
        }

        /// <summary>Continuous stream; effort 0..1 = how fast the farmer flies.</summary>
        public void Emit(Vector3 feet, Vector3 direction, float effort, float dt)
        {
            _pending += dt * (26f + 22f * Mathf.Clamp01(effort));
            while (_pending >= 1f)
            {
                _pending -= 1f;
                Vector3 jitter = new Vector3(Random.value - 0.5f, Random.value - 0.5f, Random.value - 0.5f);
                Spawn(feet + direction * (0.35f + 0.5f * Random.value) + jitter * 0.35f,
                    direction * (0.4f + 0.5f * Random.value) + new Vector3(0.5f * (Random.value - 0.5f), 0.15f + 0.4f * (Random.value - 0.5f), 0.5f * (Random.value - 0.5f)),
                    0.6f + 0.6f * Random.value, 6f);
            }
        }

        /// <summary>Ring of cubes thrown outwards.</summary>
        public void Burst(Vector3 feet, int count, float speed, float up)
        {
            for (int i = 0; i < count; i++)
            {
                float a = i / (float)count * Mathf.PI * 2f + 0.5f * Random.value;
                float c = Mathf.Cos(a), s = Mathf.Sin(a);
                Spawn(new Vector3(feet.x + 0.4f * c, feet.y + 0.25f * Random.value, feet.z + 0.4f * s),
                    new Vector3(c * speed * (0.7f + 0.6f * Random.value), up * (0.6f + 0.8f * Random.value), s * speed * (0.7f + 0.6f * Random.value)),
                    0.7f + 0.8f * Random.value, 8f);
            }
        }

        private void Spawn(Vector3 position, Vector3 velocity, float scale, float spin)
        {
            Cube c = _cubes[_next];
            _next = (_next + 1) % Max;
            c.Live = true;
            c.Position = position;
            c.Velocity = velocity;
            c.Scale = scale * _cubeSize;
            c.Spin = spin * (Random.value - 0.5f);
            c.Rx = Random.value * Mathf.PI;
            c.Ry = Random.value * Mathf.PI;
            c.Age = 0f;
            c.Tint = Tints[Random.Range(0, Tints.Length)];
        }

        public void Tick(float dt)
        {
            bool any = false;
            for (int i = 0; i < Max; i++)
            {
                Cube c = _cubes[i];
                if (!c.Live) continue;
                any = true;
                c.Age += dt;
                int v = i * 24;
                float k = c.Age / _life;
                if (k >= 1f)
                {
                    c.Live = false;
                    for (int j = 0; j < 24; j++) _vertices[v + j] = Vector3.zero;
                    continue;
                }

                c.Position += c.Velocity * dt;
                c.Ry += c.Spin * dt;
                c.Rx += 0.6f * c.Spin * dt;
                float s = c.Scale * (1f - k * k) * (k < 0.12f ? k / 0.12f : 1f);
                Quaternion q = Quaternion.Euler(c.Rx * Mathf.Rad2Deg, c.Ry * Mathf.Rad2Deg, 0f);
                Vector3 ax = q * new Vector3(s, 0f, 0f), ay = q * new Vector3(0f, s, 0f), az = q * new Vector3(0f, 0f, s);
                Vector3 o = c.Position - (ax + ay + az) * 0.5f;
                Color tint = new Color(c.Tint.r, c.Tint.g, c.Tint.b, 0.95f * (1f - k));
                for (int f = 0; f < 6; f++)
                {
                    Vector3[] corners = VoxelMesher.FaceCorners[f];
                    for (int j = 0; j < 4; j++, v++)
                    {
                        Vector3 p = corners[j];
                        _vertices[v] = new Vector3(o.x + ax.x * p.x + ay.x * p.y + az.x * p.z,
                            o.y + ax.y * p.x + ay.y * p.y + az.y * p.z, o.z + ax.z * p.x + ay.z * p.y + az.z * p.z);
                        _colors[v] = tint;
                    }
                }
            }

            if (_object.activeSelf != any) _object.SetActive(any);
            if (!any) return;
            _mesh.vertices = _vertices;
            _mesh.colors = _colors;
        }
    }
}
