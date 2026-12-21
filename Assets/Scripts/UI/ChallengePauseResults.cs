using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-500)]
public class ChallengePauseResults : MonoBehaviour
{
    public GameModeManager modeManager;
    public TargetChallengeManager targetManager;
    public GoalkeeperChallengeManager keeperManager;
    public ShooterPlayerController player;
    public ShooterShootingController shooting;
    public ShooterBallInteraction interaction;
    public Canvas gameplayCanvas;

    GameObject pausePanel, resultsPanel;
    Canvas overlay;
    TMP_Text resultTitle, resultMode, resultScore, resultStats, retryLabel;
    Image retryImage, resultAccent;
    bool paused, finished, leaving, previousInteraction, previousShooting, previousControls;
    readonly Color navy = new Color32(12,21,32,255);
    readonly Color slate = new Color32(36,52,71,255);
    readonly Color cyan = new Color32(56,189,248,255);
    readonly Color lime = new Color32(185,219,67,255);
    readonly Color red = new Color32(239,68,68,255);
    readonly Color muted = new Color32(159,176,192,255);

    void Start()
    {
        if (!modeManager || !targetManager || !keeperManager || !player || !shooting || !interaction)
        {
            Debug.LogError("ChallengePauseResults: assign all references.");
            enabled = false; return;
        }
        if (!FindFirstObjectByType<EventSystem>())
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
        BuildUI();
    }

    void Update()
    {
        if (leaving || !overlay) return;
        bool target = modeManager.CurrentMode == GameMode.TargetChallenge;
        bool ended = target ? targetManager.ChallengeFinished : keeperManager.ChallengeFinished;
        if (!finished && ended) { ShowResults(target); return; }
        if (finished) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        if (paused || finished || leaving) return;
        paused = true;
        previousControls = player.controlsEnabled;
        previousInteraction = interaction.interactionEnabled;
        previousShooting = shooting.shootingEnabled;
        Freeze();
        pausePanel.SetActive(true);
        if (gameplayCanvas) gameplayCanvas.enabled = false;
        ClearSelection();
    }

    void Freeze()
    {
        shooting.CancelShot();
        player.SetControlsEnabled(false);
        interaction.interactionEnabled = false;
        shooting.SetShootingEnabled(false);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!paused || finished || leaving) return;
        paused = false;
        pausePanel.SetActive(false);
        if (gameplayCanvas) gameplayCanvas.enabled = true;
        Time.timeScale = 1f;
        interaction.interactionEnabled = previousInteraction;
        shooting.SetShootingEnabled(previousShooting);
        player.SetControlsEnabled(previousControls);
        // Escape is also read by the old player controller. Restore lock after Update.
        resumeLock = previousControls;
        ClearSelection();
    }

    bool resumeLock;
    void LateUpdate()
    {
        if (resumeLock && !paused && !finished && !leaving)
        { player.LockCursor(); resumeLock = false; }
    }

    void ShowResults(bool target)
    {
        finished = true; paused = false;
        Freeze();
        pausePanel.SetActive(false);
        if (gameplayCanvas) gameplayCanvas.enabled = false;
        bool won;
        if (target)
        {
            won = targetManager.Score >= targetManager.requiredScore;
            resultMode.text = "TARGET CHALLENGE";
            resultScore.text = targetManager.Score + " / " + targetManager.requiredScore + " POINTS";
            resultStats.text = "TARGET HITS   " + targetManager.Hits + " / " + targetManager.Shots +
                "\nACCURACY   " + Percent(targetManager.Hits,targetManager.Shots) + "%";
        }
        else
        {
            won = keeperManager.Goals >= keeperManager.requiredGoals;
            resultMode.text = "GOALKEEPER CHALLENGE";
            resultScore.text = keeperManager.Goals + " / " + keeperManager.requiredGoals + " GOALS";
            resultStats.text = "SAVES   " + keeperManager.Saves + "     MISSES   " + keeperManager.Misses +
                "\nACCURACY   " + Percent(keeperManager.Goals,keeperManager.Shots) + "%";
        }
        resultTitle.text = won ? "VICTORY" : "DEFEAT";
        resultTitle.color = resultAccent.color = won ? lime : red;
        retryLabel.text = won ? "PLAY AGAIN" : "TRY AGAIN";
        retryImage.color = won ? lime : cyan;
        resultsPanel.SetActive(true);
        ClearSelection();
    }

    int Percent(int hits,int shots) => shots > 0 ? Mathf.RoundToInt(100f * hits / shots) : 0;
    void ClearSelection() { if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null); }
    public void Restart() { if (leaving) return; leaving = true; Time.timeScale = 1f; modeManager.RestartGame(); }
    public void MainMenu() { if (leaving) return; leaving = true; Time.timeScale = 1f; modeManager.ReturnToMainMenu(); }
    void OnDestroy() { if (overlay) Destroy(overlay.gameObject); if (paused || finished) Time.timeScale = 1f; }

    void BuildUI()
    {
        GameObject root = new GameObject("ChallengeOverlayCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        overlay = root.GetComponent<Canvas>(); overlay.renderMode = RenderMode.ScreenSpaceOverlay; overlay.sortingOrder = 100;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        pausePanel = Backdrop("PauseScreen");
        RectTransform p = Card(pausePanel.transform, 760, 760);
        RectImage(p,"Accent",0,352,660,5,cyan,false);
        Label(p,"Brand","HANDBALL SHOOTING CHALLENGE",0,295,660,45,24,cyan);
        Label(p,"Title","GAME PAUSED",0,207,660,90,64,Color.white);
        Label(p,"Subtitle","Your challenge is on hold.",0,133,660,45,27,muted);
        MakeButton(p,"Resume","RESUME GAME",30,cyan,Resume);
        MakeButton(p,"Restart","RESTART CHALLENGE",-85,slate,Restart);
        MakeButton(p,"MainMenu","MAIN MENU",-200,slate,MainMenu);
        Label(p,"Hint","ESC  /  RESUME GAME",0,-314,660,40,22,muted);
        resultsPanel = Backdrop("ResultsScreen");
        RectTransform r = Card(resultsPanel.transform, 840, 880);
        resultAccent = RectImage(r,"Accent",0,412,740,5,lime,false);
        resultMode = Label(r,"Mode","CHALLENGE",0,350,740,50,27,muted);
        resultTitle = Label(r,"Result","VICTORY",0,251,740,115,82,lime);
        Label(r,"Completed","CHALLENGE FINISHED",0,170,740,42,24,muted);
        resultScore = Label(r,"Score","0 POINTS",0,77,740,100,54,Color.white);
        resultStats = Label(r,"Stats","ACCURACY",0,-65,740,145,35,Color.white);
        Button retry = MakeButton(r,"Retry","PLAY AGAIN",-230,lime,Restart);
        retryImage = retry.GetComponent<Image>(); retryLabel = retry.GetComponentInChildren<TMP_Text>();
        MakeButton(r,"MainMenu","MAIN MENU",-344,slate,MainMenu);
        pausePanel.SetActive(false); resultsPanel.SetActive(false);
    }

    GameObject Backdrop(string name)
    {
        GameObject go = new GameObject(name,typeof(RectTransform),typeof(Image));
        RectTransform rt = go.GetComponent<RectTransform>(); rt.SetParent(overlay.transform,false);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = new Color32(5,10,17,235);
        return go;
    }
    RectTransform Card(Transform parent,float w,float h) => RectImage(parent,"Card",0,0,w,h,navy,true).rectTransform;
    RectTransform Rect(Transform parent,string name,float x,float y,float w,float h)
    {
        GameObject go = new GameObject(name,typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>(); rt.SetParent(parent,false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f,.5f);
        rt.anchoredPosition = new Vector2(x,y); rt.sizeDelta = new Vector2(w,h); return rt;
    }
    Image RectImage(Transform parent,string name,float x,float y,float w,float h,Color color,bool raycast)
    {
        Image i = Rect(parent,name,x,y,w,h).gameObject.AddComponent<Image>(); i.color = color; i.raycastTarget = raycast; return i;
    }
    TMP_Text Label(Transform parent,string name,string text,float x,float y,float w,float h,float size,Color color)
    {
        TextMeshProUGUI t = Rect(parent,name,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.enableAutoSizing = true; t.fontSizeMin = size * .65f; t.fontSizeMax = size;
        t.fontStyle = FontStyles.Bold; t.alignment = TextAlignmentOptions.Center; t.color = color; t.raycastTarget = false; return t;
    }
    Button MakeButton(Transform parent,string name,string text,float y,Color color,UnityEngine.Events.UnityAction action)
    {
        Image i = RectImage(parent,name,0,y,600,86,color,true);
        Button b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i;
        ColorBlock c = b.colors; c.normalColor = Color.white; c.highlightedColor = new Color(.86f,.86f,.86f); c.pressedColor = new Color(.7f,.7f,.7f); c.selectedColor = Color.white; b.colors = c;
        Label(i.transform,"Label",text,0,0,560,76,31,color == slate ? Color.white : navy);
        b.onClick.AddListener(action); return b;
    }
}
