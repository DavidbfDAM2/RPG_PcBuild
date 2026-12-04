using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// identifica les sis proves que s'han de completar per obrir el taller de muntatge (escena final)
// 'CPU' compta com una sola prova (tot i que en completarse, el player obtindra el processador + dissipador com a unica recompensa)
public enum ChallengeId
{
    CPU,
    GPU,
    RAM,
    SSD,
    PowerSupply,
    Motherboard
}

// premis de la sala GPU ordenades de pitjor a millor per poderlos comparar
public enum GpuTier
{
    None = 0,
    Low = 1,
    Medium = 2,
    High = 3
}
public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject player;

    // guarda les proves completades durant la partida, en qualsevol ordre. el 'HashSet' evita que repetir una prova faci pujar el comptador
    private readonly HashSet<ChallengeId> completedChallenges = new HashSet<ChallengeId>();
    private GpuTier _bestGpuTier = GpuTier.None;
    
    //per controlar la darrera escena quan transitem cap un Screen, la que deixem enrera
    private string lastArea;
    private Vector3 lastPositionPlayer;
    public static GameManager instance; 

    //el punt d'unió entre dues àrees. És com un teletransportador, un punt que 
    // existeix a les dues àrees i que farem servir per canviar d'una a una altra.
    public string areaJointPoint;    

    //Per controlar els límits per on ens podem moure
    public Vector3 bottomLeftLimit;
    public Vector3 topRightLimit;

    // PROPIETAT amb accessor de lectura
    public GpuTier BestGpuTier
    {
        get { return this._bestGpuTier; }        
    }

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

    // ¡¡¡¡¡¡¡¡¡¡¡  cada sala ha de cridar aquest metode quan entrega la recompensa al jugador !!!!!!!!!!!!!
    // exemple per a la sala de RAM: GameManager.instance.RegisterCompletedChallenge(ChallengeId.RAM); 
    public void RegisterCompletedChallenge(ChallengeId challenge)
    {
        completedChallenges.Add(challenge);
    }

    // 'completedChallenges.Count' compta les proves diferents que ha fet el player
    // 'GetValues' obte tots els valors de 'ChallengeId' i 'Length' en compta el total
    // si els dos nombres coincideixen, el jugador ha completat totes les proves
    public bool AreAllChallengesCompleted() 
    {
        return completedChallenges.Count == System.Enum.GetValues(typeof(ChallengeId)).Length; // 'System.Enum.GetValues.....' substitueix numero magic '6' per si afegissim mes proves o en treiessim alguna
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

    public void RegisterGpuReward(GpuTier tier) // metode de la sala GPU per sobreescriure la GPU si l'usuari repeteix la prova i en guanya una de millor qualitat (tier)
    {
        if (tier != GpuTier.None)
        {
            RegisterCompletedChallenge(ChallengeId.GPU);

            if (tier > _bestGpuTier)
            {
                _bestGpuTier = tier;
            }
        }
    }
}
