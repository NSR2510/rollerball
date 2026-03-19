using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public string gameSceneName = "Game";

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        // Works in a built game. In the editor it won’t close the editor.
        Application.Quit();
        Debug.Log("QuitGame() called.");
    }
}