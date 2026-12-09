using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerSSD : MonoBehaviour
{

    //la velocitat del moviment del jugador
    public float moveSpeed;
    //l'animador de l'sprite del jugador
    public Animator playerAnimator;

    private Rigidbody2D playerRB;

    // Use this for initialization
    void Start()
    {

        //assignem el rigidbody
        playerRB = this.GetComponent<Rigidbody2D>();

        //assignem l'animador, si no està assignat per paràmetre
        // ho deixem que es pugui canviar per paràmetre per si volem canviar 
        // l'animació per exemple...
        if (playerAnimator == null)
            playerAnimator = this.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //podem la velocitat del rigidbody a on indica l'input
        playerRB.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxis("Vertical")) * moveSpeed;

        //li diem a l'Animator quins paràmetres té per que canviï l'animació a usar
        // l'animador té dos paràmetres i decideix quina animació usar depenent d'aquests.
        playerAnimator.SetFloat("moveX", playerRB.linearVelocity.x);
        playerAnimator.SetFloat("moveY", playerRB.linearVelocity.y);

        //si estem quiets, AxisRaw és un enter i llavors li passem a l'animador
        // el darrer moviment, per saber cap on hem de quedar encarats.
        if (Input.GetAxisRaw("Horizontal") == 1 || Input.GetAxisRaw("Horizontal") == -1
            || Input.GetAxisRaw("Vertical") == 1 || Input.GetAxisRaw("Vertical") == -1)
        {
            playerAnimator.SetFloat("lastMoveX", Input.GetAxisRaw("Horizontal"));
            playerAnimator.SetFloat("lastMoveY", Input.GetAxisRaw("Vertical"));
        }
    }
}
