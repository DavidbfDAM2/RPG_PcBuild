using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Fase 3: aplanar el senyal AC clicant quan el cursor cau dins la banda verda.
public class VoltagePhase : MonoBehaviour, IPointerClickHandler
{
    public PSUMiniGameManager manager;

    [Header("Visuals")]
    public RectTransform waveLayer;
    public Image greenBand;
    public Image[] progressCells;
    public TMP_Text voltageLabel;
    public TMP_Text progressLabel;
    public TMP_Text loadLabel;
    public Image loadFill;
    public TMP_Text infoLabel;

    [Header("Dificultat")]
    public float bandHalfHeight = 45f;
    public float minAmplitude = 60f;
    public float maxAmplitude = 170f;
    public float minSpeed = 2.2f;
    public float maxSpeed = 4.4f;
    public float loadSpeed = 0.35f;
    public int requiredHits = 6;
    public int waveDots = 48;
    public float clickCooldown = 0.18f;

    [Header("Colors")]
    public Color waveColor = new Color(0.2f, 0.9f, 1f, 1f);
    public Color waveHotColor = Color.white;
    public Color bandIdleColor = new Color(0.2f, 1f, 0.4f, 0.12f);
    public Color bandHotColor = new Color(0.2f, 1f, 0.4f, 0.4f);
    public Color progressOffColor = new Color(1f, 1f, 1f, 0.12f);
    public Color progressOnColor = new Color(0.2f, 1f, 0.45f, 1f);

    private Image[] dots;
    private float signalPhase;
    private float currentSignal;
    private float load;
    private int hits;
    private bool active;
    private bool interactable;
    private float lastClickTime = -10f;
    private float beginTime;

    private void Awake()
    {
        EnsureDots();
        ResetPhase();
    }

    private void Start()
    {
        EnsureDots();
    }

    public void BeginPhase()
    {
        EnsureDots();

        active = true;
        interactable = true;
        hits = 0;
        signalPhase = 0f;
        currentSignal = 0f;
        lastClickTime = -10f;
        beginTime = Time.unscaledTime;

        ResetProgress();

        if (infoLabel != null)
        {
            infoLabel.text = "Clica quan el punt blanc sigui dins la banda verda.";
        }
    }

    public void ResetPhase()
    {
        active = false;
        interactable = false;
        hits = 0;
        signalPhase = 0f;
        currentSignal = 0f;
        load = 0f;

        ResetProgress();

        if (greenBand != null)
        {
            greenBand.color = bandIdleColor;
        }

        if (dots != null)
        {
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i] != null)
                {
                    dots[i].color = waveColor;
                }
            }
        }
    }

    public void SetInteractable(bool value)
    {
        interactable = value;
    }

    private void Update()
    {
        if (!active || waveLayer == null || dots == null || dots.Length == 0)
        {
            return;
        }

        float width = waveLayer.rect.width;
        float height = waveLayer.rect.height;

        if (width <= 1f || height <= 1f)
        {
            return;
        }

        load = 0.5f + 0.5f * Mathf.Sin(Time.time * loadSpeed);
        float amplitude = Mathf.Lerp(minAmplitude, maxAmplitude, load);
        float speed = Mathf.Lerp(minSpeed, maxSpeed, load);

        signalPhase += Time.deltaTime * speed;

        float left = -width * 0.5f + 24f;
        float right = width * 0.5f - 24f;
        float step = 0.38f;

        for (int i = 0; i < dots.Length; i++)
        {
            if (dots[i] == null)
            {
                continue;
            }

            float t = dots.Length <= 1 ? 0f : i / (float)(dots.Length - 1);
            float x = Mathf.Lerp(left, right, t);
            float y = Mathf.Sin(signalPhase + i * step) * amplitude;
            bool isCursor = i == dots.Length - 1;

            dots[i].rectTransform.anchoredPosition = new Vector2(x, y);
            dots[i].color = isCursor ? waveHotColor : waveColor;

            if (isCursor)
            {
                currentSignal = y;
            }
        }

        bool inBand = Mathf.Abs(currentSignal) <= bandHalfHeight;

        if (greenBand != null)
        {
            greenBand.color = inBand ? bandHotColor : bandIdleColor;
        }

        if (voltageLabel != null)
        {
            float volts = Mathf.Abs(currentSignal) / Mathf.Max(1f, maxAmplitude) * 230f;
            voltageLabel.text = Mathf.RoundToInt(volts) + " V AC";
        }

        if (loadLabel != null)
        {
            loadLabel.text = "Carrega " + Mathf.RoundToInt(load * 100f) + "%";
        }

        if (loadFill != null)
        {
            loadFill.fillAmount = load;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!active || !interactable)
        {
            return;
        }

        if (Time.unscaledTime - beginTime < 0.3f)
        {
            return;
        }

        if (Time.unscaledTime - lastClickTime < clickCooldown)
        {
            return;
        }

        lastClickTime = Time.unscaledTime;

        if (Mathf.Abs(currentSignal) <= bandHalfHeight)
        {
            hits++;
            UpdateProgress();

            if (manager != null)
            {
                manager.NotifyVoltageHit(hits, requiredHits);
            }

            if (hits >= requiredHits)
            {
                active = false;
                interactable = false;

                if (manager != null)
                {
                    manager.NotifyVoltageCompleted();
                }
            }
        }
        else if (manager != null)
        {
            manager.NotifyVoltageMiss(eventData.position);
        }
    }

    private void EnsureDots()
    {
        if (waveLayer == null)
        {
            return;
        }

        if (dots != null && dots.Length == waveDots)
        {
            return;
        }

        if (dots != null)
        {
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i] != null)
                {
                    Destroy(dots[i].gameObject);
                }
            }
        }

        dots = new Image[waveDots];

        for (int i = 0; i < waveDots; i++)
        {
            GameObject dot = new GameObject("WaveDot", typeof(RectTransform), typeof(Image));
            dot.transform.SetParent(waveLayer, false);

            RectTransform dotRect = dot.GetComponent<RectTransform>();
            dotRect.anchorMin = new Vector2(0.5f, 0.5f);
            dotRect.anchorMax = new Vector2(0.5f, 0.5f);
            dotRect.pivot = new Vector2(0.5f, 0.5f);
            dotRect.sizeDelta = new Vector2(6f, 6f);

            Image dotImage = dot.GetComponent<Image>();
            dotImage.raycastTarget = false;
            dotImage.color = waveColor;

            dots[i] = dotImage;
        }
    }

    private void ResetProgress()
    {
        if (progressCells != null)
        {
            for (int i = 0; i < progressCells.Length; i++)
            {
                if (progressCells[i] != null)
                {
                    progressCells[i].color = progressOffColor;
                }
            }
        }

        if (progressLabel != null)
        {
            progressLabel.text = "APLANAT 0/" + requiredHits;
        }
    }

    private void UpdateProgress()
    {
        if (progressCells != null)
        {
            for (int i = 0; i < progressCells.Length; i++)
            {
                if (progressCells[i] != null)
                {
                    progressCells[i].color = i < hits ? progressOnColor : progressOffColor;
                }
            }
        }

        if (progressLabel != null)
        {
            progressLabel.text = "APLANAT " + hits + "/" + requiredHits;
        }
    }
}
