using UnityEngine;
using TMPro;

public class ShooterBallInteraction : MonoBehaviour
{
    [Header("References")]
    public ShooterPlayerController playerController;
    public Camera playerCamera;
    public Transform ballHoldPoint;
    public Transform ballSpawnPoint;
    public ShootingBallController shootingBall;
    public TMP_Text interactionText;

    [Header("Interaction Settings")]
    public LayerMask ballLayer;
    public float pickupRange = 3f;
    public float rotationSpeed = 120f;

    [Header("Interaction State")]
    public bool interactionEnabled = true;

    public ShootingBallController HeldBall
    {
        get;
        private set;
    }

    public bool HasBall => HeldBall != null;

    private void Start()
    {
        UpdateInteractionText("");
    }

    private void Update()
    {
        if (!interactionEnabled ||
            playerController == null ||
            !playerController.CanControl)
        {
            UpdateInteractionText("");
            return;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetBall();
            return;
        }

        if (HasBall)
        {
            HandleHeldBall();
        }
        else
        {
            HandlePickup();
        }
    }

    private void HandlePickup()
    {
        ShootingBallController availableBall =
            FindBall();

        if (availableBall != null)
        {
            UpdateInteractionText(
                "F - PICK UP BALL"
            );

            if (Input.GetKeyDown(KeyCode.F))
            {
                availableBall.PickUp(ballHoldPoint);

                if (availableBall.IsHeld)
                    HeldBall = availableBall;
            }
        }
        else
        {
            UpdateInteractionText("");
        }
    }

    private void HandleHeldBall()
    {
        UpdateInteractionText(
            "F - DROP  |  G / H - ROTATE"
        );

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (HoldPositionIsClear())
            {
                HeldBall.Drop();
                HeldBall = null;
            }
            else
            {
                UpdateInteractionText(
                    "MOVE AWAY FROM THE OBSTACLE"
                );
            }

            return;
        }

        if (Input.GetKey(KeyCode.G))
        {
            HeldBall.RotateHeldBall(
                -rotationSpeed * Time.deltaTime
            );
        }

        if (Input.GetKey(KeyCode.H))
        {
            HeldBall.RotateHeldBall(
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private ShootingBallController FindBall()
    {
        if (playerCamera == null || shootingBall == null)
            return null;

        if (shootingBall.IsHeld || shootingBall.IsShot)
            return null;

        Vector3 origin = playerCamera.transform.position;

        Vector3 ballPosition =
            shootingBall.transform.position;

        Vector3 direction = ballPosition - origin;

        float distance = direction.magnitude;

        if (distance > pickupRange || distance < 0.001f)
            return null;

        float angle = Vector3.Angle(
            playerCamera.transform.forward,
            direction
        );

        if (angle > 20f)
            return null;

        if (Physics.SphereCast(
            origin,
            0.15f,
            direction.normalized,
            out RaycastHit hit,
            distance + 0.1f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            ShootingBallController detectedBall =
                hit.collider.GetComponentInParent
                    <ShootingBallController>();

            if (detectedBall == shootingBall)
                return detectedBall;
        }

        return null;
    }

    public bool HoldPositionIsClear()
    {
        if (!HasBall || ballHoldPoint == null)
            return false;

        Collider[] obstacles = Physics.OverlapSphere(
            ballHoldPoint.position,
            0.10f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider obstacle in obstacles)
        {
            if (obstacle.transform.IsChildOf(
                HeldBall.transform))
                continue;

            return false;
        }

        return true;
    }

    public void ShootHeldBall(Vector3 velocity)
    {
        if (!HasBall || !HoldPositionIsClear())
            return;

        HeldBall.Launch(velocity);
        HeldBall = null;

        UpdateInteractionText("");
    }

    public void ResetBall()
    {
        if (shootingBall == null ||
            ballSpawnPoint == null)
            return;

        shootingBall.ResetBall(
            ballSpawnPoint.position
        );

        HeldBall = null;

        UpdateInteractionText("BALL RESET");
    }

    private void UpdateInteractionText(string message)
    {
        if (interactionText != null)
            interactionText.text = message;
    }
}