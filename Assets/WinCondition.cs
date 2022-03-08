using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinCondition : MonoBehaviour{
    public GameObject WinText;
    public GameObject AllCollectedText;
    public GameObject NotAllCollectedText;
    public GameObject NoneCollected;
    private int fleft;
    public int fruits;

private void OnCollisionEnter2D(Collision2D collision2D) 
{
    int fleft = FindObjectOfType<FruitManager>().transform.GetChildCount();
    WinText.SetActive(true);

    if(fleft == 0){
        AllCollectedText.SetActive(true);
    }

    else if(fleft > fruits && fleft != 0){
        NotAllCollectedText.SetActive(true);
    }

    else if(fleft == fruits){
        NoneCollected.SetActive(true);
    }
}
}
