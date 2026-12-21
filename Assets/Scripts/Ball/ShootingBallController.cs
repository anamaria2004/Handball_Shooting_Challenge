using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class ShootingBallController : MonoBehaviour
{
    private Rigidbody rb;
    private SphereCollider ballCollider;
    private Transform holdPoint;
    private Vector3 originalScale;

    public bool IsHeld { get; private set; }
    public bool IsShot { get; private set; }

    public Rigidbody Body => rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ballCollider = GetComponent<SphereCollider>();
        originalScale = transform.localScale;
    }

    private void LateUpdate()
    {
        if (!IsHeld || holdPoint == null)
            return;
        
        transform.position = holdPoint.position;
    }

    public void PickUp(Transform target)
    {
        if (IsHeld || IsShot || target == null)
            return;

        holdPoint = target;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.interpolation =
            RigidbodyInterpolation.None;

        rb.collisionDetectionMode =
            CollisionDetectionMode.Discrete;

        rb.isKinematic = true;
        rb.useGravity = false;

        ballCollider.enabled = false;

        transform.SetParent(holdPoint, false);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = originalScale;

        IsHeld = true;
        IsShot = false;
    }

    public void Drop()
    {
        if (!IsHeld)
            return;

        ReleaseBall();

        IsShot = false;
    }

    public void RotateHeldBall(float angle)
    {
        if (!IsHeld)
            return;

        transform.Rotate(
            Vector3.up,
            angle,
            Space.Self
        );
    }

    public void Launch(Vector3 velocity)
    {
        if (!IsHeld)
            return;

        ReleaseBall();

        rb.linearVelocity = velocity;

        IsShot = true;
    }

    private void ReleaseBall()
    {
        Vector3 releasePosition = transform.position;
        Quaternion releaseRotation = transform.rotation;

        transform.SetParent(null, true);

        rb.position = releasePosition;
        rb.rotation = releaseRotation;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        ballCollider.enabled = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        IsHeld = false;
        holdPoint = null;
    }

    public void ResetBall(Vector3 position)
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.SetParent(null, true);

        rb.isKinematic = true;
        ballCollider.enabled = false;

        transform.localScale = originalScale;

        rb.position = position;
        rb.rotation = Quaternion.identity;

        transform.position = position;
        transform.rotation = Quaternion.identity;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        ballCollider.enabled = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        IsHeld = false;
        IsShot = false;
        holdPoint = null;
    }
}