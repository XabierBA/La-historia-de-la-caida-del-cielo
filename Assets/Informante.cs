using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Informante : MonoBehaviour
{
    public GameObject InformativeText;
private void OnCollisionEnter2D(Collision2D collision) {
    if(collision.transform.CompareTag("Player"))
    {
        InformativeText.SetActive(true);   
    }
    
}
private void OnCollisionExit2D(Collision2D collision) {
    if(collision.transform.CompareTag("Player"))
    {
        InformativeText.SetActive(false);  
    } 
}
}
