using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
    

public class Collectable : MonoBehaviour
{
public TextMeshProUGUI fruitCount;
void Start() {
    int fleft = FindObjectOfType<FruitManager>().transform.GetChildCount();
    fruitCount.text = "Fruits Left :: " + fleft;
}
private void OnTriggerEnter2D(Collider2D collision) {
    if(collision.CompareTag("Player"))
    {
        
        GetComponent<SpriteRenderer>().enabled = false;
        gameObject.transform.GetChild(0).gameObject.SetActive(true);

        FindObjectOfType<FruitManager>().AllFruitsCollected();
        Destroy(gameObject, 0.5f);
        int fleft = FindObjectOfType<FruitManager>().transform.GetChildCount() - 1 ;
        fruitCount.text = "Fruits Left :: " + fleft;


    }

    
}
}
