using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The buttons of the pause menu.</summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string titleScene = "MainMenu";
    [SerializeField] private string restartScene = "1 - Beach";

    public void Quit()
    {
        Application.Quit();
    }

    public void Restart()
    {
        GameProgress.Reset();
        Leave(restartScene);
    }

    public void GoToTitle()
    {
        Leave(titleScene);
    }

    private static void Leave(string scene)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }
}
