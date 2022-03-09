using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WinCondition : MonoBehaviour{
    public GameObject WinText;
    private int fleft;
    public int fruits;
    public GameManager gameManager;
    public TextMeshProUGUI FinalTime;
    public TextMeshProUGUI FruitCount;

private void OnCollisionEnter2D(Collision2D collision2D) 
{
    int fleft = fruits - FindObjectOfType<FruitManager>().transform.GetChildCount();
    

    gameManager.stopTimer();
    float time = gameManager.getTime();
    FinalTime.text ="Has tardado = " + time.ToString("f2") + " s";
    FruitCount.text="Has recolectado = "+fleft.ToString()+" frutas de "+fruits.ToString();
    
    WinText.SetActive(true);
    

}
}
