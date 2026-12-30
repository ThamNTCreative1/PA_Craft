using UnityEngine;

namespace CherryGame
{
    /// <summary>
    /// Ngắm bằng tâm giữa màn hình (raycast voxel) và đặt khối đang cầm xuống thế giới.
    /// Hiện khung viền ở ô sẽ đặt. Không dùng Physics – tương thích Luna.
    /// </summary>
    public class BlockPlacer : MonoBehaviour
    {
        public Camera cam;
        public VoxelWorld world;
        public Hotbar hotbar;
        public BlockCharacter character;
        public Transform player;
        [Tooltip("Khung viền hiển thị ô sẽ đặt")] public Transform outline;
        [Tooltip("Nơi chứa các khối đã đặt")] public Transform placedRoot;

        [Tooltip("Khoảng cách tối đa từ nhân vật tới ô đặt")] public float reach = 6f;
        public int maxBlocks = 300;
        public float playerRadius = 0.3f;
        public float playerHeight = 1.8f;
        [Tooltip("Vị trí tâm ngắm trên màn hình (0..1)")] public Vector2 aimViewport = new Vector2(0.5f, 0.5f);

        public System.Action OnPlaced;
        public int PlacedCount { get; private set; }
        public bool HasTarget { get { return hasTarget; } }

        bool hasTarget;
        int tx, ty, tz;
        float tOffset; // lệch dọc (-0.5 khi đặt lên phiến/nền nửa khối để khít mặt)

        void Start()
        {
            if (cam == null) cam = Camera.main;
            if (world == null) world = VoxelWorld.Instance;
            if (outline != null) outline.gameObject.SetActive(false);
        }

        void Update()
        {
            UpdateTarget();
#if !UNITY_LUNA
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.F)) TryPlace();
#endif
        }

        ItemDefinition CurrentItem()
        {
            ItemDefinition it = hotbar != null ? hotbar.SelectedItem : null;
            if (it == null || !it.placeable || it.heldPrefab == null) return null;
            return it;
        }

        void UpdateTarget()
        {
            hasTarget = false;
            ItemDefinition it = CurrentItem();
            if (it != null && cam != null && world != null && player != null)
            {
                Ray ray = cam.ViewportPointToRay(new Vector3(aimViewport.x, aimViewport.y, 0f));
                float maxDist = Vector3.Distance(cam.transform.position, player.position) + reach + 1f;
                int hx, hy, hz, nx, ny, nz;
                if (world.Raycast(ray.origin, ray.direction, maxDist, out hx, out hy, out hz, out nx, out ny, out nz))
                {
                    int px = hx + nx, py = hy + ny, pz = hz + nz;
                    if ((nx != 0 || ny != 0 || nz != 0) && CanPlaceAt(it, px, py, pz))
                    {
                        hasTarget = true; tx = px; ty = py; tz = pz; tOffset = BaseOffset(px, py, pz);
                    }
                }
            }
            if (outline != null)
            {
                if (outline.gameObject.activeSelf != hasTarget) outline.gameObject.SetActive(hasTarget);
                if (hasTarget)
                {
                    bool door = it.shape == PlaceShape.Door;
                    bool slab = it.shape == PlaceShape.Slab;
                    float h = door ? 2f : slab ? 0.5f : 1f;
                    outline.position = new Vector3(tx + 0.5f, ty + tOffset + h * 0.5f, tz + 0.5f);
                    outline.localScale = new Vector3(1f, h, 1f);
                }
            }
        }

        /// <summary>Độ lệch để khối nằm khít trên mặt đỡ bên dưới (phiến, nền nửa khối, khối đã lệch).</summary>
        float BaseOffset(int x, int y, int z)
        {
            float below;
            if (world.TryGetPlacedTop(x, y - 1, z, out below))
            {
                float o = below - y;
                return (o < 0f && o > -1f) ? o : 0f;
            }
            float g = world.SurfaceAt(x + 0.5f, z + 0.5f);
            if (y - 1 < g)
            {
                float o = g - y;
                return (o < 0f && o > -1f) ? o : 0f;
            }
            return 0f;
        }

        bool CanPlaceAt(ItemDefinition it, int x, int y, int z)
        {
            if (!world.InBounds(x, z)) return false;
            if (world.IsSolid(x, y, z)) return false;
            bool door = it.shape == PlaceShape.Door;
            if (door && world.IsSolid(x, y + 1, z)) return false;
            // tầm với
            Vector3 c = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f);
            Vector3 p = player.position + Vector3.up * 1f;
            if ((c - p).sqrMagnitude > reach * reach) return false;
            // không đặt đè lên nhân vật
            float top = y + (door ? 2f : 1f);
            Vector3 pp = player.position;
            bool overlapX = x < pp.x + playerRadius && x + 1 > pp.x - playerRadius;
            bool overlapZ = z < pp.z + playerRadius && z + 1 > pp.z - playerRadius;
            bool overlapY = y < pp.y + playerHeight && top > pp.y + 0.01f;
            if (overlapX && overlapZ && overlapY) return false;
            return true;
        }

        /// <summary>Gọi từ nút Đặt khối.</summary>
        public bool TryPlace()
        {
            ItemDefinition it = CurrentItem();
            if (it == null || !hasTarget || PlacedCount >= maxBlocks) return false;

            Vector3 pos;
            Quaternion rot = Quaternion.identity;
            float height = 1f;
            float oy = tOffset;
            if (it.shape == PlaceShape.Slab) { pos = new Vector3(tx + 0.5f, ty + oy + 0.5f, tz + 0.5f); height = 0.5f; }
            else if (it.shape == PlaceShape.Door)
            {
                pos = new Vector3(tx + 0.5f, ty + oy + 1f, tz + 0.5f);
                // cửa quay về phía nhân vật (bội số 90 độ)
                float yaw = Mathf.Round(player.eulerAngles.y / 90f) * 90f;
                rot = Quaternion.Euler(0f, yaw, 0f);
            }
            else pos = new Vector3(tx + 0.5f, ty + oy + 0.5f, tz + 0.5f);

            GameObject go = Instantiate(it.heldPrefab, pos, rot, placedRoot);
            go.name = it.displayName + "_" + PlacedCount;
            go.AddComponent<PopIn>();

            world.AddPlaced(tx, ty, tz, ty + oy + height);
            if (it.shape == PlaceShape.Door) world.AddPlaced(tx, ty + 1, tz, ty + oy + 2f);

            if (character != null) character.Swing();
            if (GameAudio.Instance != null) GameAudio.Instance.PlayPlace(it.placeSound);
            PlacedCount++;
            if (OnPlaced != null) OnPlaced();
            UpdateTarget();
            return true;
        }
    }
}
