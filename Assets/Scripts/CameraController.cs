using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraController : MonoBehaviour {

    public float camSpeed = 8f;

    private GameObject target;

    private float camHalfHeight;
    private float camHalfWidth;


    public Tilemap backgroundMap;
    private Vector3 bottomLeftCamLimit;
    private Vector3 topRightCamLimit;

    public void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        if (target == null)
        {
            target = GameManager.instance.CreatePlayer();
        }
    }

    // Use this for initialization
    void Start () {
        //posa el target allà on tenim el jugador, busquem el controlador (l'script)
        target = GameObject.FindGameObjectWithTag("Player");

        Debug.Log("CameraController:: Background (min/max) (" + backgroundMap.localBounds.min + "/" + backgroundMap.localBounds.max + ")");

        //posicionem inicialment la camera al mig del mapa
        transform.position = new Vector3(target.transform.position.x, target.transform.position.y, transform.position.z
        );
        Debug.Log("CameraController:: InitialPos: " + transform.position);

        //Recuperem la càmera: Camera.main
        //recuperem la mida de la càmera
        //  ^
        //  |
        // h|   w
        //  |------>
        //
        camHalfHeight = Camera.main.orthographicSize;  //recupera el size (h) de la camera, per ex. 5
        camHalfWidth = camHalfHeight * Camera.main.aspect; //si l'aspect és 16:9, llavors w=8,9
        //camHalfWidth = camHalfHeight * Screen.width / Screen.height; //si l'aspect és 16:9, llavors w=8,9
        Debug.Log("CameraController:: Camera (hW/hH): (" + camHalfWidth + "/" + camHalfHeight + ")");

        //calculem els límits per on es pot moure el centre de la camara, que seran
        // les mides del mapa restant la meitat de la mida de la camara   
        Bounds mapBounds = backgroundMap.localBounds;
        Vector3 mapMin = backgroundMap.transform.TransformPoint(mapBounds.min);
        Vector3 mapMax = backgroundMap.transform.TransformPoint(mapBounds.max);

        bottomLeftCamLimit = new Vector3(mapMin.x + camHalfWidth, mapMin.y + camHalfHeight, transform.position.z);
        topRightCamLimit = new Vector3(mapMax.x - camHalfWidth, mapMax.y - camHalfHeight, transform.position.z);

        //float leftBound = (float)(camHalfWidth - backgroundMap.size.x / 2.0f);
        //float rightBound = (float)(backgroundMap.size.x / 2.0f - camHalfWidth);
        //float bottomBound = (float)(camHalfHeight - backgroundMap.size.y / 2.0f);
        //float topBound = (float)(backgroundMap.size.y / 2.0f - camHalfHeight);

        //bottomLeftCamLimit = transform.position + new Vector3(leftBound, bottomBound, 0f);
        //topRightCamLimit = transform.position + new Vector3(rightBound, topBound, 0f);
        Debug.Log("CameraController:: CameraLimits (min/max): (" + bottomLeftCamLimit + "/" + topRightCamLimit + ")");


        //informem al PlayerController dels Bounds del mapa, que els emmagatzema
        GameManager.instance.SetPlayerBounds(backgroundMap.localBounds.min, backgroundMap.localBounds.max);
    }
    private void Update()
    {
        //posem la camara que segueixi al jugador
        Vector3 posicioPlayer = new Vector3(target.transform.position.x, target.transform.position.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, posicioPlayer, camSpeed * Time.deltaTime);
        //Debug.Log("CameraController:: CamPos: " + transform.position);
    }

    // LateUpdate is called once per frame, after all others Update
    void LateUpdate () {


        //keep the camera inside the bounds: que la camara no surti dels limits, retallem
        Vector3 camClampedPos = new Vector3(
            Mathf.Clamp(transform.position.x, bottomLeftCamLimit.x, topRightCamLimit.x),
            Mathf.Clamp(transform.position.y, bottomLeftCamLimit.y, topRightCamLimit.y),
            transform.position.z);

        transform.position = camClampedPos;
        //Debug.Log("CameraController:: ClampedCamPos: " + transform.position);
    }
}

