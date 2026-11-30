using System;
using TMPro;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    [SerializeField]
    private TMP_Text actionLabel;

    
    public void Show(string message) // actualitza el missatge perque aparegui amb el text de la zona correcta
    {
        actionLabel.text = message;
        gameObject.SetActive(true);
    }
    public void Hide() 
    {
        gameObject.SetActive(false);
    }    
}