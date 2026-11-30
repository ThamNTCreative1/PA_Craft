using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class HudMotionProbe
{
    static HudMotionProbe() { EditorApplication.delayCall += Run; }

    static void Run()
    {
        var scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var ui = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scenes/Gameplay UI.prefab"), scene);
            var field = new SerializedObject(ui.GetComponent<Saeeh.EggHud>()).FindProperty("hudButtons");
            var button = (UnityEngine.UI.Button)field.GetArrayElementAtIndex(0).objectReferenceValue;
            var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            var camObject = new GameObject("Test camera");
            SceneManager.MoveGameObjectToScene(camObject, scene);
            var cam = camObject.AddComponent<Camera>();
            Canvas.ForceUpdateCanvases();
            Vector2 initial = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, button.transform.position);
            float drift = 0;
            for (int i = 1; i <= 90; i++)
            {
                cam.transform.SetPositionAndRotation(new Vector3(i, 2, -i), Quaternion.Euler(20, 4*i, 0));
                Canvas.ForceUpdateCanvases();
                var pixel = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, button.transform.position);
                drift = Mathf.Max(drift, Vector2.Distance(initial, pixel));
            }
            File.WriteAllText("Temp/hud-motion-result.txt", canvas.renderMode + " camera=" + (canvas.worldCamera ? "assigned" : "none") + " maxDrift=" + drift + " button=" + button.name);
        }
        catch (System.Exception e) { File.WriteAllText("Temp/hud-motion-result.txt", e.ToString()); }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
