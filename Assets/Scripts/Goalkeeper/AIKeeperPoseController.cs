using UnityEngine;

[DefaultExecutionOrder(100)]
public class AIKeeperPoseController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    [Header("Animation Settings")]
    public float poseSpeed = 25f;
    public float saveDuration = 0.85f;
    public float readyPoseWeight = 0.8f;

    [Header("Testing")]
    public bool enableTestKeys = false;

    private Transform leftUpperArm;
    private Transform leftLowerArm;
    private Transform leftHand;

    private Transform rightUpperArm;
    private Transform rightLowerArm;
    private Transform rightHand;

    private Transform leftUpperLeg;
    private Transform leftLowerLeg;
    private Transform leftFoot;

    private Transform rightUpperLeg;
    private Transform rightLowerLeg;
    private Transform rightFoot;

    private Vector3 saveDirection;
    private float saveEndTime;
    private float saveWeight;

    public bool IsSaving =>
        Time.time < saveEndTime;

    private void Start()
    {
        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>();
        }

        if (animator == null ||
            animator.avatar == null ||
            !animator.avatar.isValid ||
            !animator.isHuman)
        {
            Debug.LogError(
                "AIKeeper requires a valid Humanoid Avatar."
            );

            enabled = false;
            return;
        }

        CacheBones();
    }

    private void CacheBones()
    {
        leftUpperArm = animator.GetBoneTransform(
            HumanBodyBones.LeftUpperArm
        );

        leftLowerArm = animator.GetBoneTransform(
            HumanBodyBones.LeftLowerArm
        );

        leftHand = animator.GetBoneTransform(
            HumanBodyBones.LeftHand
        );

        rightUpperArm = animator.GetBoneTransform(
            HumanBodyBones.RightUpperArm
        );

        rightLowerArm = animator.GetBoneTransform(
            HumanBodyBones.RightLowerArm
        );

        rightHand = animator.GetBoneTransform(
            HumanBodyBones.RightHand
        );

        leftUpperLeg = animator.GetBoneTransform(
            HumanBodyBones.LeftUpperLeg
        );

        leftLowerLeg = animator.GetBoneTransform(
            HumanBodyBones.LeftLowerLeg
        );

        leftFoot = animator.GetBoneTransform(
            HumanBodyBones.LeftFoot
        );

        rightUpperLeg = animator.GetBoneTransform(
            HumanBodyBones.RightUpperLeg
        );

        rightLowerLeg = animator.GetBoneTransform(
            HumanBodyBones.RightLowerLeg
        );

        rightFoot = animator.GetBoneTransform(
            HumanBodyBones.RightFoot
        );
    }

    // ========================================
    // MANUAL TEST CONTROLS
    // ========================================

    private void Update()
    {
        if (!enableTestKeys)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            PlaySave(-1f, 1f);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            PlaySave(0f, 1f);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            PlaySave(1f, 1f);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            PlaySave(-1f, 0f);

        if (Input.GetKeyDown(KeyCode.Alpha5))
            ResetPose();

        if (Input.GetKeyDown(KeyCode.Alpha6))
            PlaySave(1f, 0f);

        if (Input.GetKeyDown(KeyCode.Alpha7))
            PlaySave(-1f, -1f);

        if (Input.GetKeyDown(KeyCode.Alpha8))
            PlaySave(0f, -1f);

        if (Input.GetKeyDown(KeyCode.Alpha9))
            PlaySave(1f, -1f);
    }

    // PUBLIC AI FUNCTIONS

    public void PlaySave(
        float horizontal,
        float vertical)
    {
        saveDirection = new Vector3(
            Mathf.Clamp(horizontal, -1f, 1f),
            Mathf.Clamp(vertical, -1f, 1f),
            0f
        );

        saveEndTime =
            Time.time + saveDuration;
    }

    public void ResetPose()
    {
        saveEndTime = 0f;
    }

    // ANIMATION UPDATE

    private void LateUpdate()
    {
        float targetWeight =
            IsSaving ? 1f : 0f;

        saveWeight = Mathf.MoveTowards(
            saveWeight,
            targetWeight,
            poseSpeed * Time.deltaTime
        );

        ApplyReadyPose();

        if (saveWeight > 0.001f)
            ApplySavePose();
    }

    // READY POSITION

    private void ApplyReadyPose()
    {
        AimBone(
            leftUpperArm,
            leftLowerArm,
            new Vector3(-0.9f, -0.3f, 0.25f),
            readyPoseWeight
        );

        AimBone(
            leftLowerArm,
            leftHand,
            new Vector3(-0.35f, 0.9f, 0.3f),
            readyPoseWeight
        );

        AimBone(
            rightUpperArm,
            rightLowerArm,
            new Vector3(0.9f, -0.3f, 0.25f),
            readyPoseWeight
        );

        AimBone(
            rightLowerArm,
            rightHand,
            new Vector3(0.35f, 0.9f, 0.3f),
            readyPoseWeight
        );
    }

    // DEFENSIVE INTERVENTIONS

    private void ApplySavePose()
    {
        float horizontal = saveDirection.x;
        float vertical = saveDirection.y;

        bool isCentre =
            Mathf.Abs(horizontal) < 0.1f;

        // HIGH CENTRE
        // Both arms raised, hands together

        if (isCentre && vertical > 0.3f)
        {
            AimBone(
                leftUpperArm,
                leftLowerArm,
                new Vector3(0f, 1f, 0.15f),
                saveWeight
            );

            AimBone(
                leftLowerArm,
                leftHand,
                new Vector3(0.35f, 1f, 0.15f),
                saveWeight
            );

            AimBone(
                rightUpperArm,
                rightLowerArm,
                new Vector3(0f, 1f, 0.15f),
                saveWeight
            );

            AimBone(
                rightLowerArm,
                rightHand,
                new Vector3(-0.35f, 1f, 0.15f),
                saveWeight
            );

            return;
        }

        // LOW CENTRE
        // Bring both legs together

        if (isCentre && vertical < -0.3f)
        {
            AimBone(
                leftUpperLeg,
                leftLowerLeg,
                new Vector3(0.12f, -1f, 0f),
                saveWeight
            );

            AimBone(
                leftLowerLeg,
                leftFoot,
                new Vector3(0.02f, -1f, 0f),
                saveWeight
            );

            AimBone(
                rightUpperLeg,
                rightLowerLeg,
                new Vector3(-0.12f, -1f, 0f),
                saveWeight
            );

            AimBone(
                rightLowerLeg,
                rightFoot,
                new Vector3(-0.02f, -1f, 0f),
                saveWeight
            );

            // Preserve low arm intervention.

            AimBone(
                leftUpperArm,
                leftLowerArm,
                new Vector3(-0.45f, -0.65f, 0.3f),
                saveWeight
            );

            AimBone(
                leftLowerArm,
                leftHand,
                new Vector3(-0.45f, -0.65f, 0.3f),
                saveWeight
            );

            AimBone(
                rightUpperArm,
                rightLowerArm,
                new Vector3(0.45f, -0.65f, 0.3f),
                saveWeight
            );

            AimBone(
                rightLowerArm,
                rightHand,
                new Vector3(0.45f, -0.65f, 0.3f),
                saveWeight
            );

            return;
        }

        // EXISTING HIGH, MIDDLE AND LOW SAVES

        bool useLeft = horizontal <= 0f;
        bool useRight = horizontal >= 0f;

        float armHeight =
            vertical > 0.3f ? 0.95f :
            vertical < -0.3f ? -0.65f :
            0.15f;

        float armWidth =
            Mathf.Abs(horizontal) < 0.1f
                ? 0.45f : 1f;

        // LEFT ARM

        if (useLeft)
        {
            Vector3 direction =
                new Vector3(
                    -armWidth,
                    armHeight,
                    0.3f
                );

            AimBone(
                leftUpperArm,
                leftLowerArm,
                direction,
                saveWeight
            );

            AimBone(
                leftLowerArm,
                leftHand,
                direction,
                saveWeight
            );
        }

        // RIGHT ARM

        if (useRight)
        {
            Vector3 direction =
                new Vector3(
                    armWidth,
                    armHeight,
                    0.3f
                );

            AimBone(
                rightUpperArm,
                rightLowerArm,
                direction,
                saveWeight
            );

            AimBone(
                rightLowerArm,
                rightHand,
                direction,
                saveWeight
            );
        }

        // LOW CORNER LEG INTERVENTIONS

        if (vertical < -0.3f)
        {
            if (useLeft)
            {
                AimBone(
                    leftUpperLeg,
                    leftLowerLeg,
                    new Vector3(-0.85f, -0.8f, 0.2f),
                    saveWeight * 0.8f
                );

                AimBone(
                    leftLowerLeg,
                    leftFoot,
                    new Vector3(-0.85f, -0.6f, 0.1f),
                    saveWeight * 0.8f
                );
            }

            if (useRight)
            {
                AimBone(
                    rightUpperLeg,
                    rightLowerLeg,
                    new Vector3(0.85f, -0.8f, 0.2f),
                    saveWeight * 0.8f
                );

                AimBone(
                    rightLowerLeg,
                    rightFoot,
                    new Vector3(0.85f, -0.6f, 0.1f),
                    saveWeight * 0.8f
                );
            }
        }
    }

    // PROCEDURAL BONE ROTATION

    private void AimBone(
        Transform bone,
        Transform nextBone,
        Vector3 localDirection,
        float weight)
    {
        if (bone == null || nextBone == null)
            return;

        Vector3 currentDirection =
            nextBone.position - bone.position;

        if (currentDirection.sqrMagnitude < 0.00001f)
            return;

        Vector3 desiredDirection =
            transform.TransformDirection(
                localDirection.normalized
            );

        Quaternion correction =
            Quaternion.FromToRotation(
                currentDirection.normalized,
                desiredDirection
            );

        Quaternion targetRotation =
            correction * bone.rotation;

        bone.rotation = Quaternion.Slerp(
            bone.rotation,
            targetRotation,
            Mathf.Clamp01(weight)
        );
    }
}