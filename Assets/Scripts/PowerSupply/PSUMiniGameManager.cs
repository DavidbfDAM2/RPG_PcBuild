using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PSUGrade
{
    Cap,
    Bronze,
    Plata,
    Or
}

// Minijoc de la PSU reduït a una sola fase: connectar els quatre cables.
public class PSUMiniGameManager : MonoBehaviour
{
    public enum Phase
    {
        Cables,
        Resultat
    }

    public static PSUMiniGameManager Instance { get; private set; }

    [Header("Panells")]
    public GameObject cablesPanel;

    [Header("Referències del minijoc")]
    public CableDrag[] cables;
    public CableSocket[] sockets;
    public RectTransform cableDragLayer;
    public Canvas uiCanvas;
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
    public float goldTime = 120f;
    public float silverTime = 180f;
    public int goldMaxErrors = 1;
    public int silverMaxErrors = 3;

    [Header("Retorn visual")]
    public Color errorColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color okColor = new Color(0.2f, 1f, 0.45f, 1f);
    public Color lampOnColor = new Color(1f, 0.25f, 0.2f, 1f);
    public Color lampOffColor = new Color(1f, 1f, 1f, 0.12f);
    public float flashDuration = 0.28f;
    public float transitionDelay = 0.7f;

    private Phase fase = Phase.Cables;
    private bool enMarxa;
    private bool iniciat;
    private float tempsTranscorregut;
    private int errors;
    private int cablesConnectats;

    public Phase FaseActual => fase;
    public bool EnMarxa => enMarxa;
    public float TempsTotal => tempsTranscorregut;
    public int Errors => errors;
    public int CablesConnectats => cablesConnectats;

    private int TotalCables => cables != null ? cables.Length : 4;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        IniciarMinijoc();
    }

    private void Update()
    {
        if (enMarxa)
        {
            if (iniciat)
            {
                tempsTranscorregut += Time.deltaTime;
            }

            ActualitzarHud();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void IniciarMinijoc()
    {
        StopAllCoroutines();

        fase = Phase.Cables;
        errors = 0;
        cablesConnectats = 0;
        tempsTranscorregut = 0f;
        iniciat = false;
        enMarxa = true;

        ReiniciarCables();

        if (resultUI != null)
        {
            resultUI.Amagar();
        }

        CanviarFase(Phase.Cables);
        EstablirMissatge("Connecta els quatre cables de la PSU.");
        ActualitzarHud();
    }

    // El temps comença a comptar quan el jugador agafa el primer cable.
    public void IniciarTemporitzador()
    {
        iniciat = true;
    }

    private void CanviarFase(Phase nova)
    {
        fase = nova;

        if (cablesPanel != null)
        {
            cablesPanel.SetActive(nova == Phase.Cables);
        }

        if (phaseLabel != null)
        {
            phaseLabel.text = nova == Phase.Cables ? "FASE 1 / CABLES" : "RESULTAT";
        }

        if (nova == Phase.Cables)
        {
            ActivarCables(true);
            ActualitzarProgresCables();
        }
    }

    private void ReiniciarCables()
    {
        cablesConnectats = 0;

        if (cables != null)
        {
            for (int i = 0; i < cables.Length; i++)
            {
                if (cables[i] != null)
                {
                    cables[i].ReiniciarCable();
                }
            }
        }

        ActualitzarProgresCables();
    }

    private void ActivarCables(bool valor)
    {
        if (cables != null)
        {
            for (int i = 0; i < cables.Length; i++)
            {
                if (cables[i] != null)
                {
                    cables[i].EstablirInteractuable(valor);
                }
            }
        }
    }

    public void NotificarCableConnectat()
    {
        if (enMarxa && fase == Phase.Cables)
        {
            cablesConnectats++;
            ActualitzarProgresCables();
            EstablirMissatge("Cable connectat correctament.");
            ActualitzarHud();

            if (cablesConnectats >= TotalCables)
            {
                StartCoroutine(FinalitzarAmbRetard());
            }
        }
    }

    public void NotificarEncaixIncorrecte(Vector2 posicioPantalla)
    {
        if (enMarxa && fase == Phase.Cables)
        {
            RegistrarError(posicioPantalla, "Encaix incorrecte! Espurna i error.");
        }
    }

    private IEnumerator FinalitzarAmbRetard()
    {
        enMarxa = false;
        ActivarCables(false);
        EstablirMissatge("Tots els cables connectats. Calculant certificació...");
        yield return new WaitForSeconds(transitionDelay);
        FinalitzarMinijoc();
    }

    public void FinalitzarMinijoc()
    {
        if (fase != Phase.Resultat)
        {
            enMarxa = false;
            CanviarFase(Phase.Resultat);

            PSUGrade nota = CalcularNota(tempsTranscorregut, errors);

            if (GameManager.instance != null)
            {
                GameManager.instance.SetPsuResult(nota);
            }

            if (resultUI != null)
            {
                resultUI.MostrarResultat(nota, tempsTranscorregut, errors);
            }
        }
    }

    // La nota depèn del temps i dels errors comesos.
    public PSUGrade CalcularNota(float temps, int nombreErrors)
    {
        PSUGrade nota = PSUGrade.Bronze;

        if (nombreErrors <= goldMaxErrors && temps <= goldTime)
        {
            nota = PSUGrade.Or;
        }
        else if (nombreErrors <= silverMaxErrors && temps <= silverTime)
        {
            nota = PSUGrade.Plata;
        }

        return nota;
    }

    public void RegistrarError(Vector2 posicioPantalla, string missatge)
    {
        if (enMarxa)
        {
            errors++;
            EstablirMissatge(missatge);
            StartCoroutine(FerEspurna(posicioPantalla));
            ActualitzarHud();

            if (errors >= maxErrors)
            {
                enMarxa = false;
                StartCoroutine(MostrarPantallaBlava());
            }
        }
    }

    private IEnumerator MostrarPantallaBlava()
    {
        enMarxa = false;
        ActivarCables(false);

        if (resultUI != null)
        {
            resultUI.MostrarPantallaBlava(errors);
        }

        yield return new WaitForSeconds(2.4f);

        if (resultUI != null)
        {
            resultUI.Amagar();
        }

        errors = 0;
        cablesConnectats = 0;
        ReiniciarCables();

        enMarxa = true;
        CanviarFase(Phase.Cables);
        EstablirMissatge("Sistema reiniciat. Torna-ho a provar.");
        ActualitzarHud();
    }

    private void ActualitzarProgresCables()
    {
        if (cableProgressLabel != null)
        {
            cableProgressLabel.text = cablesConnectats + "/" + TotalCables;
        }
    }

    private void ActualitzarHud()
    {
        if (timerLabel != null)
        {
            timerLabel.text = FormatarTemps(tempsTranscorregut);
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

    private void EstablirMissatge(string missatge)
    {
        if (statusLabel != null)
        {
            statusLabel.text = missatge;
        }
    }

    private IEnumerator FerEspurna(Vector2 posicioPantalla)
    {
        CrearEspurna(posicioPantalla);

        if (errorFlash != null)
        {
            errorFlash.gameObject.SetActive(true);
            float t = 0f;

            while (t < flashDuration)
            {
                t += Time.unscaledDeltaTime;
                float alfa = Mathf.Lerp(0.32f, 0f, t / flashDuration);
                errorFlash.color = new Color(errorColor.r, errorColor.g, errorColor.b, alfa);
                yield return null;
            }

            errorFlash.gameObject.SetActive(false);
        }
    }

    private void CrearEspurna(Vector2 posicioPantalla)
    {
        if (sparkLayer != null)
        {
            GameObject espurna = new GameObject("Espurna", typeof(RectTransform), typeof(Image));
            espurna.transform.SetParent(sparkLayer, false);

            RectTransform rect = espurna.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(22f, 22f);
            rect.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Image imatge = espurna.GetComponent<Image>();
            imatge.raycastTarget = false;
            imatge.color = new Color(1f, 0.85f, 0.15f, 1f);

            Vector2 posicioLocal;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                sparkLayer, posicioPantalla, ObtenirCamera(), out posicioLocal))
            {
                rect.anchoredPosition = posicioLocal;
            }

            StartCoroutine(AnimarEspurna(rect, imatge));
        }
    }

    private IEnumerator AnimarEspurna(RectTransform rect, Image imatge)
    {
        float t = 0f;

        while (t < 0.35f)
        {
            t += Time.unscaledDeltaTime;
            float progres = t / 0.35f;
            rect.localScale = Vector3.one * (1f + progres * 1.6f);
            imatge.color = new Color(1f, 0.85f, 0.15f, 1f - progres);
            yield return null;
        }

        Destroy(rect.gameObject);
    }

    private Camera ObtenirCamera()
    {
        Camera camera = null;

        if (uiCanvas != null && uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            camera = uiCanvas.worldCamera;
        }

        return camera;
    }

    private string FormatarTemps(float temps)
    {
        int minuts = Mathf.FloorToInt(temps / 60f);
        int segons = Mathf.FloorToInt(temps % 60f);
        return minuts.ToString("00") + ":" + segons.ToString("00");
    }
}
