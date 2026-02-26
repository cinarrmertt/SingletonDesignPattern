using System;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public GameObject UIPanel;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Time.timeScale = 0;
            UIPanel.SetActive(true);
            AudioManager.instance.gameObject.GetComponent<AudioSource>().Pause();
            GameHUDManager.instance.Score();
        }
    }
}
