using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Mostra la certificació final i la pantalla blava.
public class PSUResultUI : MonoBehaviour
{
    public GameObject resultPanel;
    public GameObject bsodPanel;

    public TMP_Text titleLabel;
    public TMP_Text badgeLabel;
    public TMP_Text badgeSubLabel;
    public Image badgeBackground;
    public TMP_Text statsLabel;
    public TMP_Text messageLabel;
    public Button continueButton;
    public TMP_Text bsodLabel;

    public PSUMiniGameManager manager;

    public Color goldColor = new Color(1f, 0.78f, 0.2f, 1f);
    public Color silverColor = new Color(0.78f, 0.81f, 0.86f, 1f);
    public Color bronzeColor = new Color(0.8f, 0.5f, 0.25f, 1f);
    public Color darkTextColor = new Color(0.05f, 0.06f, 0.08f, 1f);

    private void Awake()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(EnContinuar);
        }

        Amagar();
    }

    public void MostrarResultat(PSUGrade nota, float temps, int nombreErrors)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        if (bsodPanel != null)
        {
            bsodPanel.SetActive(false);
        }

        Color colorNota = nota == PSUGrade.Or ? goldColor :
            nota == PSUGrade.Plata ? silverColor : bronzeColor;

        if (badgeBackground != null)
        {
            badgeBackground.color = colorNota;
        }
        if (badgeLabel != null)
        {
            badgeLabel.text = NomNota(nota).ToUpper();
            badgeLabel.color = darkTextColor;
        }
        if (badgeSubLabel != null)
        {
            badgeSubLabel.text = "80 PLUS";
            badgeSubLabel.color = darkTextColor;
        }
        if (titleLabel != null)
        {
            titleLabel.text = "CERTIFICACIÓ OBTINGUDA";
        }
        if (statsLabel != null)
        {
            statsLabel.text =
                "Temps: " + FormatarTemps(temps) + "\n" +
                "Errors: " + nombreErrors + "\n" +
                "Certificat: " + NomNota(nota);
        }
        if (messageLabel != null)
        {
            if (nota == PSUGrade.Or)
            {
                messageLabel.text = "Muntatge perfecte. La PSU treballa amb eficiència màxima.";
            }
            else if (nota == PSUGrade.Plata)
            {
                messageLabel.text = "Bon muntatge. La PSU funciona correctament.";
            }
            else
            {
                messageLabel.text = "PSU funcional. Has acabat el muntatge, però hi ha marge de millora.";
            }
        }
    }

    public void MostrarPantallaBlava(int nombreErrors)
    {
        if (bsodPanel != null)
        {
            bsodPanel.SetActive(true);
        }
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
        if (bsodLabel != null)
        {
            bsodLabel.text = ":(\n" +
                "Massa errors al sistema (" + nombreErrors + ").\n" +
                "Reiniciant els cables...";
        }
    }

    public void Amagar()
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
        if (bsodPanel != null)
        {
            bsodPanel.SetActive(false);
        }
    }

    public void EnContinuar()
    {
        string ultimaArea = GameManager.instance != null ? GameManager.instance.GetLastArea() : null;

        if (string.IsNullOrEmpty(ultimaArea) || ultimaArea == "PowerSuply")
        {
            ultimaArea = "Test1";
        }

        SceneManager.LoadScene(ultimaArea);
    }

    private static string NomNota(PSUGrade nota)
    {
        string nom = "Pendent";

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

    private string FormatarTemps(float temps)
    {
        int minuts = Mathf.FloorToInt(temps / 60f);
        int segons = Mathf.FloorToInt(temps % 60f);
        return minuts.ToString("00") + ":" + segons.ToString("00");
    }
}
