using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameHUDManager : MonoBehaviour
{
    public static GameHUDManager instance;
    
    public TextMeshProUGUI scoreText;
    public Button tryAgain;
    public Button mainMenu;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else if (instance == null)
        {
            instance = this;
        }
    }

    public void Score()
    {
        scoreText.text += GameManager.instance.score;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        AudioManager.instance.gameObject.GetComponent<AudioSource>().UnPause();
    }

    public void TryAgain()
    {
        SceneManager.LoadScene("GameScene");
        Time.timeScale = 1;
        AudioManager.instance.gameObject.GetComponent<AudioSource>().UnPause();
        GameManager.instance.score = 0;
    } 
}