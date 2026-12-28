using UnityEngine;

// Các biến chỉnh trong Luna Playground cho CBBW2_TutorialBuildCat và cbbw2_v30.
public class TutorialBuildConfig : MonoBehaviour
{
    [LunaPlaygroundField("Text: open inventory", 0)]
    public string openText = "Tap to open the inventory";

    [LunaPlaygroundField("Text: choose pink block", 1)]
    public string pickText = "Choose the pink block";

    [LunaPlaygroundField("Text: place block", 2)]
    public string placeText = "Tap to place the block";

    [LunaPlaygroundField("Text: choose white block", 3)]
    public string whiteText = "Choose the white block";

    [LunaPlaygroundField("Text: free play", 4)]
    public string freeText = "Build anything you like!";

    [LunaPlaygroundField("Text: end card", 5)]
    public string endText = "What will you build next?";

    [LunaPlaygroundField("Text: button", 6)]
    public string buttonText = "Play Now";

    [LunaPlaygroundField("Free play: blocks to place (0 = until time runs out)", 7)]
    public int freeBlocks = 0;

    [LunaPlaygroundField("Time to end card (seconds, 0 = off)", 8)]
    public float timeToEnd = 60f;

    [LunaPlaygroundAsset("Background music", 9)]
    public AudioClip bgm;
}
