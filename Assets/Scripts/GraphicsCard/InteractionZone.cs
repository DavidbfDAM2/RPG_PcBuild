using UnityEngine;
using UnityEngine.Events;

public class InteractionZone : MonoBehaviour
{
    [SerializeField]
    private bool activeZone = false; // per fer proves a linspector true/false
    
    [SerializeField]
    private UnityEvent onInteraction;
    
    [SerializeField]
    private InteractionPrompt prompt;

    [SerializeField]
    private string actionMessage;
    private bool playerInZone = false;
    

    // Update is called once per frame
    void Update()
    {
        if (playerInZone && Input.GetKeyDown(KeyCode.E) && activeZone)
        {
            onInteraction.Invoke();
            //Debug.Log("El jugador ha premut 'E'");
        }
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerInZone = true;
            RefreshPrompt();
            //Debug.Log("El jugador ha entrat a la zona");
        }
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerInZone = false;
            RefreshPrompt();
            //Debug.Log("El jugador ha sortit de la zona");
        }
    }
    
    public void SetActiveZone(bool isActive) // la zona pot activar-se amb el jugador ja dins del trigger; per aixo tambe actualitzem l'avis aqui
    {
        activeZone = isActive;
        RefreshPrompt();
    }

    private void RefreshPrompt()
    {
        if (prompt != null)
        {
            if (playerInZone && activeZone)
            {
                prompt.Show(actionMessage);
            }
            else
            {
                prompt.Hide();
            }
        }        
    }
}