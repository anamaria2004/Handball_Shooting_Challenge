using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine.SceneManagement;

public static class MainMenuRepair
{
    static Color C(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out Color c); return c; }
    static Transform Find(Transform root, string name) {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if(t.name==name) return t;
        return null;
    }
    static void Rect(RectTransform r, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size) {
        Undo.RecordObject(r,"Repair menu layout"); r.SetParent(parent,false); r.anchorMin=r.anchorMax=anchor; r.pivot=pivot; r.sizeDelta=size; r.anchoredPosition=pos; r.localScale=Vector3.one; r.localRotation=Quaternion.identity;
    }
    static Image ImageAt(Transform root,string name) {
        Transform t=Find(root,name); if(t==null) { var g=new GameObject(name,typeof(RectTransform),typeof(Image)); Undo.RegisterCreatedObjectUndo(g,"Create menu image"); t=g.transform; t.SetParent(root,false); }
        return t.GetComponent<Image>() ?? Undo.AddComponent<Image>(t.gameObject);
    }
    static void TextAt(Transform root,string name,string content,float y,float h,float font,string color) {
        var t=Find(root,name); if(t==null) { Debug.LogWarning("Missing "+name); return; }
        var txt=t.GetComponent<TMP_Text>(); if(!txt)return;
        Rect((RectTransform)t,root,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(65,y),new Vector2(670,h));
        Undo.RecordObject(txt,"Style text"); txt.text=content; txt.color=C(color); txt.fontSize=font; txt.enableAutoSizing=true; txt.fontSizeMin=font*.75f; txt.fontSizeMax=font; txt.alignment=TextAlignmentOptions.MidlineLeft; txt.fontStyle=FontStyles.Bold; txt.raycastTarget=false; txt.margin=Vector4.zero; txt.richText=true;
    }
    static void ButtonAt(Transform root,string name,string content,float x,float y,float w,float h,string normal,string hover,string press,string textColor,float font) {
        var t=Find(root,name); if(!t){Debug.LogWarning("Missing "+name);return;}
        var b=t.GetComponent<Button>(); if(!b)return;
        Rect((RectTransform)t,root,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(x,y),new Vector2(w,h));
        Undo.RecordObject(b,"Style button"); var im=b.GetComponent<Image>(); if(im){Undo.RecordObject(im,"Style button image"); im.sprite=null; im.color=Color.white; im.type=Image.Type.Simple; im.raycastTarget=true; b.targetGraphic=im;}
        b.transition=Selectable.Transition.ColorTint; var colors=b.colors; colors.normalColor=C(normal); colors.highlightedColor=C(hover); colors.pressedColor=C(press); colors.selectedColor=C(normal); colors.colorMultiplier=1; colors.fadeDuration=.12f; b.colors=colors;
        var txt=b.GetComponentInChildren<TMP_Text>(true); if(txt){var r=txt.rectTransform; Undo.RecordObject(r,"Fit button text"); r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(12,5);r.offsetMax=new Vector2(-12,-5);r.localScale=Vector3.one; Undo.RecordObject(txt,"Style button text");txt.text=content;txt.color=C(textColor);txt.fontSize=font;txt.enableAutoSizing=true;txt.fontSizeMin=font*.7f;txt.fontSizeMax=font;txt.fontStyle=FontStyles.Bold;txt.alignment=TextAlignmentOptions.Center;txt.richText=true;txt.raycastTarget=false;txt.margin=Vector4.zero;}
    }
    [MenuItem("Handball Challenge/Repair Main Menu")]
    public static void Repair(){
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().name!="MainMenu"){Debug.LogError("Open MainMenu and exit Play mode first.");return;}
        var go=GameObject.Find("MainMenuCanvas"); if(!go){Debug.LogError("MainMenuCanvas not found.");return;}
        var root=go.transform; var canvas=go.GetComponent<Canvas>(); if(!canvas)return;
        Undo.RecordObject(canvas,"Repair canvas");canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=go.GetComponent<CanvasScaler>(); if(!scaler)scaler=Undo.AddComponent<CanvasScaler>(go); Undo.RecordObject(scaler,"Repair scaler");scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        // Keep the content in a left-aligned panel; no dimming over the 3D view.
        var overlay=ImageAt(root,"DarkOverlay"); Undo.RecordObject(overlay.gameObject,"Disable overlay");overlay.gameObject.SetActive(false);
        var panel=ImageAt(root,"MenuPanel"); Rect(panel.rectTransform,root,new Vector2(0,.5f),new Vector2(0,.5f),Vector2.zero,new Vector2(800,1080)); panel.rectTransform.anchorMin=new Vector2(0,0);panel.rectTransform.anchorMax=new Vector2(0,1);panel.rectTransform.sizeDelta=new Vector2(800,0); panel.rectTransform.anchoredPosition=Vector2.zero; Undo.RecordObject(panel,"Style panel");panel.sprite=null;panel.color=C("0C1520FF");panel.raycastTarget=false;panel.transform.SetAsFirstSibling();
        var accent=ImageAt(root,"AccentLine");Rect(accent.rectTransform,root,new Vector2(0,.5f),new Vector2(0,.5f),new Vector2(800,0),new Vector2(3,1080));accent.rectTransform.anchorMin=new Vector2(0,0);accent.rectTransform.anchorMax=new Vector2(0,1);accent.rectTransform.sizeDelta=new Vector2(3,0);Undo.RecordObject(accent,"Accent");accent.sprite=null;accent.color=C("38BDF8FF");accent.raycastTarget=false;
        TextAt(root,"StudioName","IM GAMES",435,40,25,"9FB0C0");
        TextAt(root,"GameTitle","HANDBALL\nSHOOTING\n<color=#38BDF8>CHALLENGE</color>",255,280,76,"F5F7FA");
        TextAt(root,"GameSubtitle","PRECISION. POWER. PERFORMANCE.",85,40,24,"9FB0C0");
        TextAt(root,"VersionText","VERSION 1.0",-480,35,20,"9FB0C0");
        var hint=Find(root,"MenuHint"); if(hint){Undo.RecordObject(hint.gameObject,"Hide redundant hint");hint.gameObject.SetActive(false);}
        ButtonAt(root,"TargetButton","TARGET CHALLENGE\n<size=23>10 SHOTS  |  500 POINTS</size>",65,-35,670,115,"38BDF8","7DD3FC","0284C7","0C1520",35);
        ButtonAt(root,"GoalkeeperButton","GOALKEEPER CHALLENGE\n<size=23>10 SHOTS  |  7 GOALS</size>",65,-180,670,115,"B9DB43","D6ED87","91AF28","0C1520",35);
        ButtonAt(root,"InstructionsButton","HOW TO PLAY",65,-315,420,75,"243447","354B62","192536","F5F7FA",27);
        ButtonAt(root,"QuitButton","QUIT",505,-315,230,75,"243447","354B62","192536","F5F7FA",27);
        var instructions=Find(root,"InstructionsPanel");if(instructions){instructions.SetAsLastSibling();var img=instructions.GetComponent<Image>();if(img){Undo.RecordObject(img,"Opaque instructions");img.sprite=null;img.color=C("0C1520FF");img.raycastTarget=true;}}
        Camera cam=Camera.main; if(!cam)cam=Object.FindFirstObjectByType<Camera>();
        if(cam){Undo.RecordObject(cam.transform,"Frame menu camera");Undo.RecordObject(cam,"Camera settings");cam.transform.position=new Vector3(-3.2f,1.8f,12f);cam.transform.rotation=Quaternion.Euler(4,-4,0);cam.fieldOfView=65;cam.nearClipPlane=.03f;cam.farClipPlane=100;cam.rect=new Rect(0,0,1,1);
            var ball=GameObject.Find("MenuBall");if(!ball){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ShootingBall.prefab");if(prefab){ball=(GameObject)PrefabUtility.InstantiatePrefab(prefab);ball.name="MenuBall";Undo.RegisterCreatedObjectUndo(ball,"Create decorative ball");}}
            if(ball){Undo.RecordObject(ball.transform,"Frame decorative ball");ball.SetActive(true);ball.transform.SetParent(null,true);ball.transform.position=cam.transform.TransformPoint(new Vector3(.74f,-.35f,1.55f));ball.transform.rotation=Quaternion.Euler(18,35,15);ball.transform.localScale=Vector3.one*.46f;foreach(var rb in ball.GetComponentsInChildren<Rigidbody>(true)){Undo.RecordObject(rb,"Decorative ball physics");rb.isKinematic=true;rb.useGravity=false;}foreach(var col in ball.GetComponentsInChildren<Collider>(true)){Undo.RecordObject(col,"Decorative ball collider");col.enabled=false;}foreach(var mb in ball.GetComponentsInChildren<MonoBehaviour>(true))if(mb.GetType().Name=="ShootingBallController"){Undo.RecordObject(mb,"Disable ball gameplay");mb.enabled=false;}foreach(var r in ball.GetComponentsInChildren<Renderer>(true)){Undo.RecordObject(r,"Show ball");r.enabled=true;}}
            else Debug.LogWarning("MenuBall and ShootingBall prefab not found.");
            var lightGo=GameObject.Find("MenuBallFillLight");if(!lightGo){lightGo=new GameObject("MenuBallFillLight");Undo.RegisterCreatedObjectUndo(lightGo,"Create ball light");}var light=lightGo.GetComponent<Light>();if(!light)light=Undo.AddComponent<Light>(lightGo);Undo.RecordObject(light,"Ball lighting");Undo.RecordObject(lightGo.transform,"Light position");lightGo.transform.position=cam.transform.TransformPoint(new Vector3(.2f,.65f,.7f));light.type=LightType.Point;light.color=Color.white;light.intensity=3;light.range=4;light.shadows=LightShadows.None;
        }else Debug.LogWarning("No menu camera found.");
        if(!GameObject.Find("ShootingArena_Generated"))Debug.LogWarning("Arena background missing: copy ShootingArena_Generated from ShootingArena.");
        if(!GameObject.Find("ShootingGoals_Generated"))Debug.LogWarning("Goals missing: copy ShootingGoals_Generated from ShootingArena.");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());Debug.Log("Main menu repaired. Check Game view at Fit scale, then save scene.");
    }
}
