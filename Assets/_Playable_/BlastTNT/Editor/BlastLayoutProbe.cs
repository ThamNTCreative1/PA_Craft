using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BlastTNTEditor
{
    /// <summary>Editor-only: measures the HUD / end card rects on screen (top-left origin) for layout.py.</summary>
    public static class BlastLayoutProbe
    {
        private static readonly string[][] Items =
        {
            new[] { "ballCounter", "Canvas/SafeRoot/HUD/BallCounter" },
            new[] { "round", "Canvas/SafeRoot/HUD/Round" },
            new[] { "download", "Canvas/SafeRoot/DownloadButton" },
            new[] { "tip", "Canvas/SafeRoot/HUD/Tip/Text" },
            new[] { "banner", "Canvas/SafeRoot/Banner/Text" },
            new[] { "endTitle", "Canvas/EndCard/Panel/WinTitle/Ribbon" },
            new[] { "endSub", "Canvas/EndCard/Panel/Sub" },
            new[] { "endButton", "Canvas/EndCard/PlayButton" },
        };

        /// <summary>JSON sample for one viewport; text items use their glyph bounds, others their rect.</summary>
        public static string Sample(string state, int left, int top, int right, int bottom, bool endCard)
        {
            int w = Screen.width, h = Screen.height;
            GameObject end = GameObject.Find("Canvas").transform.Find("EndCard").gameObject;
            bool wasActive = end.activeSelf;
            if (endCard != wasActive) end.SetActive(endCard);
            // HUD samples always include the banner with its longest message at rest scale
            Transform banner = GameObject.Find("Canvas").transform.Find("SafeRoot/Banner");
            bool bannerWas = banner.gameObject.activeSelf;
            Vector3 bannerScale = banner.localScale;
            var bannerText = banner.GetComponentInChildren<TMPro.TMP_Text>(true);
            string bannerMsg = bannerText.text;
            if (!endCard)
            {
                banner.gameObject.SetActive(true);
                banner.localScale = Vector3.one;
                bannerText.text = "OUT OF BALLS!";
            }

            Canvas.ForceUpdateCanvases();
            var sb = new StringBuilder();
            sb.Append("{\"state\":\"").Append(state).Append("\",\"viewport\":[").Append(w).Append(',').Append(h)
                .Append("],\"insets\":[").Append(left).Append(',').Append(top).Append(',').Append(right).Append(',').Append(bottom).Append("],\"items\":{");
            bool first = true;
            var names = new List<string>();
            foreach (string[] it in Items)
            {
                bool isEnd = it[1].StartsWith("Canvas/EndCard");
                if (isEnd != endCard && it[0] != "download") continue; // DOWNLOAD is on both screens
                GameObject go = GameObject.Find(it[1]);
                if (go == null) go = FindInactive(it[1]);
                if (go == null || !go.activeInHierarchy) continue;
                Rect r = ScreenRect(go);
                if (!first) sb.Append(',');
                first = false;
                names.Add(it[0]);
                sb.Append('"').Append(it[0]).Append("\":[").Append(Mathf.RoundToInt(r.x)).Append(',').Append(Mathf.RoundToInt(r.y))
                    .Append(',').Append(Mathf.RoundToInt(r.width)).Append(',').Append(Mathf.RoundToInt(r.height)).Append(']');
            }

            sb.Append("},\"separate\":[");
            first = true;
            for (int i = 0; i < names.Count; i++)
            for (int j = i + 1; j < names.Count; j++)
            {
                if (!first) sb.Append(',');
                first = false;
                sb.Append("[\"").Append(names[i]).Append("\",\"").Append(names[j]).Append("\"]");
            }

            sb.Append("]}");
            if (endCard != wasActive) end.SetActive(wasActive);
            bannerText.text = bannerMsg;
            banner.localScale = bannerScale;
            banner.gameObject.SetActive(bannerWas);
            return sb.ToString();
        }

        private static GameObject FindInactive(string path)
        {
            string[] parts = path.Split('/');
            GameObject root = GameObject.Find(parts[0]);
            if (root == null) return null;
            Transform t = root.transform;
            for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]);
            return t != null ? t.gameObject : null;
        }

        private static Rect ScreenRect(GameObject go)
        {
            var text = go.GetComponent<TMPro.TMP_Text>();
            var rt = (RectTransform)go.transform;
            int h = Screen.height;
            if (text != null)
            {
                // glyph bounds (the text rect itself is larger than what is drawn)
                text.ForceMeshUpdate(true, true);
                Bounds lb = text.textBounds;
                Vector3 p0 = rt.TransformPoint(lb.min);
                Vector3 p1 = rt.TransformPoint(lb.max);
                return new Rect(Mathf.Min(p0.x, p1.x), h - Mathf.Max(p0.y, p1.y), Mathf.Abs(p1.x - p0.x), Mathf.Abs(p1.y - p0.y));
            }

            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            float x0 = Mathf.Min(c[0].x, c[2].x), x1 = Mathf.Max(c[0].x, c[2].x);
            float y0 = Mathf.Min(c[0].y, c[2].y), y1 = Mathf.Max(c[0].y, c[2].y);
            return new Rect(x0, h - y1, x1 - x0, y1 - y0);
        }
    }
}
