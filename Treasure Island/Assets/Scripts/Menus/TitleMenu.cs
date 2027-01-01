using UnityEngine;

/// <summary>The buttons of the main menu scene. Needs a LevelManager in the scene.</summary>
public class TitleMenu : MonoBehaviour
{
    [Tooltip("The scene that starts a new game.")]
    [SerializeField] private string firstScene = "0 - Start";

    public void Play()
    {
        GameProgress.Reset();
        LevelManager.Instance.LoadScene(firstScene, "Fade");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
