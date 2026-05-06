using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("=== PANELS ===")]
    public GameObject menuPanel;
    public GameObject profilPanel;
    public GameObject settingsPanel;
    public GameObject scorePanel;
    public GameObject missionPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("MenuMaps");
    }

    public void OpenMissions()
    {
        menuPanel.SetActive(false);
        missionPanel.SetActive(true);
        missionPanel.transform.SetAsLastSibling();
    }

    public void OpenScores()
    {
        menuPanel.SetActive(false);
        scorePanel.SetActive(true);
        scorePanel.transform.SetAsLastSibling();
    }

    public void OpenShop()
    {
        SceneManager.LoadScene("ShopScene");
    }

    public void OpenSettings()
    {
        menuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenProfil()
    {
        menuPanel.SetActive(false);
        profilPanel.SetActive(true);
        profilPanel.transform.SetAsLastSibling();
    }

    public void CloseProfil()
    {
        profilPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void Logout()
    {
        SceneManager.LoadScene("LoginScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}