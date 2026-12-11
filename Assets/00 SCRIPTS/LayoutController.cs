using System.Collections.Generic;
using UnityEngine;

public class LayoutController : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private List<GameObject> UIPor;
    [SerializeField] private List<GameObject> UILand;
    private float oldRatio;
    private void Start()
    {
        Fit();
    }


    private void Update()
    {
        Fit();
    }
    private void Fit()
    {
        float ratio = (float)Screen.width / Screen.height;
        if (ratio == oldRatio) return;
        oldRatio = ratio;
        if (ratio < 0.9f)
        {
            UIPor.ForEach(g => g.SetActive(true));
            UILand.ForEach(g => g.SetActive(false));
            content.localScale = Vector3.one;
        }
        else
        {
            UIPor.ForEach(g => g.SetActive(false));
            UILand.ForEach(g => g.SetActive(true));
            content.localScale = Vector3.one * 1.2f;
        }
    }
}
