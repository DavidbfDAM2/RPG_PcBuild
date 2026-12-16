using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPickup : MonoBehaviour
{

    bool activarpickups = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "RAM")
        {
            activarpickups = true;
        }

    }

    // Update is called once per frame
    void Update()
    {

       
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activarpickups)
        {
            if (other.CompareTag("Player"))
            {

                transform.SetParent(other.transform);
                transform.localPosition = new Vector3(0f, 1f, 0f);


            }
        }

    }


}
