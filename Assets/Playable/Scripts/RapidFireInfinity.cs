using UnityEngine;
using UnityEngine.UI;
namespace RapidFire
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RapidFireInfinity : MaskableGraphic
    {
        public Vector2 Point(float t) { return new Vector2(Mathf.Cos(t) * rectTransform.rect.width * .46f, Mathf.Sin(t * 2f) * rectTransform.rect.height * .44f); }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            for (int i = 0; i < 96; i++)
            {
                Vector2 a = Point(i * Mathf.PI * 2f / 96f), b = Point((i + 1) * Mathf.PI * 2f / 96f);
                Vector2 d = (b - a).normalized; Vector2 n = new Vector2(-d.y, d.x) * 3f;
                int k = vh.currentVertCount;
                vh.AddVert(a - n, color, Vector2.zero); vh.AddVert(a + n, color, Vector2.zero);
                vh.AddVert(b + n, color, Vector2.zero); vh.AddVert(b - n, color, Vector2.zero);
                vh.AddTriangle(k, k + 1, k + 2); vh.AddTriangle(k, k + 2, k + 3);
            }
        }
    }
}
