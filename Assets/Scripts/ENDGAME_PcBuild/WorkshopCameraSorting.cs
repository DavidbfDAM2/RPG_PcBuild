using UnityEngine;

public class WorkshopCameraSorting : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake() 
    {
        Camera camera = GetComponent<Camera>();
        camera.transparencySortMode = UnityEngine.TransparencySortMode.CustomAxis; // ordenem per 'Y' els elements que tenen la mateixa 'Sorting Layer' i el mateix 'Order in Layer'. Aixo ens permet que el jugador es dibuixi al davant o al darrere segons la seva posicio
        camera.transparencySortAxis = new Vector3(0, 1, 0);  // fem servir la posicio vertical (Y) per desfer l'empat (els elements amb una 'Y' mes baixa es dibuixen per davant)                  
    }    
}