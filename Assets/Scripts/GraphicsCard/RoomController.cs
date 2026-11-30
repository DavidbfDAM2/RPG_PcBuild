using UnityEngine;



public class RoomController : MonoBehaviour// controla el recorregut de l'escena (habilita i deshabilita les zones on ha d'anar el jugador) 
{
    [System.Serializable]
    private class ZoneReferences // agrupa les dues referencies de cada zona de joc: la zona d'interaccio i la llum que indica a l'usuari que la zona esta activa
    {
        public InteractionZone interactionZone;
        public Animator zoneIndicator;
    }
    
    [SerializeField] 
    private ZoneReferences cpuStation;
    
    [SerializeField] 
    private ZoneReferences vramStation;
    
    [SerializeField] 
    private ZoneReferences geometryStation;
    
    [SerializeField] 
    private ZoneReferences texturesColorsStation;
    
    [SerializeField] 
    private ZoneReferences lightingShadowsStation;
    
    [SerializeField] 
    private ZoneReferences screenStation;
    
    [SerializeField] 
    private GameObject outputPackage;
    
    private const string ACTIVEZONEPARAMETER = "ZonaActiva";
    enum RoomStage 
    {
        pickupOrder, 
        searchGeometry,
        playGeometry,
        playTexturesColors,
        playLightingShadows,
        sendOrder,
        sendingOrder,
        orderDelivered
    };
    
    private RoomStage currentStage = RoomStage.pickupOrder;

    // la llum guia al jugador fins a la zona de recollida de l'encarreg de la CPU mentre arriba el paquet
    // la recollida s'habilita quan l'animacio avisa que ha arribat
    void Start()
    {
        cpuStation.zoneIndicator.SetBool(ACTIVEZONEPARAMETER, true);    
        vramStation.zoneIndicator.SetBool(ACTIVEZONEPARAMETER, false);      
    }
    
    // mante la zona d'interaccio i la llum sincronitzades quan totes dues canvien alhora
    private void SetZoneState(ZoneReferences station, bool isActive)
    {
        station.interactionZone.SetActiveZone(isActive);
        station.zoneIndicator.SetBool(ACTIVEZONEPARAMETER, isActive);
    }
    public void OnOrderArrived() 
    {
        if(currentStage == RoomStage.pickupOrder) 
        {
            cpuStation.interactionZone.SetActiveZone(true);
        }
    }
    
    public void OnOrderCollected() 
    {
        if(currentStage == RoomStage.pickupOrder) 
        {
            SetZoneState(cpuStation, false);
            currentStage = RoomStage.searchGeometry;
            SetZoneState(vramStation, true);
            
            Debug.Log("S'ha activat la següent zona");
        }
    }
    
    public void OnVramInteracted()
                                   
    {
        if (currentStage == RoomStage.searchGeometry) 
        {
            SetZoneState(vramStation, false);
            currentStage = RoomStage.playGeometry;
            SetZoneState(geometryStation, true);

            Debug.Log("Taula de geometria activada");
        }        
    }

    // '...Interacted()' inicien els minijocs. '...Completed() marca la fase com a completada per avançar a la seguent
    // (ara els panells de prova s'obren des de l'Inspector amb SetActive i tenen un botó programat per marcar la fase com acabada)
    // quan els metodes '...Interacted()' obrin els minijocs reals, s'ha de treure aquesta accio a l'inspector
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
            SetZoneState(geometryStation, false);
            currentStage = RoomStage.playTexturesColors;
            SetZoneState(texturesColorsStation, true);
            
            Debug.Log("Minijoc de geometria completat");
        }
    }

    public void OnTexturesColorsInteracted()
    {
        if (currentStage == RoomStage.playTexturesColors)
        {
            Debug.Log("Inici del minijoc de la zona de textures i colors");
        }
    }

    public void OnTexturesColorsCompleted()
    {
        if (currentStage == RoomStage.playTexturesColors)
        {
            SetZoneState(texturesColorsStation, false);
            currentStage = RoomStage.playLightingShadows;
            SetZoneState(lightingShadowsStation, true);

            Debug.Log("Minijoc de textures i colors completat");
        }
    }

    public void OnLightingShadowsInteracted()
    {
        if (currentStage == RoomStage.playLightingShadows)
        {
            Debug.Log("Inici del minijoc de la zona d'il·luminació i ombres");
        }
    }

    public void OnLightingShadowsCompleted()
    {
        if (currentStage == RoomStage.playLightingShadows)
        {
            SetZoneState(lightingShadowsStation, false);
            currentStage = RoomStage.sendOrder;
            SetZoneState(screenStation, true);

            Debug.Log("Envia el paquet al monitor");
        }
    }
    
    // apretar 'E' inicia l'enviament. l'escena es completa quan la caixa arriba al monitor 
    public void OnOrderDelivered()
    {
        if (currentStage == RoomStage.sendOrder)
        {
            SetZoneState(screenStation, false);
            currentStage = RoomStage.sendingOrder;
            outputPackage.SetActive(true);

            Debug.Log("Paquet enviat al monitor!");
        }
    }
    // l'animacio avisa quan el paquet arriba al monitor. ara només amaguem la caixa; mes endavant, iniciarem l'animacio del premi
    public void OnOrderReachedScreen() 
    {
        if(currentStage == RoomStage.sendingOrder) 
        {
            currentStage = RoomStage.orderDelivered;
            outputPackage.SetActive(false);

            Debug.Log("El paquet s'ha enviat correctament!");
        }
    }
}