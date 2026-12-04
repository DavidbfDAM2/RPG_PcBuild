using UnityEngine;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    // Estat del minijoc de la font d'alimentacio (PSU)
    public bool hasPSU = false;
    public int psuWatts = 0;
    public PSUGrade psuTier = PSUGrade.None;

    [SerializeField]
    GameObject player;

    //el punt d'unió entre dues àrees. És com un teletransportador, un punt que 
    // existeix a les dues àrees i que farem servir per canviar d'una a una altra.
    public string areaJointPoint;

    //per controlar la darrera escena quan transitem cap un Screen, la que deixem enrera
    private string lastArea;
    private Vector3 lastPositionPlayer;

    //Per controlar els límits per on ens podem moure
    public Vector3 bottomLeftLimit;
    public Vector3 topRightLimit;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // Guarda la darrera posició del jugador a l'escena
    public void SetLastArea(string area)
    {
        lastArea = area;
        lastPositionPlayer = this.transform.position;
        Debug.Log("PlayerController:: Guardem la darrera Area on hem estat: " + lastArea);
    }

    //Recupera la darrera àrea emmagatzemada on ha estat el Player
    public string GetLastArea()
    {
        return lastArea;
    }

    //Recupera la darrera posició emmagatzemada
    public Vector3 GetLastPosition()
    {
        return lastPositionPlayer;
    }
    //Guarda els bounds per on ens podem moure, amb un petit ajust per no tallar
    // el personatge a les vores.
    public void SetPlayerBounds(Vector3 bottomLeft, Vector3 topRight)
    {
        this.bottomLeftLimit = bottomLeft + new Vector3(.5f, 1f, 0f);
        this.topRightLimit = topRight + new Vector3(-.5f, -1f, 0f);
    }

    public GameObject CreatePlayer()
    {
        return Instantiate(player, lastPositionPlayer,Quaternion.identity);
    }

    // Desa el resultat del minijoc PSU perque l'escena final de muntatge el pugui mostrar.
    public void SetPsuResult(PSUGrade tier, int watts)
    {
        hasPSU = true;
        psuTier = tier;
        psuWatts = watts;
    }
}
