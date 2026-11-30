using UnityEngine;

public class ScreenPackageDepartureNotifier : MonoBehaviour
{
    [SerializeField]
    private RoomController roomController;
   
    public void NotifyDepartureCompleted()
    {
        roomController.OnOrderReachedScreen();        
    }
}
