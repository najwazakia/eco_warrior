
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject menuContainer;
    public GameObject gameTitle;

    [Header("Settings")]
    public GameObject settingsPanel;

    public void OpenSettings()
    {
        menuContainer.SetActive(false);
        gameTitle.SetActive(false);

        settingsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);

        menuContainer.SetActive(true);
        gameTitle.SetActive(true);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Level01");
    }
}