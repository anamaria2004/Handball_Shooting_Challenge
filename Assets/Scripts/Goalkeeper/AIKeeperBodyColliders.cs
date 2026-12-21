using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(200)]
public class AIKeeperBodyColliders : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public GoalkeeperChallengeManager challengeManager;

    [Header("Collider Settings")]
    public float radiusMultiplier = 1f;

    private class BodyPart
    {
        public Transform start;
        public Transform end;

        public Rigidbody body;
        public CapsuleCollider collider;

        public float radius;
        public float extension;

        public Vector3 position;
        public Quaternion rotation;
    }

    private readonly List<BodyPart> parts =
        new List<BodyPart>();

    private GameObject hitboxRoot;
    private PhysicsMaterial keeperMaterial;

    private void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null ||
            animator.avatar == null ||
            !animator.avatar.isValid ||
            !animator.isHuman)
        {
            Debug.LogError(
                "Keeper hitboxes require a Humanoid Avatar."
            );

            enabled = false;
            return;
        }

        hitboxRoot = new GameObject(
            "AIKeeper_PhysicalHitboxes"
        );

        keeperMaterial =
            new PhysicsMaterial("KeeperBodyPhysics");

        keeperMaterial.bounciness = 0.15f;
        keeperMaterial.dynamicFriction = 0.5f;
        keeperMaterial.staticFriction = 0.5f;

        keeperMaterial.bounceCombine =
            PhysicsMaterialCombine.Minimum;

        BuildHitboxes();
        CapturePose();

        foreach (BodyPart part in parts)
        {
            part.body.position = part.position;
            part.body.rotation = part.rotation;
        }
    }

    private void BuildHitboxes()
    {
        AddPart(
            "Torso",
            HumanBodyBones.Hips,
            HumanBodyBones.Chest,
            0.17f, 0.08f
        );

        AddPart(
            "Head",
            HumanBodyBones.Head,
            HumanBodyBones.Head,
            0.105f, 0f
        );

        AddPart(
            "LeftUpperArm",
            HumanBodyBones.LeftUpperArm,
            HumanBodyBones.LeftLowerArm,
            0.065f, 0f
        );

        AddPart(
            "LeftForearm",
            HumanBodyBones.LeftLowerArm,
            HumanBodyBones.LeftHand,
            0.055f, 0f
        );

        AddPart(
            "RightUpperArm",
            HumanBodyBones.RightUpperArm,
            HumanBodyBones.RightLowerArm,
            0.065f, 0f
        );

        AddPart(
            "RightForearm",
            HumanBodyBones.RightLowerArm,
            HumanBodyBones.RightHand,
            0.055f, 0f
        );

        AddPart(
            "LeftHand",
            HumanBodyBones.LeftHand,
            HumanBodyBones.LeftMiddleProximal,
            0.065f, 0.025f
        );

        AddPart(
            "RightHand",
            HumanBodyBones.RightHand,
            HumanBodyBones.RightMiddleProximal,
            0.065f, 0.025f
        );

        AddPart(
            "LeftThigh",
            HumanBodyBones.LeftUpperLeg,
            HumanBodyBones.LeftLowerLeg,
            0.09f, 0f
        );

        AddPart(
            "RightThigh",
            HumanBodyBones.RightUpperLeg,
            HumanBodyBones.RightLowerLeg,
            0.09f, 0f
        );

        AddPart(
            "LeftShin",
            HumanBodyBones.LeftLowerLeg,
            HumanBodyBones.LeftFoot,
            0.07f, 0f
        );

        AddPart(
            "RightShin",
            HumanBodyBones.RightLowerLeg,
            HumanBodyBones.RightFoot,
            0.07f, 0f
        );

        AddPart(
            "LeftFoot",
            HumanBodyBones.LeftFoot,
            HumanBodyBones.LeftToes,
            0.07f, 0.035f
        );

        AddPart(
            "RightFoot",
            HumanBodyBones.RightFoot,
            HumanBodyBones.RightToes,
            0.07f, 0.035f
        );
    }

    private void AddPart(
        string partName,
        HumanBodyBones startBone,
        HumanBodyBones endBone,
        float radius,
        float extension)
    {
        Transform start =
            animator.GetBoneTransform(startBone);

        Transform end =
            animator.GetBoneTransform(endBone);

        if (start == null)
            return;

        // Some characters have no finger or toe bones.
        if (end == null)
            end = start;

        GameObject obj = new GameObject(partName);

        obj.transform.SetParent(
            hitboxRoot.transform, false
        );

        CapsuleCollider capsule =
            obj.AddComponent<CapsuleCollider>();

        capsule.direction = 1;
        capsule.isTrigger = false;
        capsule.sharedMaterial = keeperMaterial;

        Rigidbody rb =
            obj.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        AIKeeperHitbox hitbox =
            obj.AddComponent<AIKeeperHitbox>();

        hitbox.Initialize(challengeManager);

        BodyPart part = new BodyPart
        {
            start = start,
            end = end,
            body = rb,
            collider = capsule,
            radius = radius,
            extension = extension
        };

        parts.Add(part);

        // Prevent the keeper's own hitboxes
        // from colliding with one another.
        foreach (BodyPart other in parts)
        {
            if (other != part)
            {
                Physics.IgnoreCollision(
                    part.collider,
                    other.collider
                );
            }
        }
    }

    private void LateUpdate()
    {
        CapturePose();
    }

    private void CapturePose()
    {
        foreach (BodyPart part in parts)
        {
            Vector3 a = part.start.position;
            Vector3 b = part.end.position;

            Vector3 difference = b - a;
            float length = difference.magnitude;

            float radius =
                part.radius * radiusMultiplier;

            part.collider.radius = radius;

            part.collider.height = Mathf.Max(
                radius * 2f,
                length + radius * 2f +
                part.extension
            );

            part.position = (a + b) * 0.5f;

            part.rotation = length > 0.001f
                ? Quaternion.FromToRotation(
                    Vector3.up,
                    difference.normalized
                )
                : Quaternion.identity;
        }
    }

    private void FixedUpdate()
    {
        foreach (BodyPart part in parts)
        {
            part.body.MovePosition(part.position);
            part.body.MoveRotation(part.rotation);
        }
    }

    private void OnEnable()
    {
        if (hitboxRoot != null)
            hitboxRoot.SetActive(true);
    }

    private void OnDisable()
    {
        if (hitboxRoot != null)
            hitboxRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (hitboxRoot != null)
            Destroy(hitboxRoot);

        if (keeperMaterial != null)
            Destroy(keeperMaterial);
    }
}