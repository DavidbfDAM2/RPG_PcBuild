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

    public void SetHighlight(bool value)
    {
        if (highlight != null)
        {
            highlight.enabled = value;
        }
    }
}

// Permet arrossegar un connector de la PSU fins al seu socket.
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

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Transform homeParent;
    private Vector2 homeAnchoredPosition;
    private Vector2 homeSize;
    private int homeSiblingIndex;
    private bool connected;
    private bool interactable = true;
    private CableSocket occupiedSocket;
    private bool initialized;

    private void Awake()
    {
        EnsureInitialized();
    }

    private void OnDisable()
    {
        ClearHighlights();
    }

    private void EnsureInitialized()
    {
        if (rect == null)
        {
            rect = GetComponent<RectTransform>();
        }

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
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

        if (!initialized && transform.parent != null)
        {
            homeParent = transform.parent;
            homeAnchoredPosition = rect.anchoredPosition;
            homeSize = rect.sizeDelta;
            homeSiblingIndex = transform.GetSiblingIndex();
            initialized = true;
        }

        if (label != null && string.IsNullOrEmpty(label.text))
        {
            label.text = cableLabel;
        }

        if (body != null && !connected)
        {
            body.color = normalColor;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        EnsureInitialized();

        if (!interactable || connected)
        {
            return;
        }

        if (manager != null)
        {
            manager.StartTimer();

            if (manager.cableDragLayer != null)
            {
                transform.SetParent(manager.cableDragLayer, true);
            }
        }

        rect.localScale = Vector3.one * 1.06f;
        canvasGroup.blocksRaycasts = false;

        if (body != null)
        {
            body.color = hoverColor;
            body.raycastTarget = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!interactable || connected)
        {
            return;
        }

        if (manager == null || manager.cableDragLayer == null)
        {
            return;
        }

        Vector2 localPosition;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            manager.cableDragLayer, eventData.position, GetEventCamera(), out localPosition))
        {
            rect.anchoredPosition = localPosition;
        }

        UpdateHighlights(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!interactable || connected)
        {
            return;
        }

        ClearHighlights();

        CableSocket hit = FindSocket(eventData.position);

        if (hit == null)
        {
            StartCoroutine(ReturnHome());
            return;
        }

        if (hit.id == cableId && !hit.occupied)
        {
            Connect(hit);
        }
        else
        {
            if (manager != null)
            {
                manager.NotifyCableMismatch(eventData.position);
            }

            StartCoroutine(ReturnHome());
        }
    }

    private CableSocket FindSocket(Vector2 screenPosition)
    {
        if (manager == null || manager.sockets == null)
        {
            return null;
        }

        Camera eventCamera = GetEventCamera();

        for (int i = 0; i < manager.sockets.Length; i++)
        {
            CableSocket socket = manager.sockets[i];

            if (socket == null || socket.rect == null)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(socket.rect, screenPosition, eventCamera))
            {
                return socket;
            }
        }

        return null;
    }

    private void Connect(CableSocket socket)
    {
        connected = true;
        occupiedSocket = socket;
        socket.occupied = true;
        socket.SetHighlight(false);

        if (socket.rect != null)
        {
            transform.SetParent(socket.rect.parent, false);
            rect.anchoredPosition = socket.rect.anchoredPosition;
            transform.SetAsLastSibling();
        }

        rect.localScale = Vector3.one;
        rect.sizeDelta = new Vector2(180f, 52f);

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

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
        }

        if (manager != null)
        {
            manager.NotifyCableConnected();
        }
    }

    private IEnumerator ReturnHome()
    {
        EnsureInitialized();

        if (body != null)
        {
            body.color = normalColor;
            body.raycastTarget = true;
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        if (manager == null || manager.cableDragLayer == null || homeParent == null)
        {
            if (homeParent != null)
            {
                transform.SetParent(homeParent, false);
                rect.anchoredPosition = homeAnchoredPosition;
            }

            rect.localScale = Vector3.one;
            yield break;
        }

        Vector3 homeWorld = homeParent.TransformPoint(new Vector3(homeAnchoredPosition.x, homeAnchoredPosition.y, 0f));
        Vector2 homeScreen = RectTransformUtility.WorldToScreenPoint(GetEventCamera(), homeWorld);
        Vector2 homeLocal;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            manager.cableDragLayer, homeScreen, GetEventCamera(), out homeLocal);

        Vector2 start = rect.anchoredPosition;
        float t = 0f;

        while (t < 0.18f)
        {
            t += Time.unscaledDeltaTime;
            rect.anchoredPosition = Vector2.Lerp(start, homeLocal, t / 0.18f);
            yield return null;
        }

        transform.SetParent(homeParent, false);
        transform.SetSiblingIndex(homeSiblingIndex);
        rect.anchoredPosition = homeAnchoredPosition;
        rect.localScale = Vector3.one;
    }

    public void ResetCable()
    {
        EnsureInitialized();

        if (occupiedSocket != null)
        {
            occupiedSocket.occupied = false;
            occupiedSocket.SetHighlight(false);
            occupiedSocket = null;
        }

        connected = false;
        interactable = true;

        if (homeParent != null)
        {
            transform.SetParent(homeParent, false);
            transform.SetSiblingIndex(homeSiblingIndex);
            rect.anchoredPosition = homeAnchoredPosition;
        }

        rect.localScale = Vector3.one;
        rect.sizeDelta = homeSize;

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

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = true;
        }

        ClearHighlights();
    }

    public void SetInteractable(bool value)
    {
        EnsureInitialized();
        interactable = value;

        if (body != null)
        {
            body.raycastTarget = value && !connected;
        }

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = value && !connected;
        }
    }

    private void UpdateHighlights(Vector2 screenPosition)
    {
        if (manager == null || manager.sockets == null)
        {
            return;
        }

        Camera eventCamera = GetEventCamera();

        for (int i = 0; i < manager.sockets.Length; i++)
        {
            CableSocket socket = manager.sockets[i];

            if (socket == null || socket.rect == null)
            {
                continue;
            }

            bool over = RectTransformUtility.RectangleContainsScreenPoint(socket.rect, screenPosition, eventCamera);
            socket.SetHighlight(over);
        }
    }

    private void ClearHighlights()
    {
        if (manager == null || manager.sockets == null)
        {
            return;
        }

        for (int i = 0; i < manager.sockets.Length; i++)
        {
            if (manager.sockets[i] != null)
            {
                manager.sockets[i].SetHighlight(false);
            }
        }
    }

    private Camera GetEventCamera()
    {
        if (manager != null && manager.uiCanvas != null &&
            manager.uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            return manager.uiCanvas.worldCamera;
        }

        return null;
    }
}
