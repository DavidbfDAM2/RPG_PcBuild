using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

public class CpuPackageArrivalNotifier : MonoBehaviour
{
    [SerializeField]
    private CpuPackagePickup packagePickup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void NotifyArrival() 
    {
        packagePickup.MarkPackageArrival();
        //Debug.Log("La caixa ha arribat al final del recorregut");
    }
}
