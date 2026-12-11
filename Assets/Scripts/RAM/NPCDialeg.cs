using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPCDialeg : MonoBehaviour
{
    [Header("Objectes de l'escena")]
    public GameObject bombolla;       // la "!" que surt a sobre d'en Bit
    public GameObject panellDialeg;   // el quadre de diàleg del Canvas
    public TMP_Text textDialeg;       // el text on surten les frases

    [Header("Retrat que parla")]
    public Image retrat;              // la Image "Retrat" del panell
    public Sprite[] spritesParla;     // els 4 fotogrames de bit_targeta_parla

    [Header("Frases d'en Bit")]
    [TextArea(2, 5)]                  // fa la caixa de text més gran a l'Inspector
    public string[] frases;
    public float velocitatLletra = 0.03f;   // segons entre lletra i lletra

    private bool jugadorAProp = false;
    private bool parlant = false;
    private bool escrivint = false;
    private int fraseActual = 0;
    private Coroutine corrutinaEscriure;

    // Quan entres a l'escena surt la bombolla i el diàleg està amagat
    void Start()
    {
        bombolla.SetActive(true);
        panellDialeg.SetActive(false);
    }

    // Miro cada frame si el jugador prem la E estant a prop
    void Update()
    {
        if (jugadorAProp && Input.GetKeyDown(KeyCode.E))
        {
            if (!parlant)
                ComencarDialeg();
            else if (escrivint)
                AcabarDEscriure();   // si encara escriu, la E ensenya tota la frase de cop
            else
                SeguentFrase();
        }
    }

    // Obro el quadre i començo a escriure la primera frase
    void ComencarDialeg()
    {
        if (frases.Length == 0) return;

        parlant = true;
        fraseActual = 0;
        bombolla.SetActive(false);
        panellDialeg.SetActive(true);
        MostrarFrase(frases[fraseActual]);
    }

    // Passo a la frase següent o tanco si ja no n'hi ha més
    void SeguentFrase()
    {
        fraseActual++;

        if (fraseActual < frases.Length)
            MostrarFrase(frases[fraseActual]);
        else
            AcabarDialeg();
    }

    // Començo l'efecte de màquina d'escriure
    void MostrarFrase(string frase)
    {
        if (corrutinaEscriure != null) StopCoroutine(corrutinaEscriure);
        corrutinaEscriure = StartCoroutine(Escriure(frase));
    }

    // Ensenyo les lletres d'una en una i vaig movent la boca d'en Bit
    IEnumerator Escriure(string frase)
    {
        escrivint = true;
        textDialeg.text = frase;
        textDialeg.maxVisibleCharacters = 0;      // amago totes les lletres
        textDialeg.ForceMeshUpdate();             // perquè TMP compti bé les lletres
        int total = textDialeg.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            textDialeg.maxVisibleCharacters = i;  // ensenyo una lletra més

            // cada 3 lletres canvio el fotograma de la boca
            if (retrat != null && spritesParla.Length > 0 && i % 3 == 0)
                retrat.sprite = spritesParla[(i / 3) % spritesParla.Length];

            yield return new WaitForSeconds(velocitatLletra);
        }

        AcabarDEscriure();
    }

    // Ensenyo la frase sencera i deixo la boca tancada
    void AcabarDEscriure()
    {
        if (corrutinaEscriure != null) StopCoroutine(corrutinaEscriure);
        escrivint = false;
        textDialeg.maxVisibleCharacters = 99999;

        if (retrat != null && spritesParla.Length > 0)
            retrat.sprite = spritesParla[0];      // el primer fotograma té la boca tancada
    }

    // Tanco el quadre (la bombolla no torna a sortir fins que tornis a entrar a l'escena)
    void AcabarDialeg()
    {
        AcabarDEscriure();
        parlant = false;
        panellDialeg.SetActive(false);
    }

    // El jugador entra a la zona d'en Bit
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            jugadorAProp = true;
    }

    // El jugador surt de la zona: si estava parlant, es tanca el diàleg
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorAProp = false;
            if (parlant) AcabarDialeg();
        }
    }
}