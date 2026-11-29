using UnityEngine;

public class RoomController : MonoBehaviour
{
    // camps per les llums que indiquen la zona que esta activa
    [SerializeField]
    private Animator indicatorCPU;
    
    [SerializeField]
    private Animator indicatorVRAM;
    
    [SerializeField]
    private Animator indicatorGEOMETRY;
    
    [SerializeField]
    private Animator indicatorTEXTURESCOLORS;

    // camps per les zones de lescena
    [SerializeField]
    private InteractionZone cpuPickupZone;
    
    [SerializeField]
    private InteractionZone vRamPickupZone;
    
    [SerializeField]
    private InteractionZone geometryPlayZone;
    
    [SerializeField]
    private InteractionZone texturesColorsPlayZone;

    enum RoomStage 
    {
        pickupOrder, 
        searchGeometry,
        playGeometry,
        searchTexturesColors,
        playTexturesColors
    };
    
    private RoomStage currentStage = RoomStage.pickupOrder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indicatorCPU.SetBool("ZonaActiva", true);    // encenem lindicador de la zona de recollida en iniciar lescena
        indicatorVRAM.SetBool("ZonaActiva", false);      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnOrderArrived() 
    {
        if(currentStage == RoomStage.pickupOrder) 
        {
            cpuPickupZone.SetActiveZone(true);
        }
    }
    
    public void OnOrderCollected() 
    {
        if(currentStage == RoomStage.pickupOrder) 
        {
            cpuPickupZone.SetActiveZone(false);                 // desactivem la zona de la recollida per no poder recollir dos cops el paquet
            currentStage = RoomStage.searchGeometry;
            vRamPickupZone.SetActiveZone(true);                 // activem la zona del magatzem de vram
            indicatorCPU.SetBool("ZonaActiva", false);
            indicatorVRAM.SetBool("ZonaActiva", true);
            Debug.Log("S'ha activat la següent zona");
        }
    }
    
    public void OnVramInteracted() 
    {
        if(currentStage == RoomStage.searchGeometry) 
        {
            vRamPickupZone.SetActiveZone(false);
            currentStage = RoomStage.playGeometry;
            geometryPlayZone.SetActiveZone(true);
            indicatorVRAM.SetBool("ZonaActiva", false);
            indicatorGEOMETRY.SetBool("ZonaActiva", true);
            
            Debug.Log("Taula de geometria activada");
        }
        else if(currentStage == RoomStage.searchTexturesColors) 
        {
            vRamPickupZone.SetActiveZone(false);
            currentStage = RoomStage.playTexturesColors;
            texturesColorsPlayZone.SetActiveZone(true);
            indicatorVRAM.SetBool("ZonaActiva", false);
            indicatorTEXTURESCOLORS.SetBool("ZonaActiva", true);

            Debug.Log("Taula de textures i colors activada");
        }
    }

    public void OnGeometryInteracted() 
    {
        if(currentStage == RoomStage.playGeometry) 
        {
            Debug.Log("Inici del minijoc de la zona de geometria");
        }
    }

    public void OnGeometryCompleted() 
    {
        if(currentStage == RoomStage.playGeometry) 
        {
            geometryPlayZone.SetActiveZone(false);
            indicatorGEOMETRY.SetBool("ZonaActiva", false);
            currentStage = RoomStage.searchTexturesColors;
            vRamPickupZone.SetActiveZone(true);
            indicatorVRAM.SetBool("ZonaActiva", true);
            Debug.Log("Minijoc completat");

        }
    }

}