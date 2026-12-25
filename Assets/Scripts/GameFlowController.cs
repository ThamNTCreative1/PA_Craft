using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GameFlowController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject weaponSelectionPanel;
    public GameObject ctaPanel;
    public Image selectedWeaponImage;
    public Sprite[] weaponSprites;

    private void Start()
    {
        weaponSelectionPanel.SetActive(false);
        ctaPanel.SetActive(false);
        StartCoroutine(ShowWeaponOptionsAfterDelay(LunaManager.ins.timeShowSelectWeapon));
        StartCoroutine(CountdownEndGame());
    }

    private IEnumerator ShowWeaponOptionsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        weaponSelectionPanel.SetActive(true);
    }

    private IEnumerator CountdownEndGame()
    {
        yield return new WaitForSeconds(LunaManager.ins.timeEndCreative);
        ShowEndCard();
    }

    public void OnWeaponSelected(int weaponIndex)
    {
        ShowEndCard();
    }

    private void ShowEndCard()
    {
        if (ctaPanel.activeSelf) return;
        StopAllCoroutines();
        weaponSelectionPanel.SetActive(false);
        ctaPanel.SetActive(true);
        LunaManager.ins.ShowEndCard();
    }
}
