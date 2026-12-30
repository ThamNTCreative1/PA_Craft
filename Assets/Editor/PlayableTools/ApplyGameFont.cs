// Editor-only: chép font FFF Forward vào project và đổi font cho mọi Text trong scene.
// Chỉ đổi font, không đụng vị trí / kích thước / màu / cỡ chữ của UI.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ApplyGameFont
{
    const string Src = @"E:\ProjectUnity\UAC_V84\.noah\attachments\file_97377259b6bc\FFFFORWA (2).TTF";
    public const string FontPath = "Assets/UI/Fonts/FFFFORWA.ttf";

    [MenuItem("Tools/Playable/Monster/4 Apply Game Font")]
    public static void Apply()
    {
        if (!File.Exists(FontPath))
        {
            if (!File.Exists(Src)) { Debug.LogError("[Font] Không thấy file font: " + Src); return; }
            Directory.CreateDirectory("Assets/UI/Fonts");
            File.Copy(Src, FontPath);
            AssetDatabase.ImportAsset(FontPath, ImportAssetOptions.ForceSynchronousImport);
        }
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) { Debug.LogError("[Font] Import font lỗi: " + FontPath); return; }

        int n = 0;
        foreach (var t in Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Undo.RecordObject(t, "Apply Game Font");
            t.font = font;
            EditorUtility.SetDirty(t);
            n++;
        }
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Font] Đã đổi font " + n + " Text sang " + font.name);
    }
}
