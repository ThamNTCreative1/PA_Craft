using System.Collections;
using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] private GameObject weaponSelectionPanel;
    [SerializeField] private GameObject ctaPanel;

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
        while (Input.touchCount == 0 && !Input.GetMouseButtonDown(0)) yield return null;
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
