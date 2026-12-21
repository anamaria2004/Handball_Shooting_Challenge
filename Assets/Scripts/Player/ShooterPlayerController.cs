using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ShooterPlayerController : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public Transform ballHoldPoint;

    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6.5f;
    public float gravity = -9.81f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 2.5f;
    public float maximumLookAngle = 85f;

    [Header("Spawn Settings")]
    public Vector3 spawnPosition =
        new Vector3(0f, 0f, 12.5f);

    [Header("Player State")]
    public bool controlsEnabled = true;

    private CharacterController controller;
    private float cameraPitch;
    private float verticalVelocity;

    public bool CanControl
    {
        get
        {
            return controlsEnabled &&
                Cursor.lockState == CursorLockMode.Locked
                && Time.timeScale > 0f;
        }
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
        {
            Debug.LogError(
                "Assign Player Camera in the Inspector."
            );

            enabled = false;
        }
    }

    private void Start()
    {
        LockCursor();
    }

    private void Update()
    {
        if (!controlsEnabled || Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
            return;
        }

        if (Input.GetMouseButtonDown(0) &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
            return;
        }

        if (!CanControl)
            return;

        HandleMouseLook();
        HandleMovement();

        if (Input.GetKeyDown(KeyCode.T))
        {
            ResetPlayer();
        }
    }

    private void HandleMouseLook()
    {
        float mouseX =
            Input.GetAxis("Mouse X") *
            mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") *
            mouseSensitivity;

        transform.Rotate(
            Vector3.up * mouseX,
            Space.World
        );

        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -maximumLookAngle,
            maximumLookAngle
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float horizontal =
            Input.GetAxisRaw("Horizontal");

        float vertical =
            Input.GetAxisRaw("Vertical");

        Vector3 direction =
            transform.right * horizontal +
            transform.forward * vertical;

        direction =
            Vector3.ClampMagnitude(direction, 1f);

        float currentSpeed =
            Input.GetKey(KeyCode.LeftShift)
            ? sprintSpeed
            : walkSpeed;

        if (controller.isGrounded &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = direction * currentSpeed;

        movement.y = verticalVelocity;

        controller.Move(
            movement * Time.deltaTime
        );
    }

    public void ResetPlayer()
    {
        controller.enabled = false;

        transform.position = spawnPosition;
        transform.rotation = Quaternion.identity;

        cameraPitch = 0f;
        verticalVelocity = 0f;

        playerCamera.localRotation =
            Quaternion.identity;

        controller.enabled = true;
    }

    public void SetControlsEnabled(bool value)
    {
        controlsEnabled = value;

        if (value)
            LockCursor();
        else
            UnlockCursor();
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDisable()
    {
        UnlockCursor();
    }
}