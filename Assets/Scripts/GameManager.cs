using UnityEngine;

// Guarda l'estat global de la partida: jugador, límits, àrea anterior i resultat de la PSU.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Resultat del minijoc PSU (el consulta l'escena final de muntatge).
    public bool hasPSU = false;
    public PSUGrade psuTier = PSUGrade.Cap;

    [SerializeField]
    GameObject player;

    // Punt d'unió entre àrees per teletransportar el jugador.
    public string areaJointPoint;

    private string ultimaArea;
    private Vector3 ultimaPosicioJugador;

    // Límits de moviment del jugador dins l'escena.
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

    // Guarda l'àrea que deixem enrere i la posició del jugador.
    public void SetLastArea(string area)
    {
        ultimaArea = area;

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            ultimaPosicioJugador = jugador.transform.position;
        }

        Debug.Log("GameManager: guardem l'àrea anterior: " + ultimaArea);
    }

    public string GetLastArea()
    {
        return ultimaArea;
    }

    public Vector3 GetLastPosition()
    {
        return ultimaPosicioJugador;
    }

    // Guarda els límits amb un petit marge per no tallar el personatge a les vores.
    public void SetPlayerBounds(Vector3 bottomLeft, Vector3 topRight)
    {
        bottomLeftLimit = bottomLeft + new Vector3(.5f, 1f, 0f);
        topRightLimit = topRight + new Vector3(-.5f, -1f, 0f);
    }

    public GameObject CreatePlayer()
    {
        return Instantiate(player, ultimaPosicioJugador, Quaternion.identity);
    }

    // Desa el resultat de la PSU perquè l'escena final el pugui mostrar.
    public void SetPsuResult(PSUGrade tier)
    {
        hasPSU = true;
        psuTier = tier;
    }
}
