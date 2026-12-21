using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ShootingArenaBuilder
{
    const string RootName = "ShootingArena_Generated";
    const string Folder = "Assets/Materials/ShootingArena";
    static Material court, area, white, navy, cyan, lime, steel, ceiling, black, lamp;
    static Transform root;

    [MenuItem("Handball Challenge/Build Shooting Arena")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.GetActiveScene().name != "ShootingArena")
        {
            EditorUtility.DisplayDialog("Wrong scene", "Open ShootingArena first.", "OK"); return;
        }
        GameObject old = GameObject.Find(RootName);
        if (old && !EditorUtility.DisplayDialog("Rebuild arena", "Replace the generated arena? Manual changes inside it will be lost.", "Replace", "Cancel")) return;
        if (old) Undo.DestroyObjectImmediate(old);
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Materials", "ShootingArena");
        if (!Shader.Find("Universal Render Pipeline/Lit")) { Debug.LogError("URP/Lit shader not found."); return; }
        court = Mat("Court", "#355B70", .22f); area = Mat("GoalArea", "#244759", .22f);
        white = Mat("Markings", "#F5F7FA", .1f); navy = Mat("Wall", "#111B29", .15f);
        cyan = Mat("Cyan", "#38BDF8", .2f); lime = Mat("Lime", "#B9DB43", .2f);
        steel = Mat("Steel", "#485666", .3f); ceiling = Mat("Ceiling", "#202B38", .1f);
        black = Mat("Boards", "#101820", .1f); lamp = Mat("Lamp", "#FFFFFF", .1f);
        lamp.EnableKeyword("_EMISSION"); lamp.SetColor("_EmissionColor", Color.white * 1.5f); EditorUtility.SetDirty(lamp);
        root = new GameObject(RootName).transform; Undo.RegisterCreatedObjectUndo(root.gameObject, "Build shooting arena");
        Transform floor = Group("Floor and markings");
        Cube(floor,"Hall floor",new Vector3(0,-.17f,0),new Vector3(26,.3f,46),navy,true);
        Cube(floor,"Playing surface",new Vector3(0,-.02f,0),new Vector3(20,.04f,40),court,true);
        for (int end = -1; end <= 1; end += 2) DrawEnd(floor,end);
        Strip(floor,"Left sideline",new Vector3(-9.975f,.008f,0),new Vector3(.05f,.012f,40),white);
        Strip(floor,"Right sideline",new Vector3(9.975f,.008f,0),new Vector3(.05f,.012f,40),white);
        Strip(floor,"Centre line",new Vector3(0,.008f,0),new Vector3(20,.012f,.05f),white);
        Transform walls = Group("Walls");
        foreach(int s in new[]{-1,1}) {
            Cube(walls,"Side wall",new Vector3(s*12.5f,4,0),new Vector3(.35f,8,45),navy,true);
            Cube(walls,"End wall",new Vector3(0,4,s*22.5f),new Vector3(25,8,.35f),navy,true);
            Cube(walls,"Side trim",new Vector3(s*12.28f,1.3f,0),new Vector3(.08f,.65f,44.5f),cyan,false);
            Cube(walls,"End trim",new Vector3(0,1.3f,s*22.28f),new Vector3(24.5f,.65f,.08f),cyan,false);
            for(int z=-18;z<=18;z+=6) {
                Cube(walls,"Column",new Vector3(s*12.05f,4,z),new Vector3(.45f,8,.55f),steel,false);
                Cube(walls,"Accent",new Vector3(s*11.79f,3.8f,z),new Vector3(.06f,1.8f,.18f),lime,false);
            }
        }
        Transform roof = Group("Roof");
        Cube(roof,"Ceiling",new Vector3(0,8.2f,0),new Vector3(25,.3f,45),ceiling,false);
        for(int z=-18;z<=18;z+=6) Cube(roof,"Cross beam",new Vector3(0,7.85f,z),new Vector3(25,.45f,.32f),steel,false);
        Transform lighting = Group("Lighting");
        foreach(int x in new[]{-6,0,6}) foreach(int z in new[]{-15,-5,5,15}) {
            Cube(roof,"LED panel",new Vector3(x,7.55f,z),new Vector3(.9f,.12f,3),lamp,false);
            GameObject g = new GameObject("Overhead spotlight"); g.transform.SetParent(lighting); g.transform.localPosition=new Vector3(x,7.4f,z); g.transform.localRotation=Quaternion.Euler(90,0,0);
            Light l=g.AddComponent<Light>(); l.type=LightType.Spot; l.color=new Color(1,.97f,.92f); l.intensity=4; l.range=18; l.spotAngle=115; l.innerSpotAngle=85; l.shadows=LightShadows.None;
        }
        GameObject sun=new GameObject("Soft arena fill"); sun.transform.SetParent(lighting); sun.transform.localRotation=Quaternion.Euler(48,-25,0);
        Light fill=sun.AddComponent<Light>(); fill.type=LightType.Directional; fill.intensity=.7f; fill.shadows=LightShadows.Soft;
        RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=new Color(.32f,.35f,.4f); RenderSettings.reflectionIntensity=.25f;
        Transform branding=Group("Advertising boards");
        foreach(int s in new[]{-1,1}) for(int z=-15;z<=15;z+=6) {
            Cube(branding,"Board",new Vector3(s*11.3f,.62f,z),new Vector3(.15f,1.1f,4.6f),black,false);
            Cube(branding,"Board stripe",new Vector3(s*11.20f,.22f,z),new Vector3(.04f,.12f,4.4f),cyan,false);
            GameObject text=new GameObject("Board text"); text.transform.SetParent(branding); text.transform.localPosition=new Vector3(s*11.19f,.72f,z); text.transform.localRotation=Quaternion.Euler(0,s*90,0);
            TextMesh tm=text.AddComponent<TextMesh>(); tm.text=(z%2==0?"AIM • POWER":"PRECISION"); tm.fontSize=64; tm.characterSize=.045f; tm.anchor=TextAnchor.MiddleCenter; tm.alignment=TextAlignment.Center; tm.color=new Color(.22f,.74f,.97f); tm.fontStyle=FontStyle.Bold;
        }
        Transform markers=Group("Spawn markers");
        Marker(markers,"PlayerSpawn",new Vector3(0,0,12.5f),Quaternion.identity);
        Marker(markers,"GoalkeeperSpawn",new Vector3(0,0,19.3f),Quaternion.Euler(0,180,0));
        Marker(markers,"TargetGoalOrigin",new Vector3(0,0,20),Quaternion.identity);
        Marker(markers,"OppositeGoalOrigin",new Vector3(0,0,-20),Quaternion.Euler(0,180,0));
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject=root.gameObject;
        if(SceneView.lastActiveSceneView) SceneView.lastActiveSceneView.LookAt(new Vector3(0,1,0),Quaternion.Euler(55,-25,0),38);
        Debug.Log("Shooting arena created. Save the scene. Goal construction is the next stage.");
    }
    static Material Mat(string name,string hex,float smooth) {
        string path=Folder+"/"+name+".mat"; Material m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
        ColorUtility.TryParseHtmlString(hex,out Color c);m.SetColor("_BaseColor",c);m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",smooth);EditorUtility.SetDirty(m);return m;
    }
    static Transform Group(string name){var t=new GameObject(name).transform;t.SetParent(root,false);return t;}
    static void Marker(Transform p,string name,Vector3 pos,Quaternion rot){var t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=pos;t.localRotation=rot;}
    static GameObject Cube(Transform p,string name,Vector3 pos,Vector3 size,Material mat,bool collision){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;if(!collision)Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
    static void Strip(Transform p,string name,Vector3 pos,Vector3 size,Material mat){Cube(p,name,pos,size,mat,false);}
    static void Segment(Transform p,string name,Vector3 a,Vector3 b,Material mat){Vector3 d=b-a;var g=Cube(p,name,(a+b)*.5f,new Vector3(.05f,.012f,d.magnitude+.005f),mat,false);g.transform.localRotation=Quaternion.LookRotation(d,Vector3.up);}
    static Vector3 ArcPoint(int end,int side,float radius,float angle,float y){float a=angle*Mathf.Deg2Rad;return new Vector3(side*(1.5f+radius*Mathf.Sin(a)),y,end*(20-radius*Mathf.Cos(a)));}
    static void DrawEnd(Transform p,int end){
        Strip(p,"Goal line",new Vector3(0,.008f,end*19.975f),new Vector3(20,.012f,.05f),white);
        // Coloured goal area: flat mesh, no collider.
        var vertices=new System.Collections.Generic.List<Vector3>(); vertices.Add(new Vector3(0,.002f,end*19));
        for(int i=18;i>=0;i--)vertices.Add(ArcPoint(end,-1,6,i*5,.002f));
        for(int i=0;i<=18;i++)vertices.Add(ArcPoint(end,1,6,i*5,.002f));
        var tris=new System.Collections.Generic.List<int>();for(int i=1;i<vertices.Count;i++){int j=i+1<vertices.Count?i+1:1;Vector3 normal=Vector3.Cross(vertices[i]-vertices[0],vertices[j]-vertices[0]);tris.Add(0);tris.Add(normal.y>0?i:j);tris.Add(normal.y>0?j:i);}
        Mesh mesh=new Mesh();mesh.name="Goal area";mesh.SetVertices(vertices);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        string meshPath=Folder+"/GoalAreaMesh_"+(end>0?"North":"South")+".asset";Mesh saved=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);if(saved){EditorUtility.CopySerialized(mesh,saved);Object.DestroyImmediate(mesh);mesh=saved;EditorUtility.SetDirty(saved);}else AssetDatabase.CreateAsset(mesh,meshPath);
        GameObject a=new GameObject("Coloured goal area");a.transform.SetParent(p,false);a.AddComponent<MeshFilter>().sharedMesh=mesh;a.AddComponent<MeshRenderer>().sharedMaterial=area;
        Strip(p,"6m straight",new Vector3(0,.012f,end*14),new Vector3(3,.012f,.05f),white);
        for(int side=-1;side<=1;side+=2)for(int i=0;i<36;i++)Segment(p,"6m arc",ArcPoint(end,side,6,i*2.5f,.012f),ArcPoint(end,side,6,(i+1)*2.5f,.012f),white);
        // Dashed 9m marking, clipped at sidelines.
        for(float x=-1.5f;x<1.5f;x+=.30f)Segment(p,"9m dash",new Vector3(x,.012f,end*11),new Vector3(Mathf.Min(x+.15f,1.5f),.012f,end*11),white);
        float max=Mathf.Asin(8.5f/9f);for(int side=-1;side<=1;side+=2)for(float t=0;t<max;t+=.30f/9f)Segment(p,"9m arc dash",ArcPoint(end,side,9,t*Mathf.Rad2Deg,.012f),ArcPoint(end,side,9,Mathf.Min(t+.15f/9f,max)*Mathf.Rad2Deg,.012f),white);
        Strip(p,"7m line",new Vector3(0,.012f,end*13),new Vector3(1,.012f,.05f),white);
        Strip(p,"4m line",new Vector3(0,.012f,end*16),new Vector3(.15f,.012f,.05f),white);
    }
}
