using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Button_PlayButton()
    {
        Debug.Log("Play button pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }

    public void Button_QuitButton()
    {
        Debug.Log("Quit button pressed");

        Application.Quit();
    }

    public void Button_SettingsButton()
    {
        Debug.Log("Settings button pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

}
