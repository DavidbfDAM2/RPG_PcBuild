using UnityEngine;

public class GeometryFigureSelector : MonoBehaviour
{
    // Array que conté els 3 puzzles
    [SerializeField]
    private GameObject[] figures;

    private int indexFigures = -1;

    [SerializeField]
    private InteractionPrompt prompt;

    public GeometryFigure SelectedFigure { get { return (GeometryFigure)indexFigures; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Assignem un index random de l'array per escollir aleatoriament el puzzle
        indexFigures = Random.Range(0, figures.Length);
        // Activem el puzzle
        figures[indexFigures].SetActive(true);
        Debug.Log(SelectedFigure);

        prompt.Show("Clica una peça de l'esquerre.\nDesprés clica on encaixa a la figura.\nPrem ESC si vols sortir.");
    }
    // Mètode per tornar a la sala GPU
    public void ReturnToGpu()
    {
        RoomController activeRoom = FindFirstObjectByType<RoomController>();

        if(activeRoom != null)
        {
            activeRoom.CancelGeometryGame();
        }
    }
}
