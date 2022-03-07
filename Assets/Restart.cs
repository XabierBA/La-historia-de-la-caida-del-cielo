using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Restart : MonoBehaviour
{
    public Button button;
    public GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(onRestart);
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager> ();
        
    }

    // Update is called once per frame
    void onRestart()
    {
        gameManager.RestartGame();
        
    }
}
