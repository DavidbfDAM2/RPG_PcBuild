using UnityEngine;

public class CpuPackagePickup : MonoBehaviour
{
    [SerializeField]
    private GameObject packageObject;

    [SerializeField]
    private Animator vRamIndicatorAnimator;
    
    [SerializeField]
    private Animator orderIndicatorAnimator;

    private bool playerInZone = false;
    private bool packageArrived = false;
    private bool packageColected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orderIndicatorAnimator.SetBool("ZonaActiva", true); //encenem lindicador de la zona de recollida en iniciar l'escena
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInZone && Input.GetKeyDown(KeyCode.E) && packageArrived && !packageColected) 
        {
            packageColected = true;                                 // marquem la caixa com a recollida
            packageObject.SetActive(false);                         // desactivem la caixa en recollir-la
            orderIndicatorAnimator.SetBool("ZonaActiva", false);    // apaguem lindicador de la zona per encendre el seguent
            vRamIndicatorAnimator.SetBool("ZonaActiva", true);      // activem lanimacio del llum de la seguent zona
            //Debug.Log("El jugador ha premut 'E'");
        }        
    }
    private void OnTriggerEnter2D(Collider2D collider) 
    {
        if (collider.CompareTag("Player")) 
        {
            playerInZone = true;
            Debug.Log("El jugador ha entrat a la zona de recollida");
        }
    }
    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerInZone = false;
            Debug.Log("El jugador ha sortit de la zona de recollida");
        }
    }
    public void MarkPackageArrival() 
    {
        packageArrived = true;
    }
}
