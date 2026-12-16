using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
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
    public Sprite spriteContent;      // bit_targeta_content (cara contenta del final)

    [Header("Frases d'en Bit")]
    [TextArea(2, 5)]
    public string[] frases;           // el que diu al principi
    [TextArea(2, 5)]
    public string[] frasesFinals;     // el que diu quan has acabat el minijoc
    public float velocitatLletra = 0.03f;

    [Header("Quan acaba el diàleg final")]
    public UnityEvent quanAcabaDialegFinal;   // aquí s'hi pot connectar obrir la porta, etc.

    private bool jugadorAProp = false;
    private bool parlant = false;
    private bool escrivint = false;
    private bool minijocAcabat = false;
    private int fraseActual = 0;
    private string[] frasesActuals;   // les frases que està dient ara (inicials o finals)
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

    // L'han de cridar els companys des del GameManager quan s'entreguen tots els arxius
    [ContextMenu("Provar final")]     // per provar-ho: clic dret al component mentre fas Play
    public void MinijocAcabat()
    {
        minijocAcabat = true;
        bombolla.SetActive(true);     // torna a sortir la "!" perquè hi vagis a parlar
    }

    // Obro el quadre i trio quines frases toca dir
    void ComencarDialeg()
    {
        frasesActuals = minijocAcabat ? frasesFinals : frases;
        if (frasesActuals.Length == 0) return;

        parlant = true;
        fraseActual = 0;
        bombolla.SetActive(false);
        panellDialeg.SetActive(true);
        MostrarFrase(frasesActuals[fraseActual]);
    }

    // Passo a la frase següent o tanco si ja no n'hi ha més
    void SeguentFrase()
    {
        fraseActual++;

        if (fraseActual < frasesActuals.Length)
            MostrarFrase(frasesActuals[fraseActual]);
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
        textDialeg.maxVisibleCharacters = 0;
        textDialeg.ForceMeshUpdate();
        int total = textDialeg.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            textDialeg.maxVisibleCharacters = i;

            // cada 3 lletres canvio el fotograma de la boca
            if (retrat != null && spritesParla.Length > 0 && i % 3 == 0)
                retrat.sprite = spritesParla[(i / 3) % spritesParla.Length];

            yield return new WaitForSeconds(velocitatLletra);
        }

        AcabarDEscriure();
    }

    // Ensenyo la frase sencera i poso la cara de repòs
    void AcabarDEscriure()
    {
        if (corrutinaEscriure != null) StopCoroutine(corrutinaEscriure);
        escrivint = false;
        textDialeg.maxVisibleCharacters = 99999;

        if (retrat == null) return;

        // al final posa cara contenta; si no, boca tancada
        if (minijocAcabat && spriteContent != null)
            retrat.sprite = spriteContent;
        else if (spritesParla.Length > 0)
            retrat.sprite = spritesParla[0];
    }

    // Tanco el quadre; si era el diàleg final, aviso perquè passi el que toqui
    void AcabarDialeg()
    {
        AcabarDEscriure();
        parlant = false;
        panellDialeg.SetActive(false);

        if (minijocAcabat && fraseActual >= frasesActuals.Length)
            quanAcabaDialegFinal.Invoke();   // només si l'ha escoltat sencer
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