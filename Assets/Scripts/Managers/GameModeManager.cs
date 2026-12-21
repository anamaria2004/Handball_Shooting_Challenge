using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1000)]
public class GameModeManager : MonoBehaviour
{
    [Header("Challenge Managers")]
    public GameObject targetChallengeManager;
    public GameObject goalkeeperChallengeManager;

    [Header("Goalkeeper")]
    public GameObject aiKeeper;

    [Header("Target Challenge UI")]
    public GameObject bonusText;
    public GameObject targetLegend;

    [Header("Player")]
    public ShooterShootingController shootingController;

    [Header("Aiming Settings")]
    public float targetAimPlane = 20.25f;
    public float goalkeeperAimPlane = 20f;

    [Header("Editor Testing")]
    public bool overrideGameMode = false;

    public GameMode editorGameMode =
        GameMode.TargetChallenge;

    public GameMode CurrentMode
    {
        get;
        private set;
    }

    private void Awake()
    {
        if (targetChallengeManager == null ||
            goalkeeperChallengeManager == null ||
            aiKeeper == null ||
            shootingController == null)
        {
            Debug.LogError(
                "Assign all GameModeManager references."
            );

            enabled = false;
            return;
        }

        CurrentMode = GameSettings.SelectedMode;

#if UNITY_EDITOR
        if (overrideGameMode)
            CurrentMode = editorGameMode;
#endif

        ConfigureGameMode();
    }

    private void ConfigureGameMode()
    {
        bool isTargetMode =
            CurrentMode == GameMode.TargetChallenge;

        targetChallengeManager.SetActive(false);
        goalkeeperChallengeManager.SetActive(false);
        aiKeeper.SetActive(false);

        if (bonusText != null)
            bonusText.SetActive(isTargetMode);

        if (targetLegend != null)
            targetLegend.SetActive(isTargetMode);

        if (isTargetMode)
        {
            shootingController.goalPlaneZ =
                targetAimPlane;

            targetChallengeManager.SetActive(true);
        }
        else
        {
            shootingController.goalPlaneZ =
                goalkeeperAimPlane;

            goalkeeperChallengeManager.SetActive(true);
            aiKeeper.SetActive(true);
        }

        Debug.Log(
            "Game mode loaded: " + CurrentMode
        );
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }
}