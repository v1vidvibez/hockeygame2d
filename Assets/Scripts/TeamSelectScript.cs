using UnityEngine;
using UnityEngine.SceneManagement;

public class TeamSelectScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

        public void Button_RedButton()
    {
        Debug.Log("red button pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }

    public void Button_BlueButton()
    {
        Debug.Log("blue button Pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }

    public void Button_YellowButton()
    {
        Debug.Log("yellow button Pressed");

        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }

}
