using UnityEngine;

public class TextureProgress : MonoBehaviour
{
    // COMPTADOR COMPARTIT DE FRAGMENTS
    private int paintedFragments = 0;

    [SerializeField]
    int totalFragments;

    [SerializeField]
    InteractionPrompt prompt;
    
    [SerializeField] 
    GameObject returnButton;

    public bool IsCompleted { get { return paintedFragments == totalFragments; } }

    private void Start()
    {
        prompt.Show($"Has de pintar la figura fent clics\nHas pintat {paintedFragments} de {totalFragments}");
    }

    public void RegisterPaintedFragments()
    {
        paintedFragments++;

        if (paintedFragments == totalFragments)
        {
            prompt.Show("Textures i colors aplicats!");
            returnButton.SetActive(true);
        }
        else
        {
            prompt.Show($"Has de pintar la figura fent clics\nHas pintat {paintedFragments} de {totalFragments}");
        }
    }
    public void ReturnToGpu()
    {
        RoomController activeRoom = FindFirstObjectByType<RoomController>();

        if (activeRoom != null)
        {
            activeRoom.CancelGame();
        }
    }
}
