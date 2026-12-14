using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TextureGameController : MonoBehaviour
{
    [SerializeField]
    TextureProgress textureProgress;

    private void OnMouseDown()
    {
        GetComponent<SpriteRenderer>().enabled = true;  // Mostra el fragment pintat
        GetComponent<Collider2D>().enabled = false;     // Desactiva el collider

        textureProgress.RegisterPaintedFragments();     // Crida el comptador compartit de fragments
        //Debug.Log($"Has fet clic");
    }
}
