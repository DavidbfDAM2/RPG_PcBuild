using UnityEngine;

public class CameraScriptSSD : MonoBehaviour
{
    Transform targetPlayer;

    void LateUpdate()
    {
        // Si encara no té el Player assignat, el busca automàticament
        if (targetPlayer == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                targetPlayer = player.transform;
            }
            return;
        }

        // Segueix el Player tant en X com en Y, mantenint la Z de la càmera (-10)
        transform.position = new Vector3(targetPlayer.position.x, targetPlayer.position.y, transform.position.z);
    }
}

