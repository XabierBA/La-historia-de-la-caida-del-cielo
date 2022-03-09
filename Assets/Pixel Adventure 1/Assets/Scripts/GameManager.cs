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
    public TextMeshProUGUI timer;
    public float time;
    public bool stillPlaying = true;

    public void Update() {
        if(stillPlaying = true){
            time = time + 1 * Time.deltaTime;
            timer.text = time.ToString("f2") + "s";
        }
    }

    public void GameOver(){

        gameOverText.SetActive(true);
 
    }

    public void RestartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        time = 0;
        stillPlaying = true;
    }

    public void stopTimer(){
        stillPlaying = false;
    }

    public float getTime(){
        return time;
    }
}
