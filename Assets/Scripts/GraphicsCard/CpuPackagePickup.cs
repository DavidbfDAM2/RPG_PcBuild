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
    public void CollectPackage() // lesdeveniment de la zona recull la caixa i el gestor 'roomController' decideix quina estació toca despres
    {
        packageObject.SetActive(false);      // desactivem la caixa en recollir-la
        roomController.OnOrderCollected();
    }
}