using System.Collections;
using UnityEngine;
using TMPro;

public class GoalkeeperChallengeManager : MonoBehaviour
{
    [Header("References")]
    public ShooterShootingController shootingController;
    public ShooterBallInteraction ballInteraction;
    public ShooterPlayerController playerController;

    [Header("Challenge Settings")]
    public int maximumShots = 10;
    public int requiredGoals = 7;
    public float shotTimeout = 3f;
    public float resetDelay = 1.2f;

    [Header("Goal Dimensions")]
    public float goalLineZ = 20f;
    public float goalWidth = 3f;
    public float goalHeight = 2f;
    public float ballRadius = 0.095f;

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text shotsText;
    public TMP_Text accuracyText;
    public TMP_Text feedbackText;

    public int Goals { get; private set; }
    public int Shots { get; private set; }
    public int Saves { get; private set; }
    public int Misses { get; private set; }

    public bool ShotInProgress { get; private set; }
    public bool ChallengeFinished { get; private set; }

    public ShootingBallController ActiveBall
    {
        get;
        private set;
    }

    private Vector3 previousBallPosition;
    private float shotStartTime;
    private bool touchedGoalkeeper;
    private Coroutine resetRoutine;

    private void Start()
    {
        if (shootingController == null ||
            ballInteraction == null ||
            playerController == null)
        {
            Debug.LogError(
                "Assign GoalkeeperChallengeManager references."
            );

            enabled = false;
            return;
        }

        shootingController.ShotReleased +=
            OnShotReleased;

        RestartChallenge();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (ChallengeFinished &&
            Input.GetKeyDown(KeyCode.N))
        {
            RestartChallenge();
        }
    }

    private void FixedUpdate()
    {
        if (!ShotInProgress || ActiveBall == null)
            return;

        Vector3 currentPosition =
            ActiveBall.Body.position;

        float scoringPlane =
            goalLineZ + ballRadius;

        // Detect forward crossing of the goal plane.
        if (previousBallPosition.z < scoringPlane &&
            currentPosition.z >= scoringPlane)
        {
            float fraction = Mathf.InverseLerp(
                previousBallPosition.z,
                currentPosition.z,
                scoringPlane
            );

            Vector3 crossingPosition =
                Vector3.Lerp(
                    previousBallPosition,
                    currentPosition,
                    fraction
                );

            bool insideWidth =
                Mathf.Abs(crossingPosition.x)
                <= goalWidth * 0.5f - ballRadius;

            bool insideHeight =
                crossingPosition.y >= ballRadius &&
                crossingPosition.y <=
                    goalHeight - ballRadius;

            if (insideWidth && insideHeight)
            {
                RegisterGoal();
                return;
            }

            // Ball crossed the end line outside
            // the permitted goal opening.
            ResolveUnsuccessfulShot();
            return;
        }

        previousBallPosition = currentPosition;

        if (Time.time - shotStartTime >= shotTimeout)
        {
            ResolveUnsuccessfulShot();
        }
    }

    private void OnShotReleased(
        ShootingBallController ball,
        Vector3 velocity)
    {
        if (ChallengeFinished ||
            ShotInProgress ||
            resetRoutine != null)
            return;

        Shots++;

        ActiveBall = ball;
        previousBallPosition = ball.Body.position;

        shotStartTime = Time.time;
        touchedGoalkeeper = false;

        ShotInProgress = true;

        shootingController.SetShootingEnabled(false);
        ballInteraction.interactionEnabled = false;

        SetFeedback(
            "BALL IN FLIGHT",
            Color.white
        );

        UpdateUI();
    }

    public void RegisterGoalkeeperContact(
        ShootingBallController ball)
    {
        if (!ShotInProgress ||
            ball != ActiveBall)
            return;

        touchedGoalkeeper = true;
    }

    private void RegisterGoal()
    {
        if (!ShotInProgress)
            return;

        Goals++;

        SetFeedback(
            "GOAL!",
            new Color32(185, 219, 67, 255)
        );

        ResolveShot();
    }

    private void ResolveUnsuccessfulShot()
    {
        if (!ShotInProgress)
            return;

        if (touchedGoalkeeper)
        {
            Saves++;

            SetFeedback(
                "GOALKEEPER SAVE!",
                new Color32(56, 189, 248, 255)
            );
        }
        else
        {
            Misses++;

            SetFeedback(
                "MISSED SHOT",
                new Color32(239, 68, 68, 255)
            );
        }

        ResolveShot();
    }

    private void ResolveShot()
    {
        ShotInProgress = false;
        ActiveBall = null;

        UpdateUI();

        resetRoutine =
            StartCoroutine(PrepareNextShot());
    }

    private IEnumerator PrepareNextShot()
    {
        yield return new WaitForSeconds(resetDelay);

        if (Shots >= maximumShots)
        {
            FinishChallenge();

            resetRoutine = null;
            yield break;
        }

        ballInteraction.ResetBall();

        ballInteraction.interactionEnabled = true;
        shootingController.SetShootingEnabled(true);

        SetFeedback(
            "GET READY FOR THE NEXT SHOT",
            Color.white
        );

        resetRoutine = null;

        UpdateUI();
    }

    private void FinishChallenge()
    {
        ChallengeFinished = true;

        shootingController.SetShootingEnabled(false);
        ballInteraction.interactionEnabled = false;

        bool victory = Goals >= requiredGoals;

        SetFeedback(
            victory
            ? "CHALLENGE COMPLETE!\nPRESS N TO RESTART"
            : "CHALLENGE FAILED\nPRESS N TO RETRY",

            victory
            ? new Color32(185, 219, 67, 255)
            : new Color32(239, 68, 68, 255)
        );

        UpdateUI();
    }

    public void RestartChallenge()
    {
        if (resetRoutine != null)
        {
            StopCoroutine(resetRoutine);
            resetRoutine = null;
        }

        Goals = 0;
        Shots = 0;
        Saves = 0;
        Misses = 0;

        ActiveBall = null;

        ShotInProgress = false;
        ChallengeFinished = false;
        touchedGoalkeeper = false;

        playerController.ResetPlayer();
        ballInteraction.ResetBall();

        ballInteraction.interactionEnabled = true;
        shootingController.SetShootingEnabled(true);

        SetFeedback(
            "SCORE " + requiredGoals +
            " GOALS TO WIN",
            Color.white
        );

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text =
                "GOALS\n" + Goals +
                " / " + requiredGoals;
        }

        if (shotsText != null)
        {
            shotsText.text =
                "SHOTS\n" + Shots +
                " / " + maximumShots;
        }

        if (accuracyText != null)
        {
            int resolvedShots =
                Goals + Saves + Misses;

            float accuracy = resolvedShots > 0
                ? (float)Goals / resolvedShots * 100f
                : 0f;

            accuracyText.text =
                "ACCURACY\n" +
                Mathf.RoundToInt(accuracy) + "%";
        }
    }

    private void SetFeedback(
        string message,
        Color color)
    {
        if (feedbackText == null)
            return;

        feedbackText.text = message;
        feedbackText.color = color;
    }

    private void OnDestroy()
    {
        if (shootingController != null)
        {
            shootingController.ShotReleased -=
                OnShotReleased;
        }
    }
}