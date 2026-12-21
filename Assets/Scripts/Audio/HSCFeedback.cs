using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

[DefaultExecutionOrder(300)]
public class HSCFeedback : MonoBehaviour
{
    [Range(0,1)] public float musicVolume = .22f;
    [Range(0,1)] public float effectsVolume = .65f;
    public bool visualEffects = true;
    AudioSource music, sfx;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    ShooterShootingController shooting;
    ShootingBallController ball;
    TargetChallengeManager target;
    GoalkeeperChallengeManager keeper;
    TrailRenderer trail;
    Material fxMaterial;
    bool held, shot, ended;
    int resolved, hits, goals, saves;
    float lastBounce = -10f;
    RectTransform confettiRoot;
    readonly List<RectTransform> confetti = new List<RectTransform>();
    readonly List<Vector2> velocities = new List<Vector2>();
    float confettiTime;

    void Start()
    {
        music = gameObject.AddComponent<AudioSource>();
        sfx = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = sfx.playOnAwake = false;
        music.spatialBlend = sfx.spatialBlend = 0;
        music.loop = true;
        music.volume = musicVolume;
        sfx.volume = effectsVolume;
        foreach (string key in new[]{"menu","gameplay","click","pickup","throw","bounce","hit","goal","save","miss","victory","defeat"})
        {
            clips[key] = Resources.Load<AudioClip>("HSC_Audio/" + key);
            if (!clips[key]) Debug.LogWarning("HSC audio missing: " + key);
        }
        shooting = FindFirstObjectByType<ShooterShootingController>();
        ball = FindFirstObjectByType<ShootingBallController>();
        target = FindFirstObjectByType<TargetChallengeManager>();
        keeper = FindFirstObjectByType<GoalkeeperChallengeManager>();
        music.clip = clips[shooting ? "gameplay" : "menu"];
        if (music.clip) music.Play();
        if (!shooting || !ball) return;
        shooting.ShotReleased += OnShot;
        var relay = ball.gameObject.AddComponent<HSCBallImpact>();
        relay.owner = this;
        if (!visualEffects) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (!shader) shader = Shader.Find("Sprites/Default");
        if (!shader) return;
        fxMaterial = new Material(shader);
        if (fxMaterial.HasProperty("_BaseColor")) fxMaterial.SetColor("_BaseColor",Color.white);
        trail = ball.gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial = fxMaterial;
        trail.time = .18f; trail.startWidth = .065f; trail.endWidth = 0;
        trail.startColor = new Color(.22f,.74f,.97f,.9f); trail.endColor = new Color(.22f,.74f,.97f,0);
        trail.emitting = false;
    }
    void Play(string key, float volume = 1f)
    { if (sfx && clips.TryGetValue(key,out AudioClip clip) && clip) sfx.PlayOneShot(clip,volume); }
    void OnShot(ShootingBallController b, Vector3 velocity) { Play("throw"); if (trail) { trail.Clear(); trail.emitting = true; } }
    public void Impact(float speed)
    {
        if (speed < 1f || Time.unscaledTime-lastBounce < .09f) return;
        lastBounce = Time.unscaledTime; Play("bounce",Mathf.Clamp(speed/10f,.15f,1f));
    }
    void Update()
    {
        // Play on pointer-down so scene loading does not swallow the event.
        if (Input.GetMouseButtonDown(0) && EventSystem.current)
        {
            var data = new PointerEventData(EventSystem.current){position=Input.mousePosition};
            var results = new List<RaycastResult>(); EventSystem.current.RaycastAll(data,results);
            if (results.Count>0) { var button=results[0].gameObject.GetComponentInParent<Button>(); if(button && button.IsInteractable()) Play("click"); }
        }
        if (!shooting || !ball) return;
        music.volume = musicVolume * (Time.timeScale == 0 ? .4f : 1f);
        sfx.volume = effectsVolume;
        if (ball.IsHeld && !held) Play("pickup");
        held = ball.IsHeld;
        if (trail && !ball.IsShot && shot) { trail.emitting=false; trail.Clear(); }
        shot = ball.IsShot;
        if (target && target.isActiveAndEnabled)
        {
            int count=target.Shots-(target.ShotInProgress?1:0);
            if(count<resolved){resolved=hits=0;ended=false;}
            if(count>resolved){bool success=target.Hits>hits; Play(success?"hit":"miss"); if(success) Burst(ball.transform.position); resolved=count;hits=target.Hits;}
            if(target.ChallengeFinished && !ended) Finish(target.Score>=target.requiredScore);
        }
        else if(keeper && keeper.isActiveAndEnabled)
        {
            int count=keeper.Goals+keeper.Saves+keeper.Misses;
            if(count<resolved){resolved=goals=saves=0;ended=false;}
            if(count>resolved){bool goal=keeper.Goals>goals; Play(goal?"goal":keeper.Saves>saves?"save":"miss"); if(goal) Burst(ball.transform.position); resolved=count;goals=keeper.Goals;saves=keeper.Saves;}
            if(keeper.ChallengeFinished && !ended) Finish(keeper.Goals>=keeper.requiredGoals);
        }
        AnimateConfetti();
    }
    void Burst(Vector3 position)
    {
        if(!visualEffects || !fxMaterial) return;
        var obj=new GameObject("HSC Impact"); obj.transform.position=position;
        var ps=obj.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main; main.loop=false; main.duration=.3f; main.startLifetime=.45f; main.startSpeed=2f; main.startSize=.055f; main.startColor=new ParticleSystem.MinMaxGradient(new Color(.22f,.74f,.97f),new Color(.73f,.86f,.26f)); main.stopAction=ParticleSystemStopAction.Destroy;
        var emission=ps.emission; emission.rateOverTime=0; emission.SetBursts(new[]{new ParticleSystem.Burst(0f,(short)24)});
        var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Sphere; shape.radius=.06f;
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=fxMaterial; ps.Play();
    }
    void Finish(bool win)
    {
        ended=true; Play(win?"victory":"defeat");
        if(!win || !visualEffects) return;
        var root=new GameObject("HSC Victory Confetti",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        root.transform.SetParent(transform,false);
        var canvas=root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=110;
        var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        confettiRoot=root.GetComponent<RectTransform>(); confettiTime=2.8f;
        for(int i=0;i<60;i++)
        {
            var obj=new GameObject("Confetti",typeof(RectTransform),typeof(Image)); var rt=obj.GetComponent<RectTransform>(); rt.SetParent(confettiRoot,false);
            bool left=i%2==0; rt.anchorMin=rt.anchorMax=new Vector2(left?.08f:.92f,1); rt.sizeDelta=new Vector2(Random.Range(7f,15f),Random.Range(12f,25f)); rt.anchoredPosition=new Vector2(Random.Range(-90f,90f),Random.Range(0f,420f));
            var image=obj.GetComponent<Image>(); image.raycastTarget=false; image.color=i%3==0?new Color(.22f,.74f,.97f):i%3==1?new Color(.73f,.86f,.26f):new Color(1f,.84f,.2f);
            confetti.Add(rt); velocities.Add(new Vector2(Random.Range(-50f,50f),-Random.Range(330f,620f)));
        }
    }
    void AnimateConfetti()
    {
        if(!confettiRoot) return;
        float dt=Time.unscaledDeltaTime; confettiTime-=dt;
        for(int i=0;i<confetti.Count;i++){confetti[i].anchoredPosition+=velocities[i]*dt;confetti[i].Rotate(0,0,120*dt);}
        if(confettiTime<=0){Destroy(confettiRoot.gameObject);confetti.Clear();velocities.Clear();confettiRoot=null;}
    }
    void OnDestroy(){if(shooting)shooting.ShotReleased-=OnShot;if(fxMaterial)Destroy(fxMaterial);}
}
