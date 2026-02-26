using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button play;
    
    public void Play()
    {
        SceneManager.LoadScene("GameScene");
        Time.timeScale = 1;
    }
}
