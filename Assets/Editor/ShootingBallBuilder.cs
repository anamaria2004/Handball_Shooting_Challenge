using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class ShootingBallBuilder
{
    private const string MaterialFolder =
        "Assets/Materials";

    private const string TexturePath =
        "Assets/Textures/ShootingBallTexture.png";

    private const string MaterialPath =
        "Assets/Materials/ShootingBall.mat";

    private const string PhysicsPath =
        "Assets/Physics/ShootingBallPhysics.physicMaterial";

    private const string PrefabPath =
        "Assets/Prefabs/ShootingBall.prefab";

    [MenuItem("Handball Challenge/Build Handball")]
    public static void BuildHandball()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Exit Play mode first.");
            return;
        }

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Textures");
        EnsureFolder("Assets/Physics");
        EnsureFolder("Assets/Prefabs");

        Texture2D texture = CreateBallTexture();

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(
                MaterialPath
            );

        if (material == null)
        {
            material = new Material(
                Shader.Find("Universal Render Pipeline/Lit")
            );

            AssetDatabase.CreateAsset(
                material, MaterialPath
            );
        }

        material.SetTexture("_BaseMap", texture);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", 0.3f);

        PhysicsMaterial physicsMaterial =
            AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(
                PhysicsPath
            );

        if (physicsMaterial == null)
        {
            physicsMaterial =
                new PhysicsMaterial("ShootingBallPhysics");

            AssetDatabase.CreateAsset(
                physicsMaterial, PhysicsPath
            );
        }

        physicsMaterial.dynamicFriction = 0.45f;
        physicsMaterial.staticFriction = 0.5f;
        physicsMaterial.bounciness = 0.65f;

        physicsMaterial.frictionCombine =
            PhysicsMaterialCombine.Average;

        physicsMaterial.bounceCombine =
            PhysicsMaterialCombine.Maximum;

        GameObject ball =
            GameObject.CreatePrimitive(
                PrimitiveType.Sphere
            );

        ball.name = "ShootingBall";

        ball.transform.localScale =
            Vector3.one * 0.19f;

        ball.transform.position =
            new Vector3(0f, 0.12f, 14f);

        ball.GetComponent<MeshRenderer>()
            .sharedMaterial = material;

        SphereCollider collider =
            ball.GetComponent<SphereCollider>();

        collider.radius = 0.5f;
        collider.sharedMaterial = physicsMaterial;

        Rigidbody rb =
            ball.AddComponent<Rigidbody>();

        rb.mass = 0.45f;
        rb.useGravity = true;
        rb.isKinematic = false;

        rb.linearDamping = 0.02f;
        rb.angularDamping = 0.05f;

        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        PrefabUtility.SaveAsPrefabAsset(
            ball, PrefabPath
        );

        Object.DestroyImmediate(ball);

        GameObject prefab =
            AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabPath
            );

        GameObject existing =
            GameObject.Find("ShootingBall");

        if (existing == null)
        {
            GameObject instance =
                (GameObject)PrefabUtility.InstantiatePrefab(
                    prefab
                );

            instance.transform.position =
                new Vector3(0f, 0.12f, 14f);

            Undo.RegisterCreatedObjectUndo(
                instance, "Create Shooting Ball"
            );

            Selection.activeGameObject = instance;
        }
        else
        {
            Selection.activeGameObject = existing;
        }

        EditorUtility.SetDirty(material);
        EditorUtility.SetDirty(physicsMaterial);

        AssetDatabase.SaveAssets();

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager
                .GetActiveScene()
        );

        Debug.Log("Shooting handball created successfully.");
    }

    private static Texture2D CreateBallTexture()
    {
        const int width = 1024;
        const int height = 512;

        Texture2D tex =
            new Texture2D(width, height);

        Color lime = new Color32(185, 219, 67, 255);
        Color cyan = new Color32(56, 189, 248, 255);
        Color navy = new Color32(25, 45, 65, 255);
        Color seam = new Color32(14, 24, 35, 255);

        const int columns = 10;
        const int rows = 5;

        Vector2[,] centres =
            new Vector2[columns, rows];

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                centres[x, y] = new Vector2(
                    x + 0.5f +
                    Mathf.Sin(x * 13f + y * 7f) * 0.22f,

                    y + 0.5f +
                    Mathf.Cos(x * 9f + y * 11f) * 0.22f
                );
            }
        }

        Color[] pixels = new Color[width * height];

        for (int py = 0; py < height; py++)
        {
            for (int px = 0; px < width; px++)
            {
                float u =
                    (float)px / width * columns;

                float v =
                    (float)py / height * rows;

                float nearest = float.MaxValue;
                float second = float.MaxValue;

                int bestX = 0;
                int bestY = 0;

                for (int x = 0; x < columns; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        Vector2 c = centres[x, y];

                        float dx = Mathf.Abs(u - c.x);

                        dx = Mathf.Min(
                            dx, columns - dx
                        );

                        float dy = v - c.y;

                        float distance =
                            dx * dx + dy * dy;

                        if (distance < nearest)
                        {
                            second = nearest;
                            nearest = distance;
                            bestX = x;
                            bestY = y;
                        }
                        else if (distance < second)
                        {
                            second = distance;
                        }
                    }
                }

                int pattern =
                    (bestX * 7 + bestY * 3) % 5;

                Color panelColor =
                    pattern == 0 ? navy :
                    pattern == 1 ? cyan : lime;

                float edge =
                    Mathf.Sqrt(second) -
                    Mathf.Sqrt(nearest);

                float blend =
                    Mathf.SmoothStep(
                        0f, 1f,
                        Mathf.InverseLerp(
                            0.018f, 0.055f, edge
                        )
                    );

                Color finalColor =
                    Color.Lerp(seam, panelColor, blend);

                float grain = Mathf.PerlinNoise(
                    px * 0.5f,
                    py * 0.5f
                );

                finalColor *=
                    0.92f + grain * 0.16f;

                finalColor.a = 1f;

                pixels[py * width + px] =
                    finalColor;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        System.IO.File.WriteAllBytes(
            TexturePath,
            tex.EncodeToPNG()
        );

        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(
            TexturePath,
            ImportAssetOptions.ForceSynchronousImport
        );

        TextureImporter importer =
            AssetImporter.GetAtPath(TexturePath)
                as TextureImporter;

        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(
            TexturePath
        );
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent =
            System.IO.Path.GetDirectoryName(path)
                .Replace("\\", "/");

        string folder =
            System.IO.Path.GetFileName(path);

        AssetDatabase.CreateFolder(parent, folder);
    }
}