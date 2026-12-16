using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class CableSocket
{
    public string id;
    public RectTransform rect;
    public Image highlight;

    [System.NonSerialized]
    public bool occupied;

    public void EstablirRessaltat(bool valor)
    {
        if (highlight != null)
        {
            highlight.enabled = valor;
        }
    }
}

// Permet arrossegar un connector de la PSU fins al seu endoll.
public class CableDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string cableId;
    public string cableLabel;
    public PSUMiniGameManager manager;

    public Image body;
    public TMP_Text label;

    public Color normalColor = new Color(0.16f, 0.22f, 0.32f, 1f);
    public Color connectedColor = new Color(0.18f, 0.85f, 0.45f, 1f);
    public Color hoverColor = new Color(0.35f, 0.55f, 0.85f, 1f);

    private RectTransform rectTransform;
    private CanvasGroup grupCanvas;
    private Transform pareOriginal;
    private Vector2 posicioOriginal;
    private Vector2 midaOriginal;
    private int indexOriginal;
    private bool connectat;
    private bool interactuable = true;
    private CableSocket endollOcupat;
    private bool inicialitzat;

    private void Awake()
    {
        AssegurarInicialitzacio();
    }

    private void OnDisable()
    {
        NetejarRessaltats();
    }

    private void AssegurarInicialitzacio()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (grupCanvas == null)
        {
            grupCanvas = GetComponent<CanvasGroup>();
            if (grupCanvas == null)
            {
                grupCanvas = gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (body == null)
        {
            body = GetComponent<Image>();
        }

        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }

        if (manager == null)
        {
            manager = PSUMiniGameManager.Instance;
        }

        if (!inicialitzat && transform.parent != null)
        {
            pareOriginal = transform.parent;
            posicioOriginal = rectTransform.anchoredPosition;
            midaOriginal = rectTransform.sizeDelta;
            indexOriginal = transform.GetSiblingIndex();
            inicialitzat = true;
        }

        if (label != null && string.IsNullOrEmpty(label.text))
        {
            label.text = cableLabel;
        }

        if (body != null && !connectat)
        {
            body.color = normalColor;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        AssegurarInicialitzacio();

        if (interactuable && !connectat)
        {
            if (manager != null)
            {
                manager.IniciarTemporitzador();

                if (manager.cableDragLayer != null)
                {
                    transform.SetParent(manager.cableDragLayer, true);
                }
            }

            rectTransform.localScale = Vector3.one * 1.06f;
            grupCanvas.blocksRaycasts = false;

            if (body != null)
            {
                body.color = hoverColor;
                body.raycastTarget = false;
            }
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (interactuable && !connectat && manager != null && manager.cableDragLayer != null)
        {
            Vector2 posicioLocal;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                manager.cableDragLayer, eventData.position, ObtenirCamera(), out posicioLocal))
            {
                rectTransform.anchoredPosition = posicioLocal;
            }

            ActualitzarRessaltats(eventData.position);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (interactuable && !connectat)
        {
            NetejarRessaltats();

            CableSocket endoll = BuscarEndoll(eventData.position);

            if (endoll == null)
            {
                StartCoroutine(TornarACasa());
            }
            else if (endoll.id == cableId && !endoll.occupied)
            {
                Connectar(endoll);
            }
            else
            {
                if (manager != null)
                {
                    manager.NotificarEncaixIncorrecte(eventData.position);
                }

                StartCoroutine(TornarACasa());
            }
        }
    }

    private CableSocket BuscarEndoll(Vector2 posicioPantalla)
    {
        CableSocket trobat = null;

        if (manager != null && manager.sockets != null)
        {
            Camera camera = ObtenirCamera();

            for (int i = 0; i < manager.sockets.Length; i++)
            {
                CableSocket endoll = manager.sockets[i];

                if (endoll != null && endoll.rect != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(endoll.rect, posicioPantalla, camera))
                {
                    trobat = endoll;
                    break;
                }
            }
        }

        return trobat;
    }

    private void Connectar(CableSocket endoll)
    {
        connectat = true;
        endollOcupat = endoll;
        endoll.occupied = true;
        endoll.EstablirRessaltat(false);

        if (endoll.rect != null)
        {
            transform.SetParent(endoll.rect.parent, false);
            rectTransform.anchoredPosition = endoll.rect.anchoredPosition;
            transform.SetAsLastSibling();
        }

        rectTransform.localScale = Vector3.one;
        rectTransform.sizeDelta = new Vector2(180f, 52f);

        if (body != null)
        {
            body.color = connectedColor;
            body.raycastTarget = false;
        }

        if (label != null)
        {
            label.text = "OK";
            label.color = Color.white;
        }

        if (grupCanvas != null)
        {
            grupCanvas.blocksRaycasts = false;
        }

        if (manager != null)
        {
            manager.NotificarCableConnectat();
        }
    }

    private IEnumerator TornarACasa()
    {
        AssegurarInicialitzacio();

        if (body != null)
        {
            body.color = normalColor;
            body.raycastTarget = true;
        }

        if (grupCanvas != null)
        {
            grupCanvas.blocksRaycasts = true;
        }

        if (pareOriginal == null)
        {
            rectTransform.localScale = Vector3.one;
        }
        else if (manager == null || manager.cableDragLayer == null)
        {
            transform.SetParent(pareOriginal, false);
            rectTransform.anchoredPosition = posicioOriginal;
            rectTransform.localScale = Vector3.one;
        }
        else
        {
            Vector3 posicioMonOriginal = pareOriginal.TransformPoint(
                new Vector3(posicioOriginal.x, posicioOriginal.y, 0f));
            Vector2 posicioPantallaOriginal = RectTransformUtility.WorldToScreenPoint(
                ObtenirCamera(), posicioMonOriginal);
            Vector2 posicioLocalOriginal;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                manager.cableDragLayer, posicioPantallaOriginal, ObtenirCamera(), out posicioLocalOriginal);

            Vector2 inici = rectTransform.anchoredPosition;
            float t = 0f;

            while (t < 0.18f)
            {
                t += Time.unscaledDeltaTime;
                rectTransform.anchoredPosition = Vector2.Lerp(inici, posicioLocalOriginal, t / 0.18f);
                yield return null;
            }

            transform.SetParent(pareOriginal, false);
            transform.SetSiblingIndex(indexOriginal);
            rectTransform.anchoredPosition = posicioOriginal;
            rectTransform.localScale = Vector3.one;
        }
    }

    public void ReiniciarCable()
    {
        AssegurarInicialitzacio();

        if (endollOcupat != null)
        {
            endollOcupat.occupied = false;
            endollOcupat.EstablirRessaltat(false);
            endollOcupat = null;
        }

        connectat = false;
        interactuable = true;

        if (pareOriginal != null)
        {
            transform.SetParent(pareOriginal, false);
            transform.SetSiblingIndex(indexOriginal);
            rectTransform.anchoredPosition = posicioOriginal;
        }

        rectTransform.localScale = Vector3.one;
        rectTransform.sizeDelta = midaOriginal;

        if (body != null)
        {
            body.color = normalColor;
            body.raycastTarget = true;
        }

        if (label != null)
        {
            label.text = cableLabel;
            label.color = Color.white;
        }

        if (grupCanvas != null)
        {
            grupCanvas.blocksRaycasts = true;
        }

        NetejarRessaltats();
    }

    public void EstablirInteractuable(bool valor)
    {
        AssegurarInicialitzacio();
        interactuable = valor;

        if (body != null)
        {
            body.raycastTarget = valor && !connectat;
        }

        if (grupCanvas != null)
        {
            grupCanvas.blocksRaycasts = valor && !connectat;
        }
    }

    private void ActualitzarRessaltats(Vector2 posicioPantalla)
    {
        if (manager != null && manager.sockets != null)
        {
            Camera camera = ObtenirCamera();

            for (int i = 0; i < manager.sockets.Length; i++)
            {
                CableSocket endoll = manager.sockets[i];

                if (endoll != null && endoll.rect != null)
                {
                    bool aSobre = RectTransformUtility.RectangleContainsScreenPoint(
                        endoll.rect, posicioPantalla, camera);
                    endoll.EstablirRessaltat(aSobre);
                }
            }
        }
    }

    private void NetejarRessaltats()
    {
        if (manager != null && manager.sockets != null)
        {
            for (int i = 0; i < manager.sockets.Length; i++)
            {
                if (manager.sockets[i] != null)
                {
                    manager.sockets[i].EstablirRessaltat(false);
                }
            }
        }
    }

    private Camera ObtenirCamera()
    {
        Camera camera = null;

        if (manager != null && manager.uiCanvas != null &&
            manager.uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            camera = manager.uiCanvas.worldCamera;
        }

        return camera;
    }
}
