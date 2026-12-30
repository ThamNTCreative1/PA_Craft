using UnityEngine;

// Một vùng block của castle; bị phá trong 1 lần đập.
public class CastleRegion : MonoBehaviour
{
    public Mesh[] debrisMeshes;   // cube nhỏ mang màu của vùng
    public Vector3 size;          // kích thước bounds (world, chưa nhân scale)
    public float height;          // chiều cao cao nhất của vùng
    public GameObject rubble;     // nền đổ nát hiện ra khi khối vỡ (mặt đất chỉ lún nhẹ)
    public float floorHeight;     // độ cao (local castle) mặt đổ nát

    public Vector3 Center
    {
        get { return transform.position + Vector3.up * (height * 0.5f * transform.lossyScale.y); }
    }
}
