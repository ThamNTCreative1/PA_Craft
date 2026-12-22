using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Open-sea map around the building (like the "build on water" reference playable): a flat
    /// layer of water blocks whose top is at y = 0, so the building's first layer stands on the water.
    /// Generated at runtime (keeps the playable small), split in chunks to stay under 65k vertices.
    /// </summary>
    public class WaterWorld : MonoBehaviour
    {
        [SerializeField] private Material _material;
        // building footprint centre (Vector2: Luna does not deserialize Vector3Int)
        [SerializeField] private Vector2 _center = new Vector2(18f, 17f);
        [SerializeField] private int _radius = 90;
        [SerializeField] private int _chunk = 40;

        private void Awake()
        {
            Generate();
        }

        public void Generate()
        {
            int cx = Mathf.RoundToInt(_center.x), cz = Mathf.RoundToInt(_center.y);
            int minX = cx - _radius, maxX = cx + _radius;
            int minZ = cz - _radius, maxZ = cz + _radius;
            var b = new VoxelMesher.Builder();
            int index = 0;
            for (int x0 = minX; x0 < maxX; x0 += _chunk)
            for (int z0 = minZ; z0 < maxZ; z0 += _chunk)
            {
                b.Clear();
                for (int x = x0; x < Mathf.Min(x0 + _chunk, maxX); x++)
                for (int z = z0; z < Mathf.Min(z0 + _chunk, maxZ); z++)
                {
                    b.AddFace(new Vector3(x, -1f, z), 2, VoxelMesher.Water);
                }

                AddMesh("Water_" + index++, b);
            }
        }

        private void AddMesh(string name, VoxelMesher.Builder b)
        {
            if (b.Vertices.Count == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.ToMesh(name);
            go.AddComponent<MeshRenderer>().sharedMaterial = _material;
        }
    }
}
