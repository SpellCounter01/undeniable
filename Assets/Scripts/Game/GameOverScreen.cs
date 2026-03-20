using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public void Setup()
    {
        gameObject.SetActive(true);
    }

    public void ResartButton()
    {

        SceneManager.LoadScene("SampleScene");

    }
    
    public void QuitButton()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
