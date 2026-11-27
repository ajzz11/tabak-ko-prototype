using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string gameplaySceneName = "Chapter1_Gameplay";
    [SerializeField] private string continueSaveKey = "HasSavedProgress";

    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameSubPanel;
    [SerializeField] private GameObject languageSubPanel;
    [SerializeField] private GameObject displaySubPanel;
    [SerializeField] private GameObject encyclopediaSubPanel;

    [Header("Optional Buttons")]
    [SerializeField] private Button continueButton;

    private void Start()
    {
        CloseAllPanels();

        if (continueButton != null)
        {
            continueButton.interactable = PlayerPrefs.GetInt(continueSaveKey, 0) == 1;
        }
    }

    public void ContinueGame()
    {
        if (PlayerPrefs.GetInt(continueSaveKey, 0) == 1)
        {
            LoadGameplayScene();
        }
    }

    public void PlayNewGame()
    {
        PlayerPrefs.SetInt(continueSaveKey, 1);
        PlayerPrefs.Save();
        LoadGameplayScene();
    }

    private void LoadGameplayScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSettings()
    {
        CloseAllPanels();
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        CloseAllPanels();
    }

    public void OpenGameSettings() => ShowSubPanel(gameSubPanel);
    public void OpenLanguageSettings() => ShowSubPanel(languageSubPanel);
    public void OpenDisplaySettings() => ShowSubPanel(displaySubPanel);
    public void OpenEncyclopediaSettings() => ShowSubPanel(encyclopediaSubPanel);

    private void ShowSubPanel(GameObject targetPanel)
    {
        if (settingsPanel != null && !settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(true);
        }

        if (gameSubPanel != null) gameSubPanel.SetActive(gameSubPanel == targetPanel);
        if (languageSubPanel != null) languageSubPanel.SetActive(languageSubPanel == targetPanel);
        if (displaySubPanel != null) displaySubPanel.SetActive(displaySubPanel == targetPanel);
        if (encyclopediaSubPanel != null) encyclopediaSubPanel.SetActive(encyclopediaSubPanel == targetPanel);
    }

    private void CloseAllPanels()
    {
        if (gameSubPanel != null) gameSubPanel.SetActive(false);
        if (languageSubPanel != null) languageSubPanel.SetActive(false);
        if (displaySubPanel != null) displaySubPanel.SetActive(false);
        if (encyclopediaSubPanel != null) encyclopediaSubPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}