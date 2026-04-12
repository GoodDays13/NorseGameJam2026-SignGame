using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    void PlayGame()
    {
        SceneManager.LoadScene("Level", LoadSceneMode.Single);
    }
    void QuitGame()
    {
        Application.Quit();
        Debug.Log("game quit");
    }
}
