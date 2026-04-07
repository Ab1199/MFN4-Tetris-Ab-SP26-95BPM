using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private bool isPaused = false;
    public GameObject pauseMenuUI;
    Board theBoard;
    
    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        theBoard = FindObjectOfType<Board>();
    }

    private void Start()
    {
        WwiseMusicManager.instance.StartTheMusic();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // Press Escape to toggle pause
        {
            TogglePause();
        }

        if (isPaused && Input.GetKeyDown(KeyCode.Return))
        {
            theBoard.GameOver();
            ReStart();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;  // Pause the game
            WwiseMusicManager.instance.PauseTheMusic();
            pauseMenuUI.SetActive(true);

            
        }
        else
        {
            Time.timeScale = 1f;  // Resume the game
            WwiseMusicManager.instance.UnPauseTheMusic();
            pauseMenuUI.SetActive(false);
        }
    }


    public void ReStart()
    {

        if (isPaused) { TogglePause(); }
        //ScoreKeeper.instance.ResetScore();
        SceneManager.LoadScene("Load");
        WwiseMusicManager.instance.StopTheMusic();
    }

}

