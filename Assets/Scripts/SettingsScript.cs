using UnityEngine;

public class SettingsScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Button_BackButton()
    {
        Debug.Log("Back button pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
