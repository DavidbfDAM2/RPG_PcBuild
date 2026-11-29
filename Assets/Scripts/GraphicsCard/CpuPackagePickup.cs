using UnityEngine;

public class CpuPackagePickup : MonoBehaviour
{
    [SerializeField]
    private GameObject packageObject;

    [SerializeField]
    private RoomController roomController;
              
    public void MarkPackageArrival()
    {
        roomController.OnOrderArrived();
    }
    public void CollectPackage() 
    {
        packageObject.SetActive(false);                         // desactivem la caixa en recollir-la
        roomController.OnOrderCollected();
    }
}