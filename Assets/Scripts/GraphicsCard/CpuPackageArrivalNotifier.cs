using UnityEngine;

public class CpuPackageArrivalNotifier : MonoBehaviour
{
    [SerializeField]
    private CpuPackagePickup packagePickup;

    public void NotifyArrival() 
    {
        packagePickup.MarkPackageArrival();
        //Debug.Log("La caixa ha arribat al final del recorregut");
    }
}