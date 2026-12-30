using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CherryGame
{
    public enum BoxFace { Front, Back, Right, Left, Top, Bottom }

    /// <summary>Tiện ích dựng mesh dạng hộp (voxel) với UV tuỳ chỉnh cho từng mặt.</summary>
    public class BlockMeshBuilder
    {
        readonly List<Vector3> verts = new List<Vector3>();
        readonly List<Vector3> norms = new List<Vector3>();
        readonly List<Vector2> uvs = new List<Vector2>();
        readonly List<int> tris = new List<int>();

        /// <summary>Thêm 1 quad. Các góc được liệt kê theo cách nhìn từ bên ngoài: dưới-trái, dưới-phải, trên-phải, trên-trái.</summary>
        public void Quad(Vector3 bl, Vector3 br, Vector3 tr, Vector3 tl, Rect uv)
        {
            int s = verts.Count;
            verts.Add(bl); verts.Add(br); verts.Add(tr); verts.Add(tl);
            var n = Vector3.Cross(tl - bl, tr - bl).normalized;
            for (int i = 0; i < 4; i++) norms.Add(n);
            uvs.Add(new Vector2(uv.xMin, uv.yMin)); uvs.Add(new Vector2(uv.xMax, uv.yMin));
            uvs.Add(new Vector2(uv.xMax, uv.yMax)); uvs.Add(new Vector2(uv.xMin, uv.yMax));
            tris.Add(s); tris.Add(s + 3); tris.Add(s + 2);
            tris.Add(s); tris.Add(s + 2); tris.Add(s + 1);
        }

        /// <summary>Thêm 1 hộp từ min đến max. Hàm uvFor trả về rect UV cho từng mặt, hoặc null để bỏ mặt đó.</summary>
        public void Box(Vector3 a, Vector3 b, System.Func<BoxFace, Rect?> uvFor)
        {
            float x0 = a.x, y0 = a.y, z0 = a.z, x1 = b.x, y1 = b.y, z1 = b.z;
            Rect? r;
            if ((r = uvFor(BoxFace.Front)).HasValue) Quad(new Vector3(x1, y0, z1), new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), r.Value);
            if ((r = uvFor(BoxFace.Back)).HasValue) Quad(new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x0, y1, z0), r.Value);
            if ((r = uvFor(BoxFace.Right)).HasValue) Quad(new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), r.Value);
            if ((r = uvFor(BoxFace.Left)).HasValue) Quad(new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), r.Value);
            if ((r = uvFor(BoxFace.Top)).HasValue) Quad(new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), r.Value);
            if ((r = uvFor(BoxFace.Bottom)).HasValue) Quad(new Vector3(x1, y0, z0), new Vector3(x0, y0, z0), new Vector3(x0, y0, z1), new Vector3(x1, y0, z1), r.Value);
        }

        public Mesh ToMesh(string name)
        {
            var m = new Mesh { name = name };
            if (verts.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(verts); m.SetNormals(norms); m.SetUVs(0, uvs); m.SetTriangles(tris, 0);
            m.RecalculateBounds(); m.RecalculateTangents();
            return m;
        }

        /// <summary>Rect UV theo pixel (gốc ở góc trên-trái ảnh, như trong file skin).</summary>
        public static Rect PixelRect(float px, float py, float w, float h, float texW, float texH)
        {
            return Rect.MinMaxRect(px / texW, 1f - (py + h) / texH, (px + w) / texW, 1f - py / texH);
        }

        /// <summary>UV kiểu skin Minecraft cho hộp kích thước (w,h,d) tại vị trí (u,v) trên skin.</summary>
        public static Rect SkinRect(BoxFace f, int u, int v, int w, int h, int d, int tex = 64)
        {
            switch (f)
            {
                case BoxFace.Right: return PixelRect(u, v + d, d, h, tex, tex);
                case BoxFace.Front: return PixelRect(u + d, v + d, w, h, tex, tex);
                case BoxFace.Left: return PixelRect(u + d + w, v + d, d, h, tex, tex);
                case BoxFace.Back: return PixelRect(u + d + w + d, v + d, w, h, tex, tex);
                case BoxFace.Top: return PixelRect(u + d, v, w, d, tex, tex);
                default: return PixelRect(u + d + w, v, w, d, tex, tex);
            }
        }
    }
}
