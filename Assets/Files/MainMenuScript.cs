using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuScript : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject playSubMenuPanel;
    public GameObject lessonsPanel;
    public GameObject practicePanel;
    public GameObject confirmationPopup; //popup window

    [Header("popup settigns")]
    public string sceneToLoadUponConfirm;

    private void Start()
    {
        ShowPanel(mainMenuPanel);// start with only main menu visible
    }

    public void OnPlayClicked()
    {
        ShowPanel(playSubMenuPanel);
    }

    public void OnOptionClicked()
    {
        Debug.Log("Add option panel");
        //ShowPanel(optionsPanel);
    }

    public void OnQuitClicked()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }

    //Play Sub Menu Buttons
    public void OnLessonsClicked()
    {
        ShowPanel(lessonsPanel);
    }

    public void OnPracticeClicked()
    {
        ShowPanel(practicePanel);
    }

    //--Lesson Buttons (triggers the popup)
    public void OnLesson1Clicked()
    {
        OpenConfirmationPopup("Lesson1Scene");
    }

    public void OnLesson2Clicked()
    {
        OpenConfirmationPopup("Lesson2Scene");
    }

    public void OnLesson3Clicked()
    {
        OpenConfirmationPopup("Lesson3Scene");
    }

    //Back buttons
    public void OnBackToMainClicked()
    {
        ShowPanel(mainMenuPanel);
    }

    public void OnBackToPlayClicked()
    {
        ShowPanel(playSubMenuPanel);
    }

    public void OnConfirmClicked()
    {
        if (!string.IsNullOrEmpty(sceneToLoadUponConfirm))
        {
            SceneManager.LoadScene(sceneToLoadUponConfirm);
        }
    }

    public void OnCancelClicked()
    {
        confirmationPopup.SetActive(false);
    }

    //Helpers
    void ShowPanel(GameObject panelToShow)
    {
        mainMenuPanel.SetActive(false);
        playSubMenuPanel.SetActive(false);
        lessonsPanel.SetActive(false);
        practicePanel.SetActive(false);

        if (confirmationPopup != null) confirmationPopup.SetActive(false);

        panelToShow.SetActive(true);
    }

    private void OpenConfirmationPopup(string sceneName)
    {
        sceneToLoadUponConfirm = sceneName;
        confirmationPopup.SetActive(true);
    }
}
