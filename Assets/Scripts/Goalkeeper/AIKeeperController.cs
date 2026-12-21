using UnityEngine;

public class AIKeeperController : MonoBehaviour
{
    [Header("References")]
    public ShooterShootingController shootingController;
    public GoalkeeperChallengeManager challengeManager;
    public AIKeeperPoseController poseController;
    public Transform player;

    [Header("Goal Position")]
    public float goalLineZ = 20f;
    public float goalCentreX = 0f;

    [Header("Advanced AI Settings")]
    public float reactionDelay = 0.10f;
    public float decisionAccuracy = 0.90f;
    public float saveMovementSpeed = 4f;
    public float minimumSaveDuration = 0.85f;

    [Header("Positioning Settings")]
    public float trackingSpeed = 2.5f;
    public float depthMovementSpeed = 2f;
    public float rotationSpeed = 180f;

    public float maximumTrackingX = 1f;
    public float maximumSaveX = 1.05f;

    [Header("Forward and Backward Movement")]
    public float closestToGoalZ = 19.45f;
    public float furthestFromGoalZ = 18.2f;

    public float nearPlayerDistance = 3f;
    public float farPlayerDistance = 10f;

    public float minimumPlayerSeparation = 1.2f;

    [Header("Defensive Zones")]
    public float highZoneHeight = 1.35f;
    public float lowZoneHeight = 0.65f;
    public float centreZoneWidth = 0.20f;

    [Header("Debug Information")]
    public Vector3 predictedImpact;
    public float predictedFlightTime;
    public float selectedTargetX;
    public float selectedTargetZ;
    public float selectedHorizontalPose;
    public float selectedVerticalPose;

    public bool waitingForReaction;
    public bool performingSave;

    private float reactionTime;
    private float saveEndTime;
    private float interceptionTime;

    private bool correctDecision;
    private bool shotPending;

    private void OnEnable()
    {
        if (shootingController != null)
        {
            shootingController.ShotReleased +=
                OnShotReleased;
        }
    }

    private void Start()
    {
        if (player == null &&
            shootingController != null)
        {
            player = shootingController.transform;
        }

        if (shootingController == null ||
            challengeManager == null ||
            poseController == null ||
            player == null)
        {
            Debug.LogError(
                "Assign all AI goalkeeper references."
            );

            enabled = false;
            return;
        }

        poseController.enableTestKeys = false;

        ResetKeeper();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (player == null)
            return;

        if (waitingForReaction)
        {
            if (Time.time >= reactionTime)
            {
                BeginDefensiveIntervention();
            }

            return;
        }

        if (performingSave)
        {
            UpdateDefensiveMovement();

            if (Time.time >= saveEndTime)
            {
                performingSave = false;
                shotPending = false;

                poseController.ResetPose();
            }

            return;
        }

        // Maintain position while the shot is unresolved.
        if (challengeManager.ShotInProgress)
            return;

        // Follow the player before the next shot.
        TrackPlayerPosition();
        FacePlayer();
    }

    private void TrackPlayerPosition()
    {
        Vector3 playerPosition = player.position;

        float distanceFromGoal = Mathf.Max(
            0.1f,
            goalLineZ - playerPosition.z
        );

        float depthFactor = Mathf.InverseLerp(
            nearPlayerDistance,
            farPlayerDistance,
            distanceFromGoal
        );

        // Player close: advance from the goal.
        // Player far: move closer to the goal line.
        float targetZ = Mathf.Lerp(
            furthestFromGoalZ,
            closestToGoalZ,
            depthFactor
        );

        // Avoid advancing directly into the shooter.
        targetZ = Mathf.Max(
            targetZ,
            playerPosition.z +
            minimumPlayerSeparation
        );

        targetZ = Mathf.Clamp(
            targetZ,
            furthestFromGoalZ,
            closestToGoalZ
        );

        // Follow the shooting angle.
        float keeperDepth =
            goalLineZ - targetZ;

        float angleFactor = Mathf.Clamp(
            keeperDepth / distanceFromGoal,
            0.15f,
            0.65f
        );

        float targetX =
            goalCentreX +
            (playerPosition.x - goalCentreX)
            * angleFactor;

        targetX = Mathf.Clamp(
            targetX,
            goalCentreX - maximumTrackingX,
            goalCentreX + maximumTrackingX
        );

        Vector3 position = transform.position;

        position.x = Mathf.MoveTowards(
            position.x,
            targetX,
            trackingSpeed * Time.deltaTime
        );

        position.z = Mathf.MoveTowards(
            position.z,
            targetZ,
            depthMovementSpeed * Time.deltaTime
        );

        transform.position = position;
    }

    private void FacePlayer()
    {
        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        // Do not turn around if the player
        // walks behind the goalkeeper.
        if (direction.z >= -0.05f ||
            direction.sqrMagnitude < 0.001f)
            return;

        float yaw =
            Mathf.Atan2(direction.x, direction.z)
            * Mathf.Rad2Deg;

        float yawOffset = Mathf.DeltaAngle(
            180f,
            yaw
        );

        // Limit body rotation towards the shooter.
        yawOffset = Mathf.Clamp(
            yawOffset,
            -55f,
            55f
        );

        Quaternion targetRotation =
            Quaternion.Euler(
                0f,
                180f + yawOffset,
                0f
            );

        transform.rotation =
            Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
    }

    private void OnShotReleased(
        ShootingBallController ball,
        Vector3 velocity)
    {
        waitingForReaction = false;
        performingSave = false;
        shotPending = false;

        if (velocity.z <= 0.01f)
            return;

        Vector3 origin = ball.Body.position;

        // Predict impact at the keeper's
        // current depth, not at a fixed Z.
        selectedTargetZ = transform.position.z;

        float distance =
            selectedTargetZ - origin.z;

        float flightTime =
            distance / velocity.z;

        if (flightTime <= 0f ||
            flightTime > 3f)
            return;

        predictedFlightTime = flightTime;

        predictedImpact =
            origin +
            velocity * flightTime +
            0.5f * Physics.gravity *
            flightTime * flightTime;

        correctDecision =
            Random.value <= decisionAccuracy;

        float desiredX = predictedImpact.x;

        if (!correctDecision)
        {
            float relativeX =
                desiredX - transform.position.x;

            if (Mathf.Abs(relativeX) < 0.15f)
            {
                desiredX =
                    transform.position.x +
                    (Random.value < 0.5f
                    ? -0.7f : 0.7f);
            }
            else
            {
                desiredX =
                    transform.position.x - relativeX;
            }
        }

        selectedTargetX = Mathf.Clamp(
            desiredX,
            goalCentreX - maximumSaveX,
            goalCentreX + maximumSaveX
        );

        reactionTime =
            Time.time + reactionDelay;

        interceptionTime =
            Time.time + flightTime;

        waitingForReaction = true;
        shotPending = true;
    }

    private void BeginDefensiveIntervention()
    {
        waitingForReaction = false;

        if (!shotPending)
            return;

        performingSave = true;

        // Choose the limb direction relative
        // to the keeper's current position.
        float worldHorizontal =
            predictedImpact.x -
            transform.position.x;

        if (!correctDecision)
        {
            worldHorizontal =
                selectedTargetX -
                transform.position.x;
        }

        Vector3 localDirection =
            transform.InverseTransformDirection(
                new Vector3(
                    worldHorizontal, 0f, 0f
                )
            );

        selectedHorizontalPose =
            Mathf.Abs(localDirection.x)
            < centreZoneWidth
                ? 0f
                : Mathf.Sign(localDirection.x);

        if (predictedImpact.y >= highZoneHeight)
        {
            selectedVerticalPose = 1f;
        }
        else if (
            predictedImpact.y <= lowZoneHeight)
        {
            selectedVerticalPose = -1f;
        }
        else
        {
            selectedVerticalPose = 0f;
        }

        // Preserve the defensive pose long enough
        // to make the intervention visible.
        float duration = Mathf.Max(
            minimumSaveDuration,
            interceptionTime - Time.time + 0.15f
        );

        poseController.saveDuration = duration;

        saveEndTime = Time.time + duration;

        // Exactly the same pose function
        // used by manual keys 1-9.
        poseController.PlaySave(
            selectedHorizontalPose,
            selectedVerticalPose
        );

        Debug.Log(
            "KEEPER SAVE POSE: X = " +
            selectedHorizontalPose +
            " | Y = " +
            selectedVerticalPose +
            " | Impact = " +
            predictedImpact.ToString("F2")
        );
    }

    private void UpdateDefensiveMovement()
    {
        // Stop chasing once the shot is resolved,
        // but preserve the defensive animation.
        if (!challengeManager.ShotInProgress)
            return;

        // Do not continue chasing a predicted
        // interception after the ball has passed.
        if (Time.time > interceptionTime + 0.15f)
            return;

        Vector3 position = transform.position;

        position.x = Mathf.MoveTowards(
            position.x,
            selectedTargetX,
            saveMovementSpeed * Time.deltaTime
        );

        position.z = selectedTargetZ;

        transform.position = position;
    }

    public void ResetKeeper()
    {
        waitingForReaction = false;
        performingSave = false;
        shotPending = false;

        transform.position = new Vector3(
            goalCentreX,
            0f,
            closestToGoalZ
        );

        transform.rotation =
            Quaternion.Euler(0f, 180f, 0f);

        if (poseController != null)
            poseController.ResetPose();
    }

    private void OnDisable()
    {
        if (shootingController != null)
        {
            shootingController.ShotReleased -=
                OnShotReleased;
        }

        waitingForReaction = false;
        performingSave = false;
        shotPending = false;

        if (poseController != null)
            poseController.ResetPose();
    }
}