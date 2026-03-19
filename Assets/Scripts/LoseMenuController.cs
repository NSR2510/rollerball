using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseMenuController : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public string mainMenuSceneName = "MainMenu";
    public string gameSceneName = "Game";

    public void Show(int finalScore)
    {
        gameObject.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = $"Score: {finalScore}";
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}