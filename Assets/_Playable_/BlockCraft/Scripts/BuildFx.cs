using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// World effects of the build, same numbers as the reference playable:
    /// - chips: 16 little cubes of the placed block burst off its faces, fall, bounce on the ground / walls, roll flat,
    ///   rest and shrink away, each one dragging a white fading ribbon;
    /// - the white ghost cube that swells over the new block (drawn on top of everything);
    /// - the glowing yellow outline of the empty plot.
    /// All chips share one mesh and all ribbons another one, so the whole effect costs two draw calls.
    /// </summary>
    public class BuildFx : MonoBehaviour
    {
        [SerializeField] private Material _blockMaterial;
        [Tooltip("Transparent vertex-colour material (Sprites/Default)")]
        [SerializeField] private Material _flatMaterial;
        [Tooltip("BlockCraft/Flash: always on top")]
        [SerializeField] private Material _flashMaterialAsset;
        [SerializeField] private Transform _camera;

        [Header("Chips")]
        [SerializeField] private int _chipsPerBlock = 16;
        [SerializeField] private int _chipsPerBlockInBatch = 4;
        [SerializeField] private float _gravity = 24f;
        [SerializeField] private float _trailTime = 0.6f;
        [SerializeField] private float _trailAlpha = 0.425f;

        [Header("Plot outline")]
        [SerializeField] private Vector2 _plotSize = new Vector2(11f, 9f);
        [SerializeField] private Color _plotColor = new Color(1f, 0.827f, 0.239f, 1f);
        [SerializeField] private float _rimWidth = 0.14f;
        [Tooltip("Soft light lying on the plot")]
        [SerializeField] private SpriteRenderer _plotGlow;

        /// <summary>Is this cell solid (ground, trunks, placed blocks)? Set by the game.</summary>
        public System.Func<int, int, int, bool> Solid;
        /// <summary>A chip hit the ground: (impact speed, chip size).</summary>
        public System.Action<float, float> ChipLanded;

        private const int MaxChips = 84;
        private const int MaxTrails = 48;
        private const int TrailPoints = 9; // stored points; the chip itself is one more
        private const float TrailStep = 0.07f;
        private const float Skin = 0.001f;

        private class Chip
        {
            public bool Live;
            public float X, Y, Z, Vx, Vy, Vz;
            public float Rx, Ry, Rz, Sx, Sy, Sz; // rotation and spin (radians)
            public float Size, Half, Age, Life, Gravity;
            public bool Grounded, Resting, Noisy;
            public int Trail; // -1 = none
            public bool Drawn; // resting and already written to the mesh
        }

        private class Trail
        {
            public bool Used;
            public int Count;
            public readonly float[] X = new float[TrailPoints + 1];
            public readonly float[] Y = new float[TrailPoints + 1];
            public readonly float[] Z = new float[TrailPoints + 1];
            public readonly float[] T = new float[TrailPoints + 1];
            public float Width;
        }

        private Chip[] _chips;
        private int _nextChip;
        private Mesh _chipMesh;
        private GameObject _chipObject;
        private Vector3[] _chipVertices;
        private Vector2[] _chipUvs;
        private bool _chipUvsDirty;
        private bool _blocksChanged; // a new block may cover resting chips

        private Trail[] _trails;
        private Mesh _trailMesh;
        private GameObject _trailObject;
        private Vector3[] _trailVertices;
        private Color[] _trailColors;

        private Transform _flash;
        private Material _flashMaterial;
        private float _flashAge = 1f;
        private Vector3 _flashSize = Vector3.one;
        private Transform _rim;
        private Material _rimMaterial;
        private float _plotFade, _plotFadeTarget;
        private float _time;

        private void Awake()
        {
            BuildChipMesh();
            BuildTrailMesh();

            var b = new VoxelMesher.Builder();
            Rect uv = new Rect(0f, 0f, 1f, 1f);
            for (int f = 0; f < 6; f++) b.AddQuad(Vector3.one * -0.5f, Vector3.one, f, uv, Color.white);
            Mesh cube = b.ToMesh("WhiteCube");

            MeshRenderer flash = NewMesh("Flash", transform, cube, _flashMaterialAsset);
            _flash = flash.transform;
            _flashMaterial = flash.material;
            _flash.gameObject.SetActive(false);

            _rim = new GameObject("PlotOutline").transform;
            _rim.SetParent(transform, false);
            _rimMaterial = null;
            float w = _plotSize.x, d = _plotSize.y, r = _rimWidth;
            RimBox(cube, new Vector3(w * 0.5f, 0.08f, 0f), new Vector3(w + r, 0.1f, r));
            RimBox(cube, new Vector3(w * 0.5f, 0.08f, d), new Vector3(w + r, 0.1f, r));
            RimBox(cube, new Vector3(0f, 0.08f, d * 0.5f), new Vector3(r, 0.1f, d + r));
            RimBox(cube, new Vector3(w, 0.08f, d * 0.5f), new Vector3(r, 0.1f, d + r));
            for (int i = 0; i < 4; i++)
                RimBox(cube, new Vector3(i % 2 == 0 ? 0f : w, 0.25f, i < 2 ? 0f : d), new Vector3(0.26f, 0.5f, 0.26f));
            _rim.gameObject.SetActive(false);
            if (_plotGlow != null) _plotGlow.gameObject.SetActive(false);
        }

        private void RimBox(Mesh cube, Vector3 position, Vector3 size)
        {
            MeshRenderer mr = NewMesh("Rim", _rim, cube, _flatMaterial);
            if (_rimMaterial == null) _rimMaterial = mr.material;
            mr.sharedMaterial = _rimMaterial;
            mr.transform.localPosition = position;
            mr.transform.localScale = size;
        }

        private static MeshRenderer NewMesh(string name, Transform parent, Mesh mesh, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            return mr;
        }

        // ================================================================== control

        public void ShowPlot(bool visible)
        {
            _plotFadeTarget = visible ? 1f : 0f;
        }

        public void Flash(Vector3 center, Vector3 size)
        {
            _flash.position = center;
            _flashSize = size;
            _flash.localScale = size;
            _flashAge = 0f;
            _flash.gameObject.SetActive(true);
        }

        /// <summary>Chips bursting off the free faces of a block that was just placed.</summary>
        public void BurstBlock(Vector3 center, int blockId, bool batch)
        {
            _blocksChanged = true;
            int count = batch ? _chipsPerBlockInBatch : _chipsPerBlock;
            float power = batch ? 0.8f : 1f;
            for (int n = 0; n < count; n++)
            {
                float size = 0.07f + 0.13f * Random.value;
                float x = 0f, y = 0f, z = 0f;
                bool free = false;
                for (int attempt = 0; attempt < 6 && !free; attempt++)
                {
                    int face = Random.Range(0, 6);
                    float a = 0.8f * (Random.value - 0.5f), b = 0.8f * (Random.value - 0.5f), o = 0.52f + size * 0.5f;
                    x = center.x; y = center.y; z = center.z;
                    if (face < 2) { x += a; y += o; z += b; } // the top gets a double share
                    else if (face == 2) { x += o; y += a; z += b; }
                    else if (face == 3) { x -= o; y += a; z += b; }
                    else if (face == 4) { x += a; y += b; z += o; }
                    else { x += a; y += b; z -= o; }
                    free = !Overlaps(x, y, z, size * 0.5f);
                }

                if (!free) continue;
                Vector3 away = new Vector3(x - center.x, Mathf.Max(0f, y - center.y), z - center.z).normalized;
                away = away * ((1.4f + 2.4f * Random.value) * power);
                Spawn(blockId, x, y, z,
                    away.x + 1.6f * (Random.value - 0.5f), away.y + (2.6f + 3.4f * Random.value) * power, away.z + 1.6f * (Random.value - 0.5f),
                    size, 1.5f + 0.8f * Random.value, 18f, 1f, true);
            }
        }

        /// <summary>A few crumbs kicked up by a footstep.</summary>
        public void Kick(Vector3 feet, int blockId, int count)
        {
            for (int n = 0; n < count; n++)
            {
                float size = 0.03f + 0.05f * Random.value;
                Spawn(blockId, feet.x + 0.25f * (Random.value - 0.5f), feet.y + size * 0.5f + 0.02f, feet.z + 0.25f * (Random.value - 0.5f),
                    1.4f * (Random.value - 0.5f), 1.6f + 1.4f * Random.value, 1.4f * (Random.value - 0.5f),
                    size, 0.6f + 0.4f * Random.value, 24f, 0.55f, false);
            }
        }

        public void Tick(float dt)
        {
            _time += dt;
            TickChips(dt);
            TickFlash(dt);
            TickPlot(dt);
        }

        // ================================================================== chips

        private void BuildChipMesh()
        {
            _chips = new Chip[MaxChips];
            for (int i = 0; i < MaxChips; i++) _chips[i] = new Chip();
            int count = MaxChips * 24;
            _chipVertices = new Vector3[count];
            _chipUvs = new Vector2[count];
            var colors = new Color[count];
            var triangles = new int[MaxChips * 36];
            for (int i = 0; i < count; i++)
            {
                int face = i / 4 % 6;
                float s = VoxelMesher.FaceShade[face];
                _chipVertices[i] = Vector3.zero;
                _chipUvs[i] = Vector2.zero;
                colors[i] = new Color(s, s, s, 1f);
            }

            for (int q = 0; q < MaxChips * 6; q++)
            {
                int v = q * 4, t = q * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }

            _chipMesh = new Mesh();
            _chipMesh.name = "Chips";
            _chipMesh.vertices = _chipVertices;
            _chipMesh.uv = _chipUvs;
            _chipMesh.colors = colors;
            _chipMesh.triangles = triangles;
            _chipMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200f);
            _chipObject = NewMesh("Chips", transform, _chipMesh, _blockMaterial).gameObject;
            _chipObject.SetActive(false);
        }

        private void Spawn(int blockId, float x, float y, float z, float vx, float vy, float vz,
            float size, float life, float spin, float gravityScale, bool withTrail)
        {
            int index = _nextChip;
            _nextChip = (_nextChip + 1) % MaxChips;
            Chip c = _chips[index];
            if (c.Live) FreeTrail(c);
            c.Live = true;
            c.X = x; c.Y = y; c.Z = z;
            c.Vx = vx; c.Vy = vy; c.Vz = vz;
            c.Rx = Random.value * Mathf.PI; c.Ry = Random.value * Mathf.PI; c.Rz = Random.value * Mathf.PI;
            c.Sx = (Random.value - 0.5f) * spin; c.Sy = (Random.value - 0.5f) * spin; c.Sz = (Random.value - 0.5f) * spin;
            c.Size = size;
            c.Half = size * 0.5f;
            c.Age = 0f;
            c.Life = life;
            c.Gravity = _gravity * gravityScale;
            c.Grounded = false;
            c.Resting = false;
            c.Drawn = false;
            c.Noisy = withTrail;
            c.Trail = withTrail ? TakeTrail(size * 0.9f) : -1;

            // every chip shows a random half-size crop of the block's tiles
            float cu = 0.5f * Random.value, cv = 0.5f * Random.value;
            for (int f = 0; f < 6; f++)
            {
                Rect r = VoxelMesher.TileRect(VoxelMesher.Tile(blockId, f == 2 ? VoxelMesher.Face.Top : VoxelMesher.Face.Side));
                float u0 = r.xMin + r.width * cu, v0 = r.yMin + r.height * cv, u1 = u0 + r.width * 0.5f, v1 = v0 + r.height * 0.5f;
                int v = index * 24 + f * 4;
                _chipUvs[v] = new Vector2(u0, v0);
                _chipUvs[v + 1] = new Vector2(u0, v1);
                _chipUvs[v + 2] = new Vector2(u1, v1);
                _chipUvs[v + 3] = new Vector2(u1, v0);
            }

            _chipUvsDirty = true;
        }

        private void TickChips(float dt)
        {
            bool any = false, anyTrail = false;
            for (int i = 0; i < MaxChips; i++)
            {
                Chip c = _chips[i];
                if (!c.Live) continue;
                c.Age += dt;
                if (c.Age >= c.Life || c.Y < -4f)
                {
                    c.Live = false;
                    FreeTrail(c);
                    Collapse(i);
                    any = true;
                    continue;
                }

                any = true;
                MoveChip(c, dt);
                bool settled = c.Resting && c.Life - c.Age >= 0.35f;
                if (!settled || !c.Drawn) WriteChip(i, c);
                c.Drawn = settled;
                if (c.Trail >= 0)
                {
                    TrackTrail(_trails[c.Trail], c);
                    anyTrail = true;
                }
            }

            _blocksChanged = false;
            if (_chipObject.activeSelf != any) _chipObject.SetActive(any);
            if (any)
            {
                _chipMesh.vertices = _chipVertices;
                if (_chipUvsDirty) _chipMesh.uv = _chipUvs;
                _chipUvsDirty = false;
            }

            if (_trailObject.activeSelf != anyTrail) _trailObject.SetActive(anyTrail);
            if (anyTrail) WriteTrails();
        }

        private void MoveChip(Chip c, float dt)
        {
            if (_blocksChanged && Overlaps(c.X, c.Y, c.Z, c.Half))
            {
                // a block was placed on top of it: pop out above
                c.Y = Mathf.Floor(c.Y - c.Half) + 1f + c.Half + Skin;
                c.Resting = false;
            }

            if (c.Resting) return;
            // chips move less than a quarter of a cell per step: no tunnelling
            int steps = dt > 0.034f ? 2 : 1;
            float h = dt / steps;
            for (int s = 0; s < steps; s++)
            {
                c.Grounded = false;
                c.Vy -= c.Gravity * h;
                float x = c.X + c.Vx * h, y = c.Y + c.Vy * h, z = c.Z + c.Vz * h;
                if (!Overlaps(x, y, z, c.Half))
                {
                    // free flight: one test instead of one per axis
                    c.X = x;
                    c.Y = y;
                    c.Z = z;
                    continue;
                }

                MoveY(c, h);
                MoveX(c, h);
                MoveZ(c, h);
            }

            if (c.Grounded)
            {
                float drag = Mathf.Pow(0.02f, dt), roll = Mathf.Pow(0.002f, dt);
                c.Vx *= drag;
                c.Vz *= drag;
                c.Sx *= roll; c.Sy *= roll; c.Sz *= roll;
                if (c.Vx * c.Vx + c.Vy * c.Vy + c.Vz * c.Vz < 0.01f)
                {
                    c.Vx = c.Vy = c.Vz = 0f;
                    c.Resting = true;
                    c.Rx = Mathf.Round(c.Rx / (Mathf.PI * 0.5f)) * Mathf.PI * 0.5f;
                    c.Rz = Mathf.Round(c.Rz / (Mathf.PI * 0.5f)) * Mathf.PI * 0.5f;
                }
            }

            c.Rx += c.Sx * dt;
            c.Ry += c.Sy * dt;
            c.Rz += c.Sz * dt;
            if (!c.Grounded || c.Resting) return;
            // settle on a flat side
            float k = 1f - Mathf.Pow(0.0001f, dt), quarter = Mathf.PI * 0.5f;
            c.Rx += (Mathf.Round(c.Rx / quarter) * quarter - c.Rx) * k;
            c.Rz += (Mathf.Round(c.Rz / quarter) * quarter - c.Rz) * k;
        }

        private void MoveY(Chip c, float h)
        {
            float v = c.Vy;
            if (v == 0f) return;
            c.Y += v * h;
            if (!Overlaps(c.X, c.Y, c.Z, c.Half)) return;
            c.Y = Resolve(c.Y, c.Half, v);
            c.Vy = Bounce(c, v);
            if (Mathf.Abs(v) > 0.7f) { c.Vx *= 0.7f; c.Vz *= 0.7f; }
            if (v >= 0f) return;
            c.Grounded = true;
            if (!c.Noisy || v > -1f) return;
            c.Noisy = false;
            if (ChipLanded != null) ChipLanded(-v, c.Size);
        }

        private void MoveX(Chip c, float h)
        {
            float v = c.Vx;
            if (v == 0f) return;
            c.X += v * h;
            if (!Overlaps(c.X, c.Y, c.Z, c.Half)) return;
            c.X = Resolve(c.X, c.Half, v);
            c.Vx = Bounce(c, v);
            if (Mathf.Abs(v) > 0.7f) { c.Vy *= 0.7f; c.Vz *= 0.7f; }
        }

        private void MoveZ(Chip c, float h)
        {
            float v = c.Vz;
            if (v == 0f) return;
            c.Z += v * h;
            if (!Overlaps(c.X, c.Y, c.Z, c.Half)) return;
            c.Z = Resolve(c.Z, c.Half, v);
            c.Vz = Bounce(c, v);
            if (Mathf.Abs(v) > 0.7f) { c.Vx *= 0.7f; c.Vy *= 0.7f; }
        }

        private static float Resolve(float p, float half, float v)
        {
            return v > 0f ? Mathf.Floor(p + half) - half - Skin : Mathf.Floor(p - half) + 1f + half + Skin;
        }

        private static float Bounce(Chip c, float v)
        {
            if (Mathf.Abs(v) > 0.7f) { c.Sx *= 0.6f; c.Sy *= 0.6f; c.Sz *= 0.6f; }
            float back = -0.42f * v;
            return Mathf.Abs(back) < 0.7f ? 0f : back;
        }

        private bool Overlaps(float x, float y, float z, float half)
        {
            if (Solid == null) return y - half < 0f;
            int x0 = Mathf.FloorToInt(x - half), x1 = Mathf.FloorToInt(x + half);
            int y0 = Mathf.FloorToInt(y - half), y1 = Mathf.FloorToInt(y + half);
            int z0 = Mathf.FloorToInt(z - half), z1 = Mathf.FloorToInt(z + half);
            for (int cx = x0; cx <= x1; cx++)
            for (int cy = y0; cy <= y1; cy++)
            for (int cz = z0; cz <= z1; cz++)
            {
                if (Solid(cx, cy, cz)) return true;
            }

            return false;
        }

        private void WriteChip(int index, Chip c)
        {
            float left = c.Life - c.Age;
            float s = left < 0.35f ? c.Size * (left / 0.35f) : c.Size;
            Quaternion q = Quaternion.Euler(c.Rx * Mathf.Rad2Deg, c.Ry * Mathf.Rad2Deg, c.Rz * Mathf.Rad2Deg);
            Vector3 ax = q * new Vector3(s, 0f, 0f), ay = q * new Vector3(0f, s, 0f), az = q * new Vector3(0f, 0f, s);
            float ox = c.X - (ax.x + ay.x + az.x) * 0.5f, oy = c.Y - (ax.y + ay.y + az.y) * 0.5f, oz = c.Z - (ax.z + ay.z + az.z) * 0.5f;
            int v = index * 24;
            for (int f = 0; f < 6; f++)
            {
                Vector3[] corners = VoxelMesher.FaceCorners[f];
                for (int i = 0; i < 4; i++, v++)
                {
                    Vector3 k = corners[i];
                    _chipVertices[v] = new Vector3(
                        ox + ax.x * k.x + ay.x * k.y + az.x * k.z,
                        oy + ax.y * k.x + ay.y * k.y + az.y * k.z,
                        oz + ax.z * k.x + ay.z * k.y + az.z * k.z);
                }
            }
        }

        private void Collapse(int index)
        {
            for (int v = index * 24, end = v + 24; v < end; v++) _chipVertices[v] = Vector3.zero;
        }

        // ================================================================== ribbons

        private void BuildTrailMesh()
        {
            _trails = new Trail[MaxTrails];
            const int points = TrailPoints + 1;
            _trailVertices = new Vector3[MaxTrails * points * 2];
            _trailColors = new Color[_trailVertices.Length];
            var triangles = new int[MaxTrails * (points - 1) * 6];
            int k = 0;
            for (int t = 0; t < MaxTrails; t++)
            {
                _trails[t] = new Trail();
                for (int p = 0; p < points - 1; p++)
                {
                    int v = (t * points + p) * 2;
                    triangles[k++] = v;
                    triangles[k++] = v + 1;
                    triangles[k++] = v + 2;
                    triangles[k++] = v + 2;
                    triangles[k++] = v + 1;
                    triangles[k++] = v + 3;
                }
            }

            var uvs = new Vector2[_trailVertices.Length];
            for (int i = 0; i < _trailVertices.Length; i++)
            {
                _trailVertices[i] = Vector3.zero;
                _trailColors[i] = new Color(1f, 1f, 1f, 0f);
                uvs[i] = new Vector2(0.5f, 0.5f);
            }

            _trailMesh = new Mesh();
            _trailMesh.name = "ChipTrails";
            _trailMesh.vertices = _trailVertices;
            _trailMesh.uv = uvs;
            _trailMesh.colors = _trailColors;
            _trailMesh.triangles = triangles;
            _trailMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200f);
            _trailObject = NewMesh("ChipTrails", transform, _trailMesh, _flatMaterial).gameObject;
            _trailObject.SetActive(false);
        }

        private int TakeTrail(float width)
        {
            for (int i = 0; i < MaxTrails; i++)
            {
                if (_trails[i].Used) continue;
                _trails[i].Used = true;
                _trails[i].Count = 0;
                _trails[i].Width = width;
                return i;
            }

            return -1;
        }

        private void FreeTrail(Chip c)
        {
            if (c.Trail < 0) return;
            _trails[c.Trail].Used = false;
            c.Trail = -1;
        }

        /// <summary>Stored points = path of the last 0.6 s; the last entry is always the chip itself.</summary>
        private void TrackTrail(Trail t, Chip c)
        {
            int drop = 0;
            while (drop < t.Count && _time - t.T[drop] > _trailTime) drop++;
            bool add = t.Count == 0;
            if (!add)
            {
                int last = t.Count - 1;
                float dx = c.X - t.X[last], dy = c.Y - t.Y[last], dz = c.Z - t.Z[last];
                add = _time - t.T[last] >= TrailStep && dx * dx + dy * dy + dz * dz >= 0.0036f;
            }

            if (add && t.Count - drop >= TrailPoints) drop++;
            if (drop > 0)
            {
                t.Count -= drop;
                for (int i = 0; i < t.Count; i++)
                {
                    t.X[i] = t.X[i + drop];
                    t.Y[i] = t.Y[i + drop];
                    t.Z[i] = t.Z[i + drop];
                    t.T[i] = t.T[i + drop];
                }
            }

            if (add)
            {
                t.X[t.Count] = c.X;
                t.Y[t.Count] = c.Y;
                t.Z[t.Count] = c.Z;
                t.T[t.Count] = _time;
                t.Count++;
            }

            // head = the chip (not stored, sits right behind the stored points)
            t.X[t.Count] = c.X;
            t.Y[t.Count] = c.Y;
            t.Z[t.Count] = c.Z;
            t.T[t.Count] = c.Resting ? -100f : _time;
        }

        private void WriteTrails()
        {
            Vector3 eye = _camera.position;
            const int points = TrailPoints + 1;
            for (int s = 0; s < MaxTrails; s++)
            {
                Trail t = _trails[s];
                int first = s * points * 2;
                int n = t.Used ? t.Count + 1 : 0;
                if (n < 2)
                {
                    for (int v = first; v < first + points * 2; v++) _trailVertices[v] = Vector3.zero;
                    continue;
                }

                for (int p = 0; p < points; p++)
                {
                    int i = Mathf.Min(p, n - 1), a = Mathf.Max(0, i - 1), b = Mathf.Min(n - 1, i + 1);
                    float x = t.X[i], y = t.Y[i], z = t.Z[i];
                    float tx = t.X[b] - t.X[a], ty = t.Y[b] - t.Y[a], tz = t.Z[b] - t.Z[a];
                    float ex = eye.x - x, ey = eye.y - y, ez = eye.z - z;
                    float cx = ty * ez - tz * ey, cy = tz * ex - tx * ez, cz = tx * ey - ty * ex;
                    float length = Mathf.Sqrt(cx * cx + cy * cy + cz * cz);
                    float k = i / (float)(n - 1) * (1f - Mathf.Min(1f, (_time - t.T[i]) / _trailTime));
                    float w = length > 0.000001f ? 0.5f * t.Width * k / length : 0f;
                    Color color = new Color(1f, 1f, 1f, _trailAlpha * k * k);
                    int v = first + p * 2;
                    _trailVertices[v] = new Vector3(x + cx * w, y + cy * w, z + cz * w);
                    _trailVertices[v + 1] = new Vector3(x - cx * w, y - cy * w, z - cz * w);
                    _trailColors[v] = color;
                    _trailColors[v + 1] = color;
                }
            }

            _trailMesh.vertices = _trailVertices;
            _trailMesh.colors = _trailColors;
        }

        // ================================================================== flash / plot

        private void TickFlash(float dt)
        {
            if (_flashAge >= 1f) return;
            _flash.localScale = _flashSize + Vector3.one * (0.6f * _flashAge);
            _flashMaterial.color = new Color(1f, 1f, 1f, 0.85f * (1f - _flashAge));
            _flashAge += dt / 0.26f;
            if (_flashAge >= 1f) _flash.gameObject.SetActive(false);
        }

        private void TickPlot(float dt)
        {
            _plotFade = Mathf.MoveTowards(_plotFade, _plotFadeTarget, dt * 2f);
            bool show = _plotFade > 0f;
            if (_rim.gameObject.activeSelf != show) _rim.gameObject.SetActive(show);
            if (_plotGlow != null && _plotGlow.gameObject.activeSelf != show) _plotGlow.gameObject.SetActive(show);
            if (!show) return;
            float pulse = 0.5f + 0.5f * Mathf.Sin(4f * Time.time);
            _rimMaterial.color = new Color(_plotColor.r, _plotColor.g, _plotColor.b, _plotFade * (0.6f + 0.4f * pulse));
            if (_plotGlow != null)
            {
                _plotGlow.color = new Color(_plotColor.r, _plotColor.g, _plotColor.b, _plotFade * (0.25f + 0.25f * pulse));
                _plotGlow.transform.Rotate(0f, 0f, 20f * dt);
            }
        }
    }
}
