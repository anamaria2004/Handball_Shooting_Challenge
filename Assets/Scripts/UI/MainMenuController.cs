using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject instructionsPanel;

    [Header("Scene Settings")]
    public string gameplayScene = "ShootingArena";

    private bool loadingScene;

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (instructionsPanel != null &&
                instructionsPanel.activeSelf)
            {
                CloseInstructions();
            }
        }
    }

    public void PlayTargetChallenge()
    {
        StartGame(GameMode.TargetChallenge);
    }

    public void PlayGoalkeeperChallenge()
    {
        StartGame(GameMode.GoalkeeperChallenge);
    }

    private void StartGame(GameMode selectedMode)
    {
        if (loadingScene)
            return;

        if (!Application.CanStreamedLevelBeLoaded(
            gameplayScene))
        {
            Debug.LogError(
                "Gameplay scene is not available: " +
                gameplayScene
            );

            return;
        }

        loadingScene = true;

        GameSettings.SelectedMode = selectedMode;

        Time.timeScale = 1f;

        SceneManager.LoadScene(gameplayScene);
    }

    public void OpenInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}