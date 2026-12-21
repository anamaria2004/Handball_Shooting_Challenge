using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;

public static class ShootingGoalBuilder
{
    const string RootName = "ShootingGoals_Generated";
    const string Folder = "Assets/Materials/ShootingGoals";
    static Material red, white, net, support;

    [MenuItem("Handball Challenge/Build Handball Goals")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.GetActiveScene().name != "ShootingArena")
        { EditorUtility.DisplayDialog("Wrong scene", "Open ShootingArena first.", "OK"); return; }
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) { Debug.LogError("URP/Lit shader not found."); return; }
        GameObject old = GameObject.Find(RootName);
        if (old && !EditorUtility.DisplayDialog("Rebuild goals", "Replace generated goals and any changes inside them?", "Replace", "Cancel")) return;
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Materials", "ShootingGoals");
        red = Mat("PostRed", "#E43F46", shader, .3f);
        white = Mat("PostWhite", "#F5F7FA", shader, .3f);
        net = Mat("Net", "#B8C3CF", shader, .1f);
        support = Mat("Support", "#758494", shader, .25f);
        if (old) Undo.DestroyObjectImmediate(old);
        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build handball goals");
        BuildGoal(root.transform, "TargetGoal", new Vector3(0,0,20), 0);
        BuildGoal(root.transform, "OppositeGoal", new Vector3(0,0,-20), 180);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = root;
        Debug.Log("Handball goals created. Save ShootingArena.");
    }

    static Material Mat(string name, string hex, Shader shader, float smooth)
    {
        string path = Folder + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
        ColorUtility.TryParseHtmlString(hex, out Color c);
        m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", 0); m.SetFloat("_Smoothness", smooth);
        EditorUtility.SetDirty(m); return m;
    }
    static Transform Group(Transform parent, string name, Vector3 pos)
    {
        var t = new GameObject(name).transform; t.SetParent(parent,false); t.localPosition=pos; return t;
    }
    static void Cube(Transform p,string name,Vector3 pos,Vector3 size,Material mat)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=name;
        g.transform.SetParent(p,false); g.transform.localPosition=pos; g.transform.localScale=size;
        g.GetComponent<Renderer>().sharedMaterial=mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());
    }
    static void Barrier(Transform p,string name,Vector3 pos,Vector3 size)
    {
        var t=Group(p,name,pos); t.gameObject.AddComponent<BoxCollider>().size=size;
    }
    static void BuildGoal(Transform parent,string name,Vector3 pos,float yaw)
    {
        Transform g=Group(parent,name,pos); g.localRotation=Quaternion.Euler(0,yaw,0);
        Transform frame=Group(g,"Striped frame",Vector3.zero);
        // Clear opening x = +/-1.5, y = 0..2. Front face is local z = 0.
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<10;i++) Cube(frame,"Post stripe",new Vector3(s*1.54f,.1f+i*.2f,.04f),new Vector3(.08f,.2f,.08f),i%2==0?red:white);
            Barrier(frame,s<0?"Left post collider":"Right post collider",new Vector3(s*1.54f,1,.04f),new Vector3(.08f,2,.08f));
        }
        for(int i=0;i<16;i++) Cube(frame,"Crossbar stripe",new Vector3(-1.58f+(i+.5f)*3.16f/16f,2.04f,.04f),new Vector3(3.16f/16f,.08f,.08f),i%2==0?red:white);
        Barrier(frame,"Crossbar collider",new Vector3(0,2.04f,.04f),new Vector3(3.16f,.08f,.08f));
        Transform structure=Group(g,"Rear support",Vector3.zero);
        foreach(int s in new[]{-1,1})
        {
            Cube(structure,"Top depth rail",new Vector3(s*1.54f,2.04f,.55f),new Vector3(.035f,.035f,1),support);
            Cube(structure,"Rear upright",new Vector3(s*1.54f,1.02f,1.05f),new Vector3(.035f,2.04f,.035f),support);
            Cube(structure,"Floor rail",new Vector3(s*1.54f,.025f,.55f),new Vector3(.035f,.05f,1),support);
        }
        Cube(structure,"Rear top rail",new Vector3(0,2.04f,1.05f),new Vector3(3.08f,.035f,.035f),support);
        Cube(structure,"Rear bottom rail",new Vector3(0,.025f,1.05f),new Vector3(3.08f,.035f,.035f),support);
        // Net uses one mesh with square-section strands; no strand colliders.
        var vertices=new List<Vector3>(); var indices=new List<int>();
        for(int i=0;i<=30;i++) { float x=-1.5f+i*.1f; Strand(vertices,indices,new Vector3(x,0,1.05f),new Vector3(x,2,1.05f)); Strand(vertices,indices,new Vector3(x,2,.08f),new Vector3(x,2,1.05f)); }
        for(int i=0;i<=20;i++) { float y=i*.1f; Strand(vertices,indices,new Vector3(-1.5f,y,1.05f),new Vector3(1.5f,y,1.05f)); foreach(int s in new[]{-1,1}) Strand(vertices,indices,new Vector3(s*1.5f,y,.08f),new Vector3(s*1.5f,y,1.05f)); }
        for(int i=1;i<10;i++) {float z=.08f+i*.097f; Strand(vertices,indices,new Vector3(-1.5f,2,z),new Vector3(1.5f,2,z)); foreach(int s in new[]{-1,1}) Strand(vertices,indices,new Vector3(s*1.5f,0,z),new Vector3(s*1.5f,2,z));}
        var mesh=new Mesh { name=name+" net" }; mesh.SetVertices(vertices); mesh.SetTriangles(indices,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        string meshPath=Folder+"/"+name+"Net.asset";
        Mesh saved=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if(saved) { EditorUtility.CopySerialized(mesh,saved); Object.DestroyImmediate(mesh); EditorUtility.SetDirty(saved); } else { AssetDatabase.CreateAsset(mesh,meshPath); saved=mesh; }
        var netObject=Group(g,"Net mesh",Vector3.zero).gameObject;
        netObject.AddComponent<MeshFilter>().sharedMesh=saved;
        var renderer=netObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=net;renderer.shadowCastingMode=ShadowCastingMode.Off;
        Transform colliders=Group(g,"Invisible net barriers",Vector3.zero);
        Barrier(colliders,"Rear barrier",new Vector3(0,1,1.05f),new Vector3(3.08f,2.08f,.08f));
        foreach(int s in new[]{-1,1}) Barrier(colliders,"Side barrier",new Vector3(s*1.54f,1,.565f),new Vector3(.08f,2.08f,.97f));
        Barrier(colliders,"Top barrier",new Vector3(0,2.04f,.565f),new Vector3(3.08f,.08f,.97f));
        // Empty reference markers for later scoring and goalkeeper AI.
        Transform markers=Group(g,"Goal markers",Vector3.zero);
        Group(markers,"GoalCentre",new Vector3(0,1,0));
        Group(markers,"ScoringPlane",new Vector3(0,1,.16f));
        Group(markers,"KeeperPosition",new Vector3(0,0,-.7f));
        Group(markers,"TargetPlane",new Vector3(0,1,.35f));
    }
    static void Strand(List<Vector3> v,List<int> t,Vector3 a,Vector3 b)
    {
        Vector3 d=b-a; if(d.sqrMagnitude<.000001f)return;
        Vector3 axis=d.normalized; Vector3 u=Vector3.Cross(axis,Mathf.Abs(axis.y)>.9f?Vector3.right:Vector3.up).normalized*.004f;
        Vector3 w=Vector3.Cross(axis,u).normalized*.004f;
        Vector3[] corners={a-u-w,a+u-w,a+u+w,a-u+w,b-u-w,b+u-w,b+u+w,b-u+w};
        int[,] faces={{0,3,2,1},{4,5,6,7},{0,1,5,4},{1,2,6,5},{2,3,7,6},{3,0,4,7}};
        for(int f=0;f<6;f++){int n=v.Count;for(int j=0;j<4;j++)v.Add(corners[faces[f,j]]);t.Add(n);t.Add(n+1);t.Add(n+2);t.Add(n);t.Add(n+2);t.Add(n+3);}
    }
}
