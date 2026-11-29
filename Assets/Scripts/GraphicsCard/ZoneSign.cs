using UnityEngine;

public class ZoneSign : MonoBehaviour
{

    [SerializeField]
    private GameObject signText;

    private void OnTriggerEnter2D(Collider2D collider) 
    {
        if (collider.CompareTag("Player")) 
        {
            signText.SetActive(true);
            //Debug.Log("El jugador ha entrat a la zona del cartell");
        }
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            signText.SetActive(false);
            //Debug.Log("El jugador ha sortit de la zona del cartell");
        }
    }
}