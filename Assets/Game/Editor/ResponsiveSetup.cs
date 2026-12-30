using System.Collections.Generic;
using CherryGame;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gắn ResponsiveUI cho các Canvas để UI đẹp ở cả màn hình ngang (1920x1080) và dọc (1080x1920).
/// Menu: Tools/Cherry Map/Setup Responsive UI (cũng được gọi cuối Setup Intro Card + Tutorial).
/// </summary>
public static class ResponsiveSetup
{
    static readonly Vector2 C = new Vector2(0.5f, 0.5f);
    static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
    static readonly Vector2 BL = new Vector2(0f, 0f);
    static readonly Vector2 BR = new Vector2(1f, 0f);
    static readonly Vector2 TL = new Vector2(0f, 1f);
    static readonly Vector2 TR = new Vector2(1f, 1f);
    static readonly Vector2 Top = new Vector2(0.5f, 1f);

    [MenuItem("Tools/Cherry Map/Setup Responsive UI")]
    public static void SetupMenu()
    {
        Setup();
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    public static void Setup()
    {
        // ---- GameUI
        var r = Begin("GameUI");
        if (r != null)
        {
            Rect(r, "HUD", Bottom, new Vector2(0, 16), 1f, Bottom, new Vector2(0, 40), 1.15f, false);
            Rect(r, "MoveJoystick", BL, new Vector2(230, 230), 1f, BL, new Vector2(210, 560), 1.1f, false);
            Rect(r, "PlaceButton", BR, new Vector2(-230, 260), 1f, BR, new Vector2(-210, 560), 1f, true);
            Rect(r, "InGameCTA", TL, new Vector2(190, -80), 1f, TL, new Vector2(180, -95), 1f, false);
            Rect(r, "Crosshair", C, Vector2.zero, 1f, C, Vector2.zero, 1f, false); // phải đúng tâm (BlockPlacer ngắm 0.5,0.5)
            End(r);
        }
        // ---- EndCardUI
        r = Begin("EndCardUI");
        if (r != null)
        {
            Rect(r, "EndCard/Title", C, new Vector2(0, 170), 1f, C, new Vector2(0, 330), 1f, true);
            Rect(r, "EndCard/CTA", C, new Vector2(0, -170), 1f, C, new Vector2(0, -260), 1f, true);
            Txt(r, "EndCard/Title", 96, 64);
            End(r);
        }
        // ---- IntroUI
        r = Begin("IntroUI");
        if (r != null)
        {
            Rect(r, "Content/Title", C, new Vector2(0, 375), 1f, C, new Vector2(0, 480), 1f, false);
            Rect(r, "Content/ReadyButton", C, new Vector2(0, -410), 1f, C, new Vector2(0, -480), 1f, true);
            Rect(r, "MinimizedSlot", TR, new Vector2(-105, -108), 1f, TR, new Vector2(-100, -115), 1f, false);
            Txt(r, "Content/Title", 64, 54);
            End(r);
        }
        // ---- TutorialUI
        r = Begin("TutorialUI");
        if (r != null)
        {
            Rect(r, "Group/Hint", Top, new Vector2(0, -230), 1f, Top, new Vector2(0, -320), 1f, false);
            Txt(r, "Group/Hint", 54, 46);
            End(r);
        }
        Debug.Log("[ResponsiveSetup] Đã gắn ResponsiveUI cho GameUI, EndCardUI, IntroUI, TutorialUI.");
    }

    // ===================================================================== helpers
    class Pending { public ResponsiveUI ui; public List<ResponsiveUI.RectEntry> rects = new List<ResponsiveUI.RectEntry>(); public List<ResponsiveUI.TextEntry> texts = new List<ResponsiveUI.TextEntry>(); }

    static Pending Begin(string canvasName)
    {
        var go = GameObject.Find(canvasName);
        if (go == null) return null;
        var ui = go.GetComponent<ResponsiveUI>(); if (!ui) ui = go.AddComponent<ResponsiveUI>();
        ui.scaler = go.GetComponent<CanvasScaler>();
        return new Pending { ui = ui };
    }

    static void Rect(Pending p, string path, Vector2 la, Vector2 lp, float ls, Vector2 pa, Vector2 pp, float ps, bool keepScale)
    {
        var t = p.ui.transform.Find(path) as RectTransform;
        if (t == null) { Debug.LogWarning("[ResponsiveSetup] Không thấy " + p.ui.name + "/" + path); return; }
        p.rects.Add(new ResponsiveUI.RectEntry
        {
            target = t,
            landscapeAnchor = la, landscapePos = lp, landscapeScale = ls,
            portraitAnchor = pa, portraitPos = pp, portraitScale = ps,
            keepScale = keepScale
        });
    }

    static void Txt(Pending p, string path, int land, int port)
    {
        var t = p.ui.transform.Find(path);
        var text = t != null ? t.GetComponent<Text>() : null;
        if (text == null) return;
        p.texts.Add(new ResponsiveUI.TextEntry { target = text, landscapeSize = land, portraitSize = port });
    }

    static void End(Pending p)
    {
        p.ui.rects = p.rects.ToArray();
        p.ui.texts = p.texts.ToArray();
        p.ui.Apply(); // áp bố cục ngang (mặc định) ngay trong editor
        EditorUtility.SetDirty(p.ui);
    }
}
