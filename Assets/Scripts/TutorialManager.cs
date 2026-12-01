
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial Pages")]
    public GameObject tutorialPanel;
    public GameObject pageIntroduction;
    public GameObject pageControls;

    [Header("Gameplay UI")]
    public GameObject gameplayHUD;

    private void Start()
    {
        tutorialPanel.SetActive(true);

        pageIntroduction.SetActive(true);
        pageControls.SetActive(false);

        gameplayHUD.SetActive(false);
    }

    public void NextPage()
    {
        pageIntroduction.SetActive(false);
        pageControls.SetActive(true);
    }

    public void PreviousPage()
    {
        pageControls.SetActive(false);
        pageIntroduction.SetActive(true);
    }

    public void StartMission()
    {
        tutorialPanel.SetActive(false);
        gameplayHUD.SetActive(true);
    }
}
