using Playable;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// One-time authoring tool: builds the EndCard UI under the same parent as Win_Panel
// and wires it into GameManager. If an EndCard already exists it is NOT rebuilt
// (only re-linked), so hand-tuned layout is never overwritten.
public static class EndCardCreator
{
    private const string GameName = "Craft Builder:\n3D Block World";
    private const string ButtonSpritePath = "Assets/_Playable_/2D Texture/UI/btn_play_green.png";
    private const string FontPath = "Assets/TextMesh Pro/Fonts/FFFFORWA SDF.asset";

    [MenuItem("Playable/Create EndCard")]
    public static void Create()
    {
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        if (gm == null)
        {
            EditorUtility.DisplayDialog("EndCard", "GameManager not found in the open scene.", "OK");
            return;
        }

        var gmSo = new SerializedObject(gm);
        var endCardProp = gmSo.FindProperty("_endCard");

        var existing = Object.FindFirstObjectByType<EndCard>(FindObjectsInactive.Include);
        if (existing != null)
        {
            endCardProp.objectReferenceValue = existing;
            gmSo.ApplyModifiedProperties();
            Selection.activeGameObject = existing.gameObject;
            Debug.Log("[EndCard] Already exists – linked to GameManager, layout untouched.");
            return;
        }

        var winPanel = gmSo.FindProperty("_winPanel").objectReferenceValue as Component;
        Transform parent = winPanel != null ? winPanel.transform.parent : Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include)?.transform;
        if (parent == null)
        {
            EditorUtility.DisplayDialog("EndCard", "No Canvas found.", "OK");
            return;
        }

        var buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ButtonSpritePath);
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        // Root: full-screen dim that blocks gameplay input.
        var root = NewUI("EndCard", parent);
        Stretch(root);
        var dim = root.gameObject.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.75f);

        // Panel
        var panel = NewUI("Panel", root);
        panel.sizeDelta = new Vector2(760f, 680f);

        // Game name
        var title = NewUI("Txt_GameName", panel);
        title.anchoredPosition = new Vector2(0f, 90f);
        title.sizeDelta = new Vector2(640f, 300f);
        var titleTxt = title.gameObject.AddComponent<TextMeshProUGUI>();
        titleTxt.text = GameName;
        if (font) titleTxt.font = font;
        titleTxt.fontSize = 110f;
        titleTxt.color = new Color(1f, 0.92f, 0.2f);
        titleTxt.alignment = TextAlignmentOptions.Center;
        titleTxt.textWrappingMode = TextWrappingModes.Normal;
        titleTxt.raycastTarget = false;

        // Play button
        var btn = NewUI("Btn_Play", panel);
        btn.anchoredPosition = new Vector2(0f, -190f);
        btn.sizeDelta = new Vector2(520f, 150f);
        var btnImg = btn.gameObject.AddComponent<Image>();
        btnImg.sprite = buttonSprite;
        btnImg.type = Image.Type.Sliced;
        if (buttonSprite == null) btnImg.color = new Color(0.16f, 0.62f, 0.02f);
        var button = btn.gameObject.AddComponent<Button>();
        button.targetGraphic = btnImg;

        var btnLabel = NewUI("Text", btn);
        Stretch(btnLabel);
        var label = btnLabel.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = "PLAY";
        if (font) label.font = font;
        label.fontSize = 72f;
        label.margin = new Vector4(0f, 0f, 0f, 14f);
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;

        var endCard = root.gameObject.AddComponent<EndCard>();
        var ecSo = new SerializedObject(endCard);
        ecSo.FindProperty("_btnPlay").objectReferenceValue = button;
        ecSo.ApplyModifiedPropertiesWithoutUndo();

        root.SetAsLastSibling();
        root.gameObject.SetActive(false);
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Create EndCard");

        endCardProp.objectReferenceValue = endCard;
        gmSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(gm.gameObject.scene);
        Selection.activeGameObject = root.gameObject;
        Debug.Log("[EndCard] Created under '" + parent.name + "' and linked to GameManager. Save the scene.");
    }

    private static RectTransform NewUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
