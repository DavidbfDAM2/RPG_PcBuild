using System.Collections.Generic;
using UnityEngine;

public class RamGameManager : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private Transform fitxer;
    [SerializeField] private Transform[] puntsAparicio;

    [SerializeField] private float distanciaRecollida = 1f;
    [SerializeField] private float distanciaLliurament = 1.15f;
    [SerializeField] private Vector3 posicioCarregat = new Vector3(0f, 1.1f, 0f);

    private readonly List<Animator> xipsPendents = new List<Animator>();
    private Animator xipActiu;
    private int ultimPunt = -1;

    private void Start()
    {
        Animator[] xips = GetComponentsInChildren<Animator>();

        if (jugador == null || fitxer == null || xips.Length != 8 ||
            puntsAparicio == null || puntsAparicio.Length < 2)
        {
            Debug.LogError(
                "Assigna el jugador, el fitxer i almenys dos punts d'aparició. " +
                "Punt_Xips ha de contenir els vuit xips amb Animator.", this);
            enabled = false;
            return;
        }

        foreach (Transform punt in puntsAparicio)
        {
            if (punt == null)
            {
                Debug.LogError("Hi ha un camp buit a Punts Aparicio.", this);
                enabled = false;
                return;
            }
        }

        xipsPendents.AddRange(xips);
        FerApareixerFitxer();
    }

    private void LateUpdate()
    {
        if (xipActiu == null)
        {
            if (Vector2.Distance(jugador.position, fitxer.position) <= distanciaRecollida)
            {
                RecollirFitxer();
            }

            return;
        }

        if (Vector2.Distance(jugador.position, xipActiu.transform.position) <= distanciaLliurament)
        {
            LliurarFitxer();
            return;
        }

        fitxer.position = jugador.position + posicioCarregat;
    }

    private void RecollirFitxer()
    {
        int index = Random.Range(0, xipsPendents.Count);
        xipActiu = xipsPendents[index];
        xipActiu.Play("Base Layer.Pampallugues", 0, 0f);
        fitxer.position = jugador.position + posicioCarregat;
    }

    private void LliurarFitxer()
    {
        xipActiu.Play("Base Layer.Punt_Completat", 0, 0f);
        xipsPendents.Remove(xipActiu);
        xipActiu = null;

        if (xipsPendents.Count == 0)
        {
            fitxer.gameObject.SetActive(false);

            if (GameManager.instance != null)
            {
                GameManager.instance.RegisterCompletedChallenge(ChallengeId.RAM);
            }

            enabled = false;
            return;
        }

        FerApareixerFitxer();
    }

    private void FerApareixerFitxer()
    {
        int index = Random.Range(0, puntsAparicio.Length);

        if (ultimPunt >= 0)
        {
            index = Random.Range(0, puntsAparicio.Length - 1);

            if (index >= ultimPunt)
            {
                index++;
            }
        }

        ultimPunt = index;
        fitxer.position = puntsAparicio[index].position;
    }
}