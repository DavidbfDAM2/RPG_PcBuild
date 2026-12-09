using UnityEngine;

public class WorkshopCameraSorting : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake() 
    {
        Camera camera = GetComponent<Camera>();
        camera.transparencySortMode = UnityEngine.TransparencySortMode.CustomAxis;
        camera.transparencySortAxis = new Vector3(0, 1, 0);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
