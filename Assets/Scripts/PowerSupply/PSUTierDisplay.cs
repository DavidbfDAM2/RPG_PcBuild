using TMPro;
using UnityEngine;

// Component per l'escena final de muntatge: mostra la PSU i la certificacio obtingudes.
public class PSUTierDisplay : MonoBehaviour
{
    public TMP_Text label;
    public string pendingText = "PSU: pendent";

    public Color goldColor = new Color(1f, 0.78f, 0.2f, 1f);
    public Color silverColor = new Color(0.78f, 0.81f, 0.86f, 1f);
    public Color bronzeColor = new Color(0.8f, 0.5f, 0.25f, 1f);
    public Color pendingColor = new Color(0.6f, 0.66f, 0.75f, 1f);

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (label == null)
        {
            return;
        }

        if (GameManager.instance == null || !GameManager.instance.hasPSU)
        {
            label.text = pendingText;
            label.color = pendingColor;
            return;
        }

        label.text = "PSU: " + GameManager.instance.psuWatts + " W | " + GameManager.instance.psuTier;

        if (GameManager.instance.psuTier == PSUGrade.Gold)
        {
            label.color = goldColor;
        }
        else if (GameManager.instance.psuTier == PSUGrade.Silver)
        {
            label.color = silverColor;
        }
        else
        {
            label.color = bronzeColor;
        }
    }
}
