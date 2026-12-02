using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PSUGrade
{
    None,
    Bronze,
    Silver,
    Gold
}

// Coordina les tres fases del minijoc de la font d'alimentacio:
// cables -> potencia -> senyal AC/DC -> resultat.
public class PSUMiniGameManager : MonoBehaviour
{
    public enum Phase
    {
        Cables,
        Watts,
        Voltage,
        Result
    }

    public static PSUMiniGameManager Instance { get; private set; }

    [Header("Panells de fase")]
    public GameObject cablesPanel;
    public GameObject wattsPanel;
    public GameObject voltagePanel;

    [Header("Referencies del minijoc")]
    public CableDrag[] cables;
    public CableSocket[] sockets;
    public RectTransform cableDragLayer;
    public Canvas uiCanvas;
    public PSUWattPanel wattPanel;
    public VoltagePhase voltagePhase;
    public PSUResultUI resultUI;

    [Header("HUD")]
    public TMP_Text timerLabel;
    public TMP_Text errorLabel;
    public TMP_Text phaseLabel;
    public TMP_Text statusLabel;
    public TMP_Text cableProgressLabel;
    public Image[] errorLamps;
    public Image errorFlash;
    public RectTransform sparkLayer;

    [Header("Regles")]
    public int maxErrors = 5;
    public int maxVoltageFailures = 3;
    public float goldTime = 120f;
    public float silverTime = 180f;
    public int goldMaxErrors = 1;
    public int silverMaxErrors = 3;
    public float psu850PenaltySeconds = 20f;
    public float psu450PenaltySeconds = 15f;

    [Header("Feedback")]
    public Color errorColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color okColor = new Color(0.2f, 1f, 0.45f, 1f);
    public Color lampOnColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color lampOffColor = new Color(1f, 1f, 1f, 0.12f);
    public float flashDuration = 0.28f;
    public float transitionDelay = 0.7f;

    private Phase phase = Phase.Cables;
    private bool running;
    private bool started;
    private float elapsed;
    private float penaltySeconds;
    private int errors;
    private int voltageFailures;
    private int connectedCables;
    private int selectedPsuWatts;

    public Phase CurrentPhase => phase;
    public bool IsRunning => running;
    public float Elapsed => elapsed;
    public float TotalTime => elapsed + penaltySeconds;
    public int Errors => errors;
    public int VoltageFailures => voltageFailures;
    public int SelectedPsuWatts => selectedPsuWatts;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        BeginMinigame();
    }

    private void Update()
    {
        if (!running)
        {
            return;
        }

        if (started)
        {
            elapsed += Time.deltaTime;
        }

        UpdateHud();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void BeginMinigame()
    {
        StopAllCoroutines();

        phase = Phase.Cables;
        errors = 0;
        voltageFailures = 0;
        connectedCables = 0;
        selectedPsuWatts = 0;
        elapsed = 0f;
        penaltySeconds = 0f;
        started = false;
        running = true;

        ResetCables();
        if (wattPanel != null)
        {
            wattPanel.ResetPanel();
        }
        if (voltagePhase != null)
        {
            voltagePhase.ResetPhase();
        }
        if (resultUI != null)
        {
            resultUI.Hide();
        }

        SetPhase(Phase.Cables);
        SetStatus("Connecta els quatre cables de la PSU.");
        UpdateHud();
    }

    public void StartTimer()
    {
        started = true;
    }

    public void RestartMinigame()
    {
        BeginMinigame();
    }

    private void SetPhase(Phase next)
    {
        phase = next;

        if (cablesPanel != null)
        {
            cablesPanel.SetActive(next == Phase.Cables);
        }
        if (wattsPanel != null)
        {
            wattsPanel.SetActive(next == Phase.Watts);
        }
        if (voltagePanel != null)
        {
            voltagePanel.SetActive(next == Phase.Voltage);
        }

        if (phaseLabel != null)
        {
            phaseLabel.text = PhaseName(next);
        }

        if (next == Phase.Cables)
        {
            SetCablesInteractable(true);
            if (cableProgressLabel != null)
            {
                cableProgressLabel.text = connectedCables + "/" + (cables != null ? cables.Length : 4);
            }
        }
        else if (next == Phase.Watts)
        {
            if (wattPanel != null)
            {
                wattPanel.BeginPanel();
            }
        }
        else if (next == Phase.Voltage)
        {
            if (voltagePhase != null)
            {
                voltagePhase.BeginPhase();
            }
        }
    }

    private void ResetCables()
    {
        connectedCables = 0;

        if (cables != null)
        {
            for (int i = 0; i < cables.Length; i++)
            {
                if (cables[i] != null)
                {
                    cables[i].ResetCable();
                }
            }
        }

        if (cableProgressLabel != null)
        {
            cableProgressLabel.text = "0/" + (cables != null ? cables.Length : 4);
        }
    }

    private void SetCablesInteractable(bool value)
    {
        if (cables == null)
        {
            return;
        }

        for (int i = 0; i < cables.Length; i++)
        {
            if (cables[i] != null)
            {
                cables[i].SetInteractable(value);
            }
        }
    }

    public void NotifyCableConnected()
    {
        if (!running || phase != Phase.Cables)
        {
            return;
        }

        connectedCables++;

        if (cableProgressLabel != null)
        {
            cableProgressLabel.text = connectedCables + "/" + cables.Length;
        }

        SetStatus("Cable connectat correctament.");
        UpdateHud();

        if (connectedCables >= cables.Length)
        {
            StartCoroutine(AdvanceToWatts());
        }
    }

    public void NotifyCableMismatch(Vector2 screenPosition)
    {
        if (!running || phase != Phase.Cables)
        {
            return;
        }

        RegisterError(screenPosition, "Encaix incorrecte! Espurna i error.");
    }

    private IEnumerator AdvanceToWatts()
    {
        SetCablesInteractable(false);
        SetStatus("Tots els cables connectats. Calcula el consum.");
        yield return new WaitForSeconds(transitionDelay);

        if (!running)
        {
            yield break;
        }

        SetPhase(Phase.Watts);
    }

    public void SubmitPsuChoice(int watts)
    {
        if (!running || phase != Phase.Watts)
        {
            return;
        }

        if (watts == 450)
        {
            RegisterError(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f),
                "450 W: el sistema s'apaga. Cal mes potencia.");
            penaltySeconds += psu450PenaltySeconds;
            return;
        }

        selectedPsuWatts = watts;

        if (watts == 850)
        {
            penaltySeconds += psu850PenaltySeconds;
            SetStatus("850 W: funciona, pero es sobredimensionada (+20 s).");
        }
        else
        {
            SetStatus("650 W: eficiencia optima.");
        }

        if (wattPanel != null)
        {
            wattPanel.LockPanel();
        }

        StartCoroutine(AdvanceToVoltage());
    }

    private IEnumerator AdvanceToVoltage()
    {
        yield return new WaitForSeconds(transitionDelay);

        if (!running)
        {
            yield break;
        }

        SetPhase(Phase.Voltage);
    }

    public void NotifyVoltageHit(int hits, int required)
    {
        if (!running || phase != Phase.Voltage)
        {
            return;
        }

        SetStatus("Senyal aplanat: " + hits + "/" + required + ".");
    }

    public void NotifyVoltageMiss(Vector2 screenPosition)
    {
        if (!running || phase != Phase.Voltage)
        {
            return;
        }

        voltageFailures++;
        RegisterError(screenPosition, "Fora de la banda verda (" + voltageFailures + "/" + maxVoltageFailures + ").");

        if (running && voltageFailures >= maxVoltageFailures)
        {
            StartCoroutine(ShortCircuit());
        }
    }

    public void NotifyVoltageCompleted()
    {
        if (!running || phase != Phase.Voltage)
        {
            return;
        }

        StartCoroutine(FinishAfterDelay());
    }

    private IEnumerator ShortCircuit()
    {
        running = false;

        if (voltagePhase != null)
        {
            voltagePhase.SetInteractable(false);
        }

        SetStatus("CURTCIRCUIT! Reiniciant la fase de senyal...");
        yield return new WaitForSeconds(1.2f);

        voltageFailures = 0;

        if (voltagePhase != null)
        {
            voltagePhase.ResetPhase();
        }

        running = true;
        SetPhase(Phase.Voltage);
        SetStatus("Fase reiniciada. Torna a aplanar el senyal.");
        UpdateHud();
    }

    private IEnumerator FinishAfterDelay()
    {
        running = false;

        if (voltagePhase != null)
        {
            voltagePhase.SetInteractable(false);
        }

        SetStatus("Senyal estabilitzat! Calculant certificacio...");
        yield return new WaitForSeconds(1f);

        FinishMinigame();
    }

    public void FinishMinigame()
    {
        if (phase == Phase.Result)
        {
            return;
        }

        running = false;
        SetPhase(Phase.Result);

        PSUGrade grade = CalculateGrade(TotalTime, errors, selectedPsuWatts);

        if (GameManager.instance != null)
        {
            GameManager.instance.SetPsuResult(grade, selectedPsuWatts);
        }

        if (resultUI != null)
        {
            int loadWatts = wattPanel != null ? wattPanel.TotalWatts : 475;
            resultUI.ShowResult(grade, TotalTime, errors, selectedPsuWatts, loadWatts);
        }
    }

    public PSUGrade CalculateGrade(float time, int errorCount, int psuWatts)
    {
        if (errorCount <= goldMaxErrors && time <= goldTime)
        {
            return PSUGrade.Gold;
        }

        if (errorCount <= silverMaxErrors && time <= silverTime)
        {
            return PSUGrade.Silver;
        }

        return PSUGrade.Bronze;
    }

    public void RegisterError(Vector2 screenPosition, string message)
    {
        if (!running)
        {
            return;
        }

        errors++;
        SetStatus(message);
        StartCoroutine(FlashError(screenPosition));
        UpdateHud();

        if (errors >= maxErrors)
        {
            running = false;
            StartCoroutine(TriggerBsod());
        }
    }

    private IEnumerator TriggerBsod()
    {
        running = false;

        if (voltagePhase != null)
        {
            voltagePhase.SetInteractable(false);
        }
        SetCablesInteractable(false);

        if (wattPanel != null)
        {
            wattPanel.LockPanel();
        }
        if (resultUI != null)
        {
            resultUI.ShowBsod(errors);
        }

        yield return new WaitForSeconds(2.4f);

        if (resultUI != null)
        {
            resultUI.Hide();
        }

        RestartCurrentPhaseAfterBsod();
    }

    private void RestartCurrentPhaseAfterBsod()
    {
        errors = 0;
        voltageFailures = 0;
        running = true;

        if (phase == Phase.Cables)
        {
            ResetCables();
            SetPhase(Phase.Cables);
        }
        else if (phase == Phase.Watts)
        {
            if (wattPanel != null)
            {
                wattPanel.ResetPanel();
            }
            SetPhase(Phase.Watts);
        }
        else if (phase == Phase.Voltage)
        {
            if (voltagePhase != null)
            {
                voltagePhase.ResetPhase();
            }
            SetPhase(Phase.Voltage);
        }
        else
        {
            BeginMinigame();
            return;
        }

        SetStatus("Sistema reiniciat. Torna-ho a provar.");
        UpdateHud();
    }

    private void UpdateHud()
    {
        if (timerLabel != null)
        {
            timerLabel.text = FormatTime(TotalTime);
        }

        if (errorLabel != null)
        {
            errorLabel.text = "ERRORS " + errors + "/" + maxErrors;
        }

        if (errorLamps != null)
        {
            for (int i = 0; i < errorLamps.Length; i++)
            {
                if (errorLamps[i] != null)
                {
                    errorLamps[i].color = i < errors ? lampOnColor : lampOffColor;
                }
            }
        }
    }

    private void SetStatus(string message)
    {
        if (statusLabel != null)
        {
            statusLabel.text = message;
        }
    }

    private IEnumerator FlashError(Vector2 screenPosition)
    {
        SpawnSpark(screenPosition);

        if (errorFlash == null)
        {
            yield break;
        }

        errorFlash.gameObject.SetActive(true);
        float t = 0f;

        while (t < flashDuration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0.32f, 0f, t / flashDuration);
            errorFlash.color = new Color(errorColor.r, errorColor.g, errorColor.b, alpha);
            yield return null;
        }

        errorFlash.gameObject.SetActive(false);
    }

    private void SpawnSpark(Vector2 screenPosition)
    {
        if (sparkLayer == null)
        {
            return;
        }

        GameObject spark = new GameObject("Spark", typeof(RectTransform), typeof(Image));
        spark.transform.SetParent(sparkLayer, false);

        RectTransform sparkRect = spark.GetComponent<RectTransform>();
        sparkRect.sizeDelta = new Vector2(22f, 22f);
        sparkRect.localRotation = Quaternion.Euler(0f, 0f, 45f);

        Image sparkImage = spark.GetComponent<Image>();
        sparkImage.raycastTarget = false;
        sparkImage.color = new Color(1f, 0.85f, 0.15f, 1f);

        Vector2 localPosition;
        Camera eventCamera = GetEventCamera();

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(sparkLayer, screenPosition, eventCamera, out localPosition))
        {
            sparkRect.anchoredPosition = localPosition;
        }

        StartCoroutine(AnimateSpark(sparkRect, sparkImage));
    }

    private IEnumerator AnimateSpark(RectTransform sparkRect, Image sparkImage)
    {
        float t = 0f;

        while (t < 0.35f)
        {
            t += Time.unscaledDeltaTime;
            float progress = t / 0.35f;
            sparkRect.localScale = Vector3.one * (1f + progress * 1.6f);
            sparkImage.color = new Color(1f, 0.85f, 0.15f, 1f - progress);
            yield return null;
        }

        Destroy(sparkRect.gameObject);
    }

    private Camera GetEventCamera()
    {
        if (uiCanvas != null && uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            return uiCanvas.worldCamera;
        }

        return null;
    }

    private string PhaseName(Phase value)
    {
        switch (value)
        {
            case Phase.Cables:
                return "FASE 1 / CABLES";
            case Phase.Watts:
                return "FASE 2 / POTENCIA";
            case Phase.Voltage:
                return "FASE 3 / SENYAL AC a DC";
            default:
                return "RESULTAT";
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
