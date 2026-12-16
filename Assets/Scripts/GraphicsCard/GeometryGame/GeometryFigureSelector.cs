using UnityEngine;

public class GeometryFigureSelector : MonoBehaviour
{
    // Array que conté els 3 puzzles
    [SerializeField]
    private GameObject[] figures;

    private int indexFigures = -1;

    public GeometryFigure SelectedFigure { get { return (GeometryFigure)indexFigures; } }

    [SerializeField]
    private bool useSavedFigure;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!useSavedFigure)
        {
            // Assignem un index random de l'array per escollir aleatoriament el puzzle
            indexFigures = Random.Range(0, figures.Length);
        }
        else
        {
            RoomController activeRoom = FindFirstObjectByType<RoomController>();

            if(activeRoom != null && activeRoom.completedFigure.HasValue)
            {
                indexFigures = (int)activeRoom.completedFigure.Value;
            }
            // Aquesta condició és per si falla tingui per defecte la casa
            else
            { indexFigures = 2; }
        }

        // Activem el puzzle
        figures[indexFigures].SetActive(true);
    }
    // Mètode per tornar a la sala GPU
    public void ReturnToGpu()
    {
        RoomController activeRoom = FindFirstObjectByType<RoomController>();

        if(activeRoom != null)
        {
            activeRoom.CancelGame();
        }
    }
}
