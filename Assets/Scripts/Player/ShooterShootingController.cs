using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShooterShootingController : MonoBehaviour
{
    [Header("References")]
    public ShooterPlayerController playerController;
    public ShooterBallInteraction ballInteraction;
    public Camera playerCamera;

    [Header("Shooting Settings")]
    public float minimumSpeed = 5f;
    public float maximumSpeed = 25f;
    public float chargeDuration = 1.5f;

    [Header("Aiming Settings")]
    public bool compensateGravity = true;
    public float aimDistance = 30f;
    public float goalPlaneZ = 20f;
    public float maximumAimError = 2f;

    [Header("Power UI")]
    public Slider powerSlider;
    public Image powerFill;
    public TMP_Text powerValue;
    public TMP_Text shotStatusText;

    [Header("Shooting State")]
    public bool shootingEnabled = true;

    public bool IsCharging { get; private set; }
    public float CurrentPower { get; private set; }
    public float LastShotSpeed { get; private set; }

    public event Action<ShootingBallController, Vector3>
        ShotReleased;

    private bool cursorWasLocked;

    private void Start()
    {
        cursorWasLocked =
            Cursor.lockState == CursorLockMode.Locked;

        UpdatePowerUI();
    }

    private void LateUpdate()
    {
        bool canControl =
            playerController != null &&
            playerController.CanControl;

        bool wasLocked = cursorWasLocked;

        cursorWasLocked =
            Cursor.lockState == CursorLockMode.Locked;

        if (!shootingEnabled ||
            !canControl ||
            ballInteraction == null ||
            !ballInteraction.HasBall)
        {
            CancelShot();
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            CancelShot();
            return;
        }

        if (Input.GetMouseButtonDown(0) && wasLocked)
        {
            IsCharging = true;
            CurrentPower = 0f;
        }

        if (IsCharging &&
            Input.GetMouseButton(0))
        {
            CurrentPower += Time.deltaTime /
                Mathf.Max(0.01f, chargeDuration);

            CurrentPower =
                Mathf.Clamp01(CurrentPower);
        }

        if (IsCharging &&
            Input.GetMouseButtonUp(0))
        {
            ReleaseShot();
        }

        UpdatePowerUI();
    }

    private void ReleaseShot()
    {
        if (!ballInteraction.HasBall ||
            playerCamera == null ||
            !ballInteraction.HoldPositionIsClear())
        {
            CancelShot();
            return;
        }

        if (ballInteraction.ballHoldPoint.position.z >= 19.5f)
        {
            CancelShot();
            return;
        }

        ShootingBallController ball =
            ballInteraction.HeldBall;

        // Ensure the ball is at its latest hold position.
        Transform holdPoint =
            ballInteraction.ballHoldPoint;

        ball.transform.position =
            holdPoint.position;

        float speed = Mathf.Lerp(
            minimumSpeed,
            maximumSpeed,
            CurrentPower
        );

        Vector3 target = GetAimTarget();

        Vector3 direction =
            (target - holdPoint.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction =
                playerCamera.transform.forward;
        }

        Vector3 velocity = direction * speed;

        if (compensateGravity)
        {
            Vector3 ballisticVelocity;

            if (TryCalculateBallisticVelocity(
                holdPoint.position,
                target,
                speed,
                out ballisticVelocity))
            {
                velocity = ballisticVelocity;
            }
        }

        // Maximum power introduces a small aiming error.
        float error = Mathf.InverseLerp(
            0.85f, 1f, CurrentPower
        ) * maximumAimError;

        if (error > 0f)
        {
            Vector2 spread =
                UnityEngine.Random.insideUnitCircle
                * error;

            velocity =
                Quaternion.AngleAxis(
                    spread.x,
                    playerCamera.transform.up
                ) *
                Quaternion.AngleAxis(
                    spread.y,
                    playerCamera.transform.right
                ) * velocity;
        }

        ballInteraction.ShootHeldBall(velocity);

        if (ball.IsShot)
        {
            LastShotSpeed = velocity.magnitude;

            ShotReleased?.Invoke(ball, velocity);

            Debug.Log(
                "Shot released: " +
                LastShotSpeed.ToString("F1") +
                " m/s"
            );
        }

        IsCharging = false;
        CurrentPower = 0f;

        UpdatePowerUI();
    }

    private Vector3 GetAimTarget()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        float distance = aimDistance;

        // Use the goal plane as the aiming reference
        // when looking towards the target goal.
        if (ray.direction.z > 0.001f)
        {
            float planeDistance =
                (goalPlaneZ - ray.origin.z) /
                ray.direction.z;

            if (planeDistance > 0f &&
                planeDistance < distance)
            {
                distance = planeDistance;
            }
        }

        // Detect obstacles or surfaces before the goal.
        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return ray.GetPoint(distance);
    }

    private bool TryCalculateBallisticVelocity(
        Vector3 origin,
        Vector3 target,
        float speed,
        out Vector3 velocity)
    {
        velocity = Vector3.zero;

        Vector3 displacement = target - origin;

        Vector3 horizontal = new Vector3(
            displacement.x,
            0f,
            displacement.z
        );

        float distance = horizontal.magnitude;
        float height = displacement.y;
        float gravity = Mathf.Abs(Physics.gravity.y);

        if (distance < 0.01f ||
            gravity < 0.01f ||
            speed < 0.01f)
        {
            return false;
        }

        float speedSquared = speed * speed;

        float discriminant =
            speedSquared * speedSquared -
            gravity *
            (gravity * distance * distance +
            2f * height * speedSquared);

        // Negative means the target cannot be reached
        // at the selected launch speed.
        if (discriminant < 0f)
            return false;

        // Select the lower ballistic trajectory.
        float angle = Mathf.Atan(
            (speedSquared -
            Mathf.Sqrt(discriminant)) /
            (gravity * distance)
        );

        velocity =
            horizontal.normalized *
            (speed * Mathf.Cos(angle)) +
            Vector3.up *
            (speed * Mathf.Sin(angle));

        return true;
    }

    public void CancelShot()
    {
        IsCharging = false;
        CurrentPower = 0f;

        UpdatePowerUI();
    }

    public void SetShootingEnabled(bool value)
    {
        shootingEnabled = value;

        if (!value)
            CancelShot();
    }

    private void UpdatePowerUI()
    {
        if (powerSlider != null)
            powerSlider.value = CurrentPower;

        if (powerValue != null)
        {
            powerValue.text =
                Mathf.RoundToInt(CurrentPower * 100f)
                + "%";
        }

        Color currentColor =
            new Color32(56, 189, 248, 255);

        if (CurrentPower > 0.85f)
            currentColor =
                new Color32(239, 68, 68, 255);

        else if (CurrentPower >= 0.55f)
            currentColor =
                new Color32(185, 219, 67, 255);

        if (powerFill != null)
            powerFill.color = currentColor;

        if (powerValue != null)
            powerValue.color = currentColor;

        if (shotStatusText == null)
            return;

        if (!shootingEnabled)
        {
            shotStatusText.text = "";
        }
        else if (ballInteraction == null ||
                 !ballInteraction.HasBall)
        {
            shotStatusText.text =
                "PICK UP THE BALL TO SHOOT";
        }
        else if (IsCharging)
        {
            shotStatusText.text =
                CurrentPower >= 0.55f &&
                CurrentPower <= 0.85f
                ? "OPTIMAL POWER - RELEASE"
                : "RELEASE TO SHOOT";
        }
        else
        {
            shotStatusText.text =
                "HOLD LEFT CLICK TO CHARGE";
        }
    }

    private void OnDisable()
    {
        CancelShot();
    }
}