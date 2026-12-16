using TMPro;
using UnityEngine;

// Mostra el certificat de la PSU a l'escena final de muntatge.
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
        Actualitzar();
    }

    public void Actualitzar()
    {
        if (label != null)
        {
            if (GameManager.instance == null || !GameManager.instance.hasPSU)
            {
                label.text = pendingText;
                label.color = pendingColor;
            }
            else
            {
                PSUGrade nota = GameManager.instance.psuTier;
                label.text = "PSU: " + NomNota(nota);

                if (nota == PSUGrade.Or)
                {
                    label.color = goldColor;
                }
                else if (nota == PSUGrade.Plata)
                {
                    label.color = silverColor;
                }
                else
                {
                    label.color = bronzeColor;
                }
            }
        }
    }

    private static string NomNota(PSUGrade nota)
    {
        string nom = "pendent";

        if (nota == PSUGrade.Or)
        {
            nom = "Or";
        }
        else if (nota == PSUGrade.Plata)
        {
            nom = "Plata";
        }
        else if (nota == PSUGrade.Bronze)
        {
            nom = "Bronze";
        }

        return nom;
    }
}
