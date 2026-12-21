using System.Collections;
using UnityEngine;

public class ShootingTarget : MonoBehaviour
{
    public int Points { get; private set; }

    private TargetChallengeManager manager;
    private Renderer targetRenderer;
    private Material targetMaterial;

    private Color normalColor;
    private bool isBonus;

    private GameObject bonusRing;
    private Material ringMaterial;

    private Coroutine flashRoutine;

    public void Initialize(
        TargetChallengeManager challengeManager,
        int points,
        Color color)
    {
        manager = challengeManager;
        Points = points;
        normalColor = color;

        targetRenderer = GetComponent<Renderer>();

        targetMaterial = new Material(
            Shader.Find(
                "Universal Render Pipeline/Lit"
            )
        );

        targetRenderer.material = targetMaterial;

        targetMaterial.SetColor(
            "_BaseColor", normalColor
        );

        targetMaterial.SetFloat("_Metallic", 0f);
        targetMaterial.SetFloat("_Smoothness", 0.35f);

        CreateBonusRing();

        UpdateAppearance();
    }

    private void CreateBonusRing()
    {
        bonusRing = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder
        );

        bonusRing.name = "BonusHighlight";

        bonusRing.transform.SetParent(
            transform, false
        );

        bonusRing.transform.localPosition =
            new Vector3(0f, -1.2f, 0f);

        bonusRing.transform.localRotation =
            Quaternion.identity;

        bonusRing.transform.localScale =
            new Vector3(1.20f, 0.25f, 1.20f);

        Collider ringCollider =
            bonusRing.GetComponent<Collider>();

        ringCollider.enabled = false;
        Destroy(ringCollider);

        ringMaterial = new Material(
            Shader.Find(
                "Universal Render Pipeline/Lit"
            )
        );

        Color gold =
            new Color32(255, 215, 50, 255);

        ringMaterial.SetColor("_BaseColor", gold);

        ringMaterial.EnableKeyword("_EMISSION");

        ringMaterial.SetColor(
            "_EmissionColor", gold * 1.3f
        );

        bonusRing.GetComponent<Renderer>()
            .material = ringMaterial;

        bonusRing.SetActive(false);
    }

    public void SetBonus(bool value)
    {
        isBonus = value;

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        if (targetMaterial == null)
            return;

        targetMaterial.SetColor(
            "_BaseColor", normalColor
        );

        if (bonusRing != null)
            bonusRing.SetActive(isBonus);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (manager == null)
            return;

        ShootingBallController ball =
            collision.gameObject.GetComponentInParent
                <ShootingBallController>();

        if (ball == null || !ball.IsShot)
            return;

        manager.RegisterTargetHit(this, ball);
    }

    public void Flash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine =
            StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        targetMaterial.SetColor(
            "_BaseColor", Color.white
        );

        yield return new WaitForSeconds(0.18f);

        UpdateAppearance();

        flashRoutine = null;
    }

    private void OnDestroy()
    {
        if (targetMaterial != null)
            Destroy(targetMaterial);

        if (ringMaterial != null)
            Destroy(ringMaterial);
    }
}