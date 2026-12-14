using UnityEngine;
using UnityEngine.UI; // Per obtenir el component Image dels GameObject

public class GeometryGameController : MonoBehaviour
{
    private int selectedPiece = -1;

    [SerializeField]
    private GameObject[] inboxPieces;

    [SerializeField]
    private GameObject[] targets;

    [SerializeField]
    private GameObject[] placedPieces;

    private int placedPieceCount = 0;

    [SerializeField]
    private InteractionPrompt prompt;

    [SerializeField]
    private GameObject returnButton;

    // propietat per comprovar si l'usuari ha finalitzat el minijoc
    public bool IsCompleted { get { return placedPieceCount == inboxPieces.Length; } }

    private void Start()
    {
        prompt.Show("Clica una peça de l'esquerre.\nDesprés clica on encaixa a la figura.\nPrem ESC si vols sortir.");
    }

    public void SelectPiece(int pieceID)
    {
        // Assigna la ID de la peça seleccionada
        selectedPiece = pieceID;

        // recorre l'array targets
        for (int i = 0; i < targets.Length; i++)
        {
            // guarda la imatge en una variable
            Image targetImage = targets[i].GetComponent<Image>();

            // Permet que només el target de la peça seleccionada rebi clics, encara que es superposi amb un altre
            targetImage.raycastTarget = (i == selectedPiece);
        }
    }
    // Mètode que intenta col·locar la peça al target
    public void TryPlace(int targetID)
    {
        if (selectedPiece != targetID)              // Si la peça i el target no coincideixen no fa res
        {
            return;
        }
        else
        {
            placedPieces[targetID].SetActive(true); // Mostra la peça colocada
            inboxPieces[targetID].SetActive(false); // Amaga la peça de la safata
            targets[targetID].SetActive(false);     // Amaga el target de la peça
            selectedPiece = -1;                     // Neteja la selecció
            placedPieceCount++;                     // Incrementa el comptador de peça colocada
        }

        if (IsCompleted)
        {
            prompt.Show("Geometria completada!");
            returnButton.SetActive(true);
        }
    }
}
