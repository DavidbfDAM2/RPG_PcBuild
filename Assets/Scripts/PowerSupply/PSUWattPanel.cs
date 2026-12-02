using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class PSUComponentRow
{
    public string componentName;
    public int watts;
    public Button button;
    public TMP_Text nameLabel;
    public TMP_Text wattsLabel;
    public Image check;

    [System.NonSerialized]
    public bool revealed;
}

// Fase 2: el jugador revela el consum de cada component i tria la PSU.
public class PSUWattPanel : MonoBehaviour
{
    public PSUComponentRow[] components;
    public TMP_Text totalLabel;
    public Button psu450Button;
    public Button psu650Button;
    public Button psu850Button;
    public TMP_Text feedbackLabel;
    public PSUMiniGameManager manager;

    public Color normalTextColor = new Color(0.9f, 0.94f, 1f, 1f);
    public Color hiddenColor = new Color(0.55f, 0.62f, 0.72f, 1f);
    public Color errorColor = new Color(1f, 0.35f, 0.3f, 1f);
    public Color okColor = new Color(0.25f, 1f, 0.5f, 1f);
    public Color warningColor = new Color(1f, 0.8f, 0.25f, 1f);

    private bool interactable = true;
    private int revealedCount;

    public int TotalWatts { get; private set; }

    private void Awake()
    {
        if (components != null)
        {
            for (int i = 0; i < components.Length; i++)
            {
                int index = i;
                if (components[i] != null && components[i].button != null)
                {
                    components[i].button.onClick.AddListener(() => Reveal(index));
                }
            }
        }

        if (psu450Button != null)
        {
            psu450Button.onClick.AddListener(() => SelectPsu(450));
        }
        if (psu650Button != null)
        {
            psu650Button.onClick.AddListener(() => SelectPsu(650));
        }
        if (psu850Button != null)
        {
            psu850Button.onClick.AddListener(() => SelectPsu(850));
        }
    }

    public void BeginPanel()
    {
        ResetPanel();
        SetFeedback("Revela tots els components per calcular el consum total.", normalTextColor);
    }

    public void ResetPanel()
    {
        interactable = true;
        revealedCount = 0;
        TotalWatts = 0;

        if (components != null)
        {
            for (int i = 0; i < components.Length; i++)
            {
                PSUComponentRow row = components[i];

                if (row == null)
                {
                    continue;
                }

                row.revealed = false;

                if (row.nameLabel != null)
                {
                    row.nameLabel.text = row.componentName;
                    row.nameLabel.color = normalTextColor;
                }
                if (row.wattsLabel != null)
                {
                    row.wattsLabel.text = "? W";
                    row.wattsLabel.color = hiddenColor;
                }
                if (row.check != null)
                {
                    row.check.enabled = false;
                }
                if (row.button != null)
                {
                    row.button.interactable = true;
                }
            }
        }

        if (totalLabel != null)
        {
            totalLabel.text = "? W";
        }

        SetPsuButtons(false);
    }

    private void Reveal(int index)
    {
        if (!interactable || components == null || index < 0 || index >= components.Length)
        {
            return;
        }

        PSUComponentRow row = components[index];

        if (row == null || row.revealed)
        {
            return;
        }

        row.revealed = true;
        revealedCount++;
        TotalWatts += row.watts;

        if (row.wattsLabel != null)
        {
            row.wattsLabel.text = row.watts + " W";
            row.wattsLabel.color = normalTextColor;
        }
        if (row.check != null)
        {
            row.check.enabled = true;
        }
        if (totalLabel != null)
        {
            totalLabel.text = TotalWatts + " W";
        }

        if (revealedCount >= components.Length)
        {
            SetPsuButtons(true);
            SetFeedback("Total calculat. Tria la PSU adequada.", normalTextColor);
        }
    }

    private void SelectPsu(int watts)
    {
        if (!interactable)
        {
            return;
        }

        if (watts == 450)
        {
            SetFeedback("450 W: el sistema s'apaga. Cal mes potencia.", errorColor);
            LockPanel();
            StartCoroutine(ReenableAfterWrongChoice());
        }
        else if (watts == 650)
        {
            SetFeedback("650 W: eficiencia optima. Endavant!", okColor);
            LockPanel();
        }
        else if (watts == 850)
        {
            SetFeedback("850 W: funciona, pero penalitza +20 s.", warningColor);
            LockPanel();
        }

        if (manager != null)
        {
            manager.SubmitPsuChoice(watts);
        }
    }

    public void LockPanel()
    {
        interactable = false;
        SetPsuButtons(false);

        if (components != null)
        {
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] != null && components[i].button != null)
                {
                    components[i].button.interactable = false;
                }
            }
        }
    }

    private IEnumerator ReenableAfterWrongChoice()
    {
        yield return new WaitForSecondsRealtime(1.1f);

        if (manager != null && manager.IsRunning &&
            manager.CurrentPhase == PSUMiniGameManager.Phase.Watts)
        {
            interactable = true;
            SetPsuButtons(true);
        }
    }

    private void SetPsuButtons(bool value)
    {
        if (psu450Button != null)
        {
            psu450Button.interactable = value;
        }
        if (psu650Button != null)
        {
            psu650Button.interactable = value;
        }
        if (psu850Button != null)
        {
            psu850Button.interactable = value;
        }
    }

    private void SetFeedback(string message, Color color)
    {
        if (feedbackLabel != null)
        {
            feedbackLabel.text = message;
            feedbackLabel.color = color;
        }
    }
}
