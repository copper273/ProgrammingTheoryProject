using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(1); // use your exact Game scene name
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit(); // won't quit in the editor, only in build
    }
}
