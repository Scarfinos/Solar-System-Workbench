using UnityEngine;
using TMPro;

public class PlanetInfoPanel : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text distanceText;

    void Awake()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void SetInfo(PlanetInfo info)
    {
        if (nameText != null)
            nameText.text = info.name;

        if (distanceText != null)
            distanceText.text = info.distance;
    }

    public void Show()
    {
        if (panel != null)
            panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}