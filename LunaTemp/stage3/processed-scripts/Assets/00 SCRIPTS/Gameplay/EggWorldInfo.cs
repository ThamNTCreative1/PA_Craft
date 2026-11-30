using System.Text;
using TMPro;
using UnityEngine;

public class EggWorldInfo : MonoBehaviour
{
    [SerializeField] private TextMeshPro titleText, cooldownText;
    [SerializeField] private Color[] rarityColors;
    [SerializeField] private float saturationBoost, tint, hueShift;

    internal void SetRarity(int rarity)
    {
        titleText.text = RarityName(Saeeh.EggHud.Rarity(rarity) + " Egg", rarity);
    }

    internal string RarityName(string name, int rarity)
    {
        Color color = rarityColors[Mathf.Clamp(rarity, 0, rarityColors.Length - 1)];
        Color.RGBToHSV(color, out float h, out float s, out float v);
        if (s < 0.05f) return name;
        s = Mathf.Clamp01(s + saturationBoost);
        Color vivid = Color.HSVToRGB(h, s, 1f);
        Color light = Color.HSVToRGB(h, s * (1f - tint), 1f);
        Color accent = Color.HSVToRGB(Mathf.Repeat(h + hueShift, 1f), s, 1f);
        var text = new StringBuilder();
        for (int i = 0; i < name.Length; i++)
        {
            float t = (float)i / Mathf.Max(1, name.Length - 1);
            Color c = t < 0.35f ? Color.Lerp(vivid, light, t / 0.35f)
                : t < 0.7f ? Color.Lerp(light, accent, (t - 0.35f) / 0.35f)
                : Color.Lerp(accent, vivid, (t - 0.7f) / 0.3f);
            text.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(c)).Append('>').Append(name[i]).Append("</color>");
        }
        return text.ToString();
    }

    internal void SetRemaining(int seconds)
    {
        if (seconds == 0) cooldownText.text = "Ready!";
        else if (seconds >= 86400) cooldownText.text = seconds / 86400 + "d " + (seconds / 3600 % 24).ToString("00") + "h";
        else if (seconds >= 3600) cooldownText.text = seconds / 3600 + "h " + (seconds / 60 % 60).ToString("00") + "m";
        else if (seconds >= 60) cooldownText.text = seconds / 60 + "m " + (seconds % 60).ToString("00") + "s";
        else cooldownText.text = seconds + "s";
    }
}
