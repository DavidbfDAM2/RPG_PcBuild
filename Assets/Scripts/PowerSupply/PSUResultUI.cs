using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Mostra la certificacio final i la pantalla blava.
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
            continueButton.onClick.AddListener(OnContinue);
        }

        Hide();
    }

    public void ShowResult(PSUGrade grade, float time, int errorCount, int psuWatts, int loadWatts)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        if (bsodPanel != null)
        {
            bsodPanel.SetActive(false);
        }

        Color tierColor = grade == PSUGrade.Gold ? goldColor :
            grade == PSUGrade.Silver ? silverColor : bronzeColor;

        if (badgeBackground != null)
        {
            badgeBackground.color = tierColor;
        }
        if (badgeLabel != null)
        {
            badgeLabel.text = grade.ToString().ToUpper();
            badgeLabel.color = darkTextColor;
        }
        if (badgeSubLabel != null)
        {
            badgeSubLabel.text = "80 PLUS";
            badgeSubLabel.color = darkTextColor;
        }
        if (titleLabel != null)
        {
            titleLabel.text = "CERTIFICACIO OBTINGUDA";
        }
        if (statsLabel != null)
        {
            statsLabel.text =
                "Temps: " + FormatTime(time) + "\n" +
                "Errors: " + errorCount + "\n" +
                "PSU: " + psuWatts + " W\n" +
                "Carrega: " + loadWatts + " W";
        }
        if (messageLabel != null)
        {
            if (grade == PSUGrade.Gold)
            {
                messageLabel.text = "Muntatge perfecte. La PSU treballa amb eficiencia maxima.";
            }
            else if (grade == PSUGrade.Silver)
            {
                messageLabel.text = "Bon muntatge. La PSU funciona correctament.";
            }
            else
            {
                messageLabel.text = "PSU funcional. Has acabat el muntatge, pero hi ha marge de millora.";
            }
        }
    }

    public void ShowBsod(int errorCount)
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
                "Massa errors al sistema (" + errorCount + ").\n" +
                "Reiniciant la fase...";
        }
    }

    public void Hide()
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

    public void OnContinue()
    {
        string lastArea = GameManager.instance != null ? GameManager.instance.GetLastArea() : null;

        if (string.IsNullOrEmpty(lastArea) || lastArea == "PowerSuply")
        {
            lastArea = "Test1";
        }

        SceneManager.LoadScene(lastArea);
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
