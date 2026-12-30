using System.Collections.Generic;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chữ to hơn + viền đậm (TextOutline, chạy ổn trên Luna) cho toàn bộ UI.
/// Menu: Tools/Cherry Map/Apply Text Style (cũng được gọi cuối Setup Intro Card + Tutorial).
/// </summary>
public static class TextStyleSetup
{
    // đường dẫn -> (cỡ ngang, cỡ dọc)
    static readonly Dictionary<string, Vector2Int> Sizes = new Dictionary<string, Vector2Int>
    {
        { "GameUI/HUD/Level", new Vector2Int(60, 60) },
        { "GameUI/HUD/ItemName", new Vector2Int(48, 48) },
        { "GameUI/PlaceButton/Label", new Vector2Int(42, 42) },
        { "GameUI/InGameCTA/Label", new Vector2Int(46, 46) },
        { "IntroUI/Content/Title", new Vector2Int(78, 64) },
        { "IntroUI/Content/ReadyButton/Label", new Vector2Int(76, 76) },
        { "TutorialUI/Group/Hint", new Vector2Int(72, 60) },
        { "EndCardUI/EndCard/Title", new Vector2Int(100, 70) },
        { "EndCardUI/EndCard/CTA/Label", new Vector2Int(88, 88) },
    };

    [MenuItem("Tools/Cherry Map/Apply Text Style")]
    public static void ApplyMenu()
    {
        Apply();
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    public static void Apply()
    {
        // 1. cỡ chữ (kể cả trong ResponsiveUI để không bị ghi đè lúc chạy)
        foreach (var kv in Sizes)
        {
            var go = FindPath(kv.Key);
            if (go == null) continue;
            var t = go.GetComponent<Text>();
            if (t == null) continue;
            t.fontSize = kv.Value.x;
            t.color = new Color(t.color.r, t.color.g, t.color.b, 1f);
            var rt = t.rectTransform;
            if (rt.sizeDelta.y < kv.Value.x * 1.4f) rt.sizeDelta = new Vector2(rt.sizeDelta.x, kv.Value.x * 1.4f);
            EditorUtility.SetDirty(t);
            foreach (var ui in Object.FindObjectsByType<ResponsiveUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (ui.texts == null) continue;
                foreach (var e in ui.texts) if (e != null && e.target == t) { e.landscapeSize = kv.Value.x; e.portraitSize = kv.Value.y; EditorUtility.SetDirty(ui); }
            }
        }

        // 2. thay Outline/Shadow bằng TextOutline
        int n = 0;
        foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.name.EndsWith("_Outline") || t.name.EndsWith("_Shadow")) { Object.DestroyImmediate(t.gameObject); continue; }
            Color oc = new Color(0f, 0f, 0f, 0.95f);
            foreach (var o in t.GetComponents<Outline>()) { oc = o.effectColor; oc.a = 1f; Object.DestroyImmediate(o); }
            foreach (var s in t.GetComponents<Shadow>()) Object.DestroyImmediate(s);
            var to = t.GetComponent<TextOutline>(); if (to == null) to = t.gameObject.AddComponent<TextOutline>();
            // tối màu viền thêm cho chữ nổi rõ trên nền sáng
            to.outlineColor = new Color(oc.r * 0.6f, oc.g * 0.6f, oc.b * 0.6f, 1f);
            to.shadow = true;
            to.shadowColor = new Color(0f, 0f, 0f, 0.55f);
            to.thickness = 0f;
            t.fontStyle = FontStyle.Normal;
            EditorUtility.SetDirty(t);
            n++;
        }
        foreach (var ui in Object.FindObjectsByType<ResponsiveUI>(FindObjectsInactive.Include, FindObjectsSortMode.None)) ui.Apply();
        Debug.Log("[TextStyleSetup] Đã tăng cỡ chữ và gắn viền cho " + n + " Text.");
    }

    static GameObject FindPath(string path)
    {
        int slash = path.IndexOf('/');
        var root = GameObject.Find(slash < 0 ? path : path.Substring(0, slash));
        if (root == null) return null;
        if (slash < 0) return root;
        var t = root.transform.Find(path.Substring(slash + 1));
        return t != null ? t.gameObject : null;
    }
}
