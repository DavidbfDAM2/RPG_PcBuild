using System.Collections;
using UnityEngine;
using TMPro;

public class TextZone : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI textUI;
    [TextArea(2, 5)]
    [SerializeField] private string message;
    [SerializeField] private float typeSpeed = 0.03f;
    [SerializeField] private bool showOnce = true;

    private bool shown;
    private Coroutine typing;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (showOnce && shown) return;

        shown = true;
        panel.SetActive(true);

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(TypeText());
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (typing != null) StopCoroutine(typing);
        panel.SetActive(false);
    }

    private IEnumerator TypeText()
    {
        textUI.text = "";
        foreach (char c in message)
        {
            textUI.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}