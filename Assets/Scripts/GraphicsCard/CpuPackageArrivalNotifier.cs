using UnityEngine;

public class CpuPackageArrivalNotifier : MonoBehaviour
{
    [SerializeField]
    private CpuPackagePickup packagePickup;

    public void NotifyArrival() // cridat per un 'Animation Event' al final del trajecte de la caixa
    {
        packagePickup.MarkPackageArrival();
        //Debug.Log("La caixa ha arribat al final del recorregut");
    }
}