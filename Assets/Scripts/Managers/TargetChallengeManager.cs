using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TargetChallengeManager : MonoBehaviour
{
    [Header("References")]
    public ShooterShootingController shootingController;
    public ShooterBallInteraction ballInteraction;
    public ShooterPlayerController playerController;

    [Header("Challenge Settings")]
    public int maximumShots = 10;
    public int requiredScore = 500;
    public int bonusPoints = 25;
    public float shotTimeout = 3f;
    public float resetDelay = 1.2f;
    public float targetPlaneZ = 20.25f;

    [Header("UI References")]
    public TMP_Text scoreText;
    public TMP_Text shotsText;
    public TMP_Text accuracyText;
    public TMP_Text feedbackText;
    public TMP_Text bonusText;

    public int Score { get; private set; }
    public int Shots { get; private set; }
    public int Hits { get; private set; }

    public bool ShotInProgress { get; private set; }
    public bool ChallengeFinished { get; private set; }

    private float shotStartTime;
    private ShootingBallController activeBall;
    private ShootingTarget bonusTarget;

    private readonly List<ShootingTarget> targets =
        new List<ShootingTarget>();

    private Coroutine resetRoutine;
    private Transform targetsRoot;

    private void Start()
    {
        if (shootingController == null ||
            ballInteraction == null ||
            playerController == null)
        {
            Debug.LogError(
                "Assign TargetChallengeManager references."
            );

            enabled = false;
            return;
        }

        shootingController.ShotReleased += OnShotReleased;

        CreateTargets();
        RestartChallenge();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (ShotInProgress &&
            Time.time - shotStartTime >= shotTimeout)
        {
            ResolveMiss();
        }

        if (ChallengeFinished &&
            Input.GetKeyDown(KeyCode.N))
        {
            RestartChallenge();
        }
    }

    private void CreateTargets()
    {
        targetsRoot =
            new GameObject("GeneratedTargets").transform;

        targetsRoot.SetParent(transform, false);

        Color red = new Color32(239, 68, 68, 255);
        Color lime = new Color32(185, 219, 67, 255);
        Color cyan = new Color32(56, 189, 248, 255);

        CreateTarget(
            "TopLeft", -1.12f, 1.65f,
            0.38f, 100, red
        );

        CreateTarget(
            "TopRight", 1.12f, 1.65f,
            0.38f, 100, red
        );

        CreateTarget(
            "Centre", 0f, 1f,
            0.64f, 25, cyan
        );

        CreateTarget(
            "BottomLeft", -1.10f, 0.38f,
            0.50f, 50, lime
        );

        CreateTarget(
            "BottomRight", 1.10f, 0.38f,
            0.50f, 50, lime
        );
    }

    private void CreateTarget(
        string targetName,
        float x,
        float y,
        float diameter,
        int points,
        Color color)
    {
        GameObject target =
            GameObject.CreatePrimitive(
                PrimitiveType.Cylinder
            );

        target.name = targetName;

        target.transform.SetParent(
            targetsRoot, false
        );

        target.transform.position =
            new Vector3(x, y, targetPlaneZ);

        target.transform.rotation =
            Quaternion.Euler(90f, 0f, 0f);

        target.transform.localScale =
            new Vector3(
                diameter, 0.035f, diameter
            );

        Collider oldCollider =
            target.GetComponent<Collider>();

        oldCollider.enabled = false;
        Destroy(oldCollider);

        MeshCollider meshCollider =
            target.AddComponent<MeshCollider>();

        meshCollider.sharedMesh =
            target.GetComponent<MeshFilter>().sharedMesh;

        meshCollider.convex = true;

        ShootingTarget shootingTarget =
            target.AddComponent<ShootingTarget>();

        shootingTarget.Initialize(
            this, points, color
        );

        targets.Add(shootingTarget);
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

        activeBall = ball;
        shotStartTime = Time.time;
        ShotInProgress = true;

        shootingController.SetShootingEnabled(false);
        ballInteraction.interactionEnabled = false;

        SetFeedback("BALL IN FLIGHT", Color.white);

        UpdateUI();
    }

    public void RegisterTargetHit(
        ShootingTarget target,
        ShootingBallController ball)
    {
        if (!ShotInProgress ||
            ChallengeFinished ||
            ball != activeBall ||
            !ball.IsShot)
            return;

        int points = target.Points;

        bool bonus = target == bonusTarget;

        if (bonus)
            points += bonusPoints;

        Score += points;
        Hits++;

        target.Flash();

        SetFeedback(
            bonus
            ? "BONUS HIT! +" + points
            : "TARGET HIT! +" + points,

            new Color32(185, 219, 67, 255)
        );

        ResolveShot();
    }

    private void ResolveMiss()
    {
        if (!ShotInProgress)
            return;

        SetFeedback(
            "MISSED TARGET",
            new Color32(239, 68, 68, 255)
        );

        ResolveShot();
    }

    private void ResolveShot()
    {
        ShotInProgress = false;
        activeBall = null;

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

        SelectBonusTarget();

        ballInteraction.interactionEnabled = true;
        shootingController.SetShootingEnabled(true);

        SetFeedback(
            "GET READY FOR THE NEXT SHOT",
            Color.white
        );

        resetRoutine = null;

        UpdateUI();
    }

    private void SelectBonusTarget()
    {
        foreach (ShootingTarget target in targets)
            target.SetBonus(false);

        if (targets.Count == 0)
            return;

        bonusTarget =
            targets[Random.Range(0, targets.Count)];

        bonusTarget.SetBonus(true);

        if (bonusText != null)
        {
            bonusText.text =
                "BONUS TARGET: " +
                bonusTarget.gameObject.name.ToUpper()
                + "  +" + bonusPoints + " PTS";
        }
    }

    private void FinishChallenge()
    {
        ChallengeFinished = true;

        shootingController.SetShootingEnabled(false);
        ballInteraction.interactionEnabled = false;

        bool victory = Score >= requiredScore;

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

        Score = 0;
        Shots = 0;
        Hits = 0;

        ShotInProgress = false;
        ChallengeFinished = false;

        activeBall = null;

        playerController.ResetPlayer();
        ballInteraction.ResetBall();

        ballInteraction.interactionEnabled = true;
        shootingController.SetShootingEnabled(true);

        SelectBonusTarget();

        SetFeedback(
            "AIM FOR THE TARGETS",
            Color.white
        );

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text =
                "SCORE\n" + Score + " / " + requiredScore;
        }

        if (shotsText != null)
        {
            shotsText.text =
                "SHOTS\n" + Shots + " / " + maximumShots;
        }

        if (accuracyText != null)
        {
            int resolvedShots =
                Shots - (ShotInProgress ? 1 : 0);

            float accuracy = resolvedShots > 0
                ? (float)Hits / resolvedShots * 100f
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