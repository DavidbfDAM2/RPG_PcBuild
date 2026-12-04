using UnityEngine;

public class GeometryGameController : MonoBehaviour
{
    private bool doorSelected = false;

    [SerializeField]
    private GameObject doorPiece;
    [SerializeField]
    private GameObject doorTarget;
    [SerializeField]
    private GameObject placeDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectDoor()
    {
        doorSelected = true;
        Debug.Log("Porta seleccionada");
    }
    public void PlaceDoor()
    {
        if(!doorSelected)
        {
            return;
        }
        else
        {
            placeDoor.SetActive(true);
            doorPiece.SetActive(false);
            doorTarget.SetActive(false);
            doorSelected = false;
        }
    }
}
