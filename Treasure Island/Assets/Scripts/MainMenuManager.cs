using UnityEngine;

/// <summary>Opens and closes the pause menu with Esc, and stops time while it is open.</summary>
public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenu;

    public void ActivateOrDeactivate()
    {
        mainMenu.SetActive(!mainMenu.activeSelf);
        Time.timeScale = mainMenu.activeSelf ? 0 : 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ActivateOrDeactivate();
        }
    }
}
