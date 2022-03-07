using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public GameObject mainCharacter;
    public GameObject fruitManager;
    public GameObject gameOverText;
    public TextMeshProUGUI fruitsLeft;

    public void GameOver(){

        gameOverText.SetActive(true);
        
    }

    public void RestartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
