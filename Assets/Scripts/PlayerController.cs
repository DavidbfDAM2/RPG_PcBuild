using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour {

    //la velocitat del moviment del jugador
    public float moveSpeed;
    //l'animador de l'sprite del jugador
    public Animator playerAnimator;

    private Rigidbody2D playerRB;

    bool activarpickups = false;

    // Use this for initialization
    void Start () {

        if (SceneManager.GetActiveScene().name == "RAM")
        {
            activarpickups = true;
        }


        //assignem el rigidbody
        playerRB = this.GetComponent<Rigidbody2D>();

        //assignem l'animador, si no està assignat per paràmetre
        // ho deixem que es pugui canviar per paràmetre per si volem canviar 
        // l'animació per exemple...
        if ( playerAnimator == null )
            playerAnimator = this.GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activarpickups)
        {
            if (other.CompareTag("RAM_Pickup"))
            {

                Destroy(other.gameObject);

            }
        }
        
    }
    // Update is called once per frame
    void Update () {
        //podem la velocitat del rigidbody a on indica l'input
        playerRB.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxis("Vertical")) * moveSpeed;

        //li diem a l'Animator quins paràmetres té per que canviï l'animació a usar
        // l'animador té dos paràmetres i decideix quina animació usar depenent d'aquests.
        playerAnimator.SetFloat("moveX", playerRB.linearVelocity.x);
        playerAnimator.SetFloat("moveY", playerRB.linearVelocity.y);

        //si estem quiets, AxisRaw és un enter i llavors li passem a l'animador
        // el darrer moviment, per saber cap on hem de quedar encarats.
        if (Input.GetAxisRaw("Horizontal") == 1 || Input.GetAxisRaw("Horizontal") == -1 
            || Input.GetAxisRaw("Vertical") == 1 || Input.GetAxisRaw("Vertical") == -1) {
            playerAnimator.SetFloat("lastMoveX", Input.GetAxisRaw("Horizontal"));
            playerAnimator.SetFloat("lastMoveY", Input.GetAxisRaw("Vertical"));
        }

        //clamp player inside bounds: que no surti!
        // la funció clamp precisament retalla, si cal, un valor entre dos altres valors
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, GameManager.instance.bottomLeftLimit.x, GameManager.instance.topRightLimit.x),
            Mathf.Clamp(transform.position.y, GameManager.instance.bottomLeftLimit.y, GameManager.instance.topRightLimit.y),
            transform.position.z);

       

    }


    

    

    

}
