using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEditor.Recorder.Encoder;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Temporary Editor-only acceptance driver. Removed after evidence delivery.
[InitializeOnLoad]
public static class FirstBellValidationTemp
{
    public const string Output = @"\\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\ForDesignScreenshot\2026-11-15_Home_FirstBell_Exploration\after";
    static readonly Stack<IEnumerator> routines = new Stack<IEnumerator>();
    static RecorderController recorder;
    public static string Status = "Idle";
    static string logFile;
    static double waitUntil;
    static int transitions;
    static PlayerController Player => Object.FindFirstObjectByType<PlayerController>();
    static GameState State => GameState.Instance;
    static StoryboardPlayer Story => Object.FindFirstObjectByType<StoryboardPlayer>();
    static FirstBellValidationTemp() { EditorApplication.update += Tick; }
    static void Tick()
    {
        if (routines.Count == 0 || !EditorApplication.isPlaying || EditorApplication.timeSinceStartup < waitUntil) return;
        try
        {
            if (!routines.Peek().MoveNext()) { routines.Pop(); if (routines.Count == 0) { Keys(); Status = "PASS: finished"; Log(Status); } return; }
            object step = routines.Peek().Current;
            if (step is IEnumerator nested) routines.Push(nested);
            else if (step is float seconds) waitUntil = EditorApplication.timeSinceStartup + seconds;
        }
        catch (Exception e) { routines.Clear(); Keys(); Status = "FAIL: " + e.Message; Log(Status); Debug.LogException(e); StopRecording(); }
    }
    static void Begin(string name, IEnumerator routine)
    {
        Directory.CreateDirectory(Output);
        logFile = Path.Combine(Output, name + "_checks.txt");
        File.WriteAllText(logFile, DateTime.Now.ToString("O") + "\n");
        Status = name; routines.Clear(); routines.Push(routine); waitUntil = 0;
    }
    public static void StartEdges() => Begin("edge_cases", Edges());
    public static void StartRoute() => Begin("continuous_route", Route());
    static void Log(string message) { Status = message; if (logFile != null) File.AppendAllText(logFile, Time.time.ToString("F2") + " " + message + "\n"); }
    static void Check(bool pass, string message) { if (!pass) throw new Exception(message); Log("PASS " + message); }
    public static void Keys(params Key[] keys) => InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys));
    static IEnumerator Tap(Key key) { Keys(key); yield return .12f; Keys(); yield return .2f; }
    static IEnumerator Until(Func<bool> condition, float timeout, string name)
    {
        double end = EditorApplication.timeSinceStartup + timeout;
        while (!condition()) { if (EditorApplication.timeSinceStartup > end) throw new Exception("Timeout " + name); yield return null; }
    }
    static void Place(float x, float y = -3.18f)
    {
        Player.transform.position = new Vector3(x, y, 0); var body = Player.GetComponent<Rigidbody2D>();
        body.position = new Vector2(x, y); body.linearVelocity = Vector2.zero; Physics2D.SyncTransforms();
    }
    static bool Hint(string name) => Object.FindObjectsByType<FirstBellExplorationHints>(FindObjectsSortMode.None).First().GetComponentsInChildren<TMP_Text>(true).Single(t=>t.name==name).gameObject.activeSelf;
    static void Stage(GameState.FirstBellStage expected, string name) => Check(State.ExplorationStage == expected, name + " stage=" + State.ExplorationStage);
    public static void Capture(string name)
    {
        var image = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(Output, name + ".png"), image.EncodeToPNG()); Object.Destroy(image);
        Log("Screenshot " + name + " " + Screen.width + "x" + Screen.height);
    }
    static IEnumerator Home()
    {
        SceneLoader.Load("01_Home");
        yield return Until(() => Player && Player.enabled && State, 15, "Home ready"); yield return 1f;
    }
    static IEnumerator Edges()
    {
        yield return Home(); Stage(GameState.FirstBellStage.Unexplored, "Fresh Home");
        Check(!Hint("BrokenLadderFixedHint") && !Hint("PressEFixedHint"), "Both exploration hints initially hidden");
        Check(!LanternSwitch.Instance.RequestSwitch(), "Direct RequestSwitch initially denied");
        yield return Tap(Key.E); Check(!LanternSwitch.Instance.HasSwitchedOnce && !State.MemoryLayer, "Actual initial E has no switch"); Capture("01_initial_no_hints");
        var prop = new GameObject("NonPlayerTest", typeof(Rigidbody2D), typeof(BoxCollider2D));
        prop.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic; prop.transform.position = new Vector3(-3, -2.9f); Physics2D.SyncTransforms(); yield return .3f;
        Stage(GameState.FirstBellStage.Unexplored,"Non-player trigger rejected"); Object.Destroy(prop);
        var child = new GameObject("ExtraPlayerCollider", typeof(BoxCollider2D)); child.transform.SetParent(Player.transform,false); child.transform.localPosition = Vector3.up * .4f; child.GetComponent<BoxCollider2D>().size=Vector2.one*.2f;
        Place(2.8f); yield return .5f; Stage(GameState.FirstBellStage.Unexplored,"Ladder first with multiple Player colliders rejected");
        child.transform.localPosition = new Vector3(5.8f,.4f); Place(-3f); yield return .5f;
        Stage(GameState.FirstBellStage.Discovered,"Discovery while child remains in ladder counts only first step");
        var child2=Object.Instantiate(child,Player.transform); child2.name="ExtraPlayerCollider2"; yield return .5f;
        Stage(GameState.FirstBellStage.Discovered,"Additional ladder collider while occupied cannot count second step");
        Check(Hint("BrokenLadderFixedHint") && !Hint("PressEFixedHint"), "Only fixed ladder hint after step one");
        child.transform.localPosition=Vector3.up*.4f; child2.transform.localPosition=Vector3.up*.6f; Place(-5f); yield return .5f;
        Check(Hint("BrokenLadderFixedHint"),"Ladder hint persists outside discovery");
        Place(2.8f); yield return .5f; Stage(GameState.FirstBellStage.Inspected,"Fresh ladder reentry unlocks exploration before pickup");
        Check(Hint("BrokenLadderFixedHint") && Hint("PressEFixedHint"),"Two independent hints visible");
        Check(!LanternSwitch.Instance.RequestSwitch(),"Exploration alone cannot ring without lantern");
        var labels=Object.FindFirstObjectByType<FirstBellExplorationHints>().GetComponentsInChildren<TMP_Text>(true);
        Check(Vector3.Distance(labels.Single(t=>t.name=="PressEFixedHint").transform.position,new Vector3(-3,-.65f))<.01f && Vector3.Distance(labels.Single(t=>t.name=="BrokenLadderFixedHint").transform.position,new Vector3(2.8f,-.65f))<.01f,"Distinct fixed world anchors survive TMP layout");
        Capture("02a_explored_before_pickup");
        Object.Destroy(child);Object.Destroy(child2); Place(-3f); yield return .5f;
        yield return Tap(Key.T); yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"Story A starts"); yield return .5f;
        Check(!Hint("BrokenLadderFixedHint") && !Hint("PressEFixedHint"),"World hints suppressed in Story A");
        Check(!LanternSwitch.Instance.RequestSwitch(),"RequestSwitch during A rejected");
        Keys(Key.E,Key.Escape);yield return .15f;Keys(Key.E);
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive && State.StoryACompleted,8,"A skip finished");yield return 1f;
        Stage(GameState.FirstBellStage.Inspected,"A skip restores saved exploration");
        Check(!State.MemoryLayer && !LanternSwitch.Instance.HasSwitchedOnce,"Held premature E not replayed on A unlock");
        Check(Hint("PressEFixedHint") && Hint("BrokenLadderFixedHint"),"Both fixed hints restored after skip");
        Place(-4.5f); yield return 5f; Capture("02_two_persistent_hints");
        Keys(); yield return .2f; Keys(Key.E); yield return .15f;
        Check(LanternSwitch.Instance.IsBellPlaying && Player.ControlsLocked && !State.MemoryLayer,"New E starts original first bell lock before world change");
        Check(!Hint("PressEFixedHint") && !Hint("BrokenLadderFixedHint"),"Tutorial hidden on first accepted bell");
        Check(!LanternSwitch.Instance.RequestSwitch(),"Duplicate request during bell denied");
        yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,12,"First bell completes"); yield return 1f;
        Check(State.MemoryLayer,"First bell changes to Memory once while E remains held"); Keys(); yield return .2f;
        yield return Tap(Key.E);yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,12,"Later bell");Check(!State.MemoryLayer,"Subsequent E switches without reexploration");
        yield return Tap(Key.Escape); yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Menu return");
        yield return Home(); Stage(GameState.FirstBellStage.Unexplored,"Menu reentry resets exploration");Check(!State.HasLantern && !State.StoryACompleted,"Menu resets pickup and Story A readiness");
        Place(-3f);yield return .4f;yield return Tap(Key.T);yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"A second start");
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive && State.StoryACompleted,40,"A natural ending");yield return .5f;
        Stage(GameState.FirstBellStage.Discovered,"Natural A finish does not auto-unlock exploration");Check(Hint("BrokenLadderFixedHint")&&!Hint("PressEFixedHint"),"Natural A restores only discovered hint");
        yield return Tap(Key.E);Check(!LanternSwitch.Instance.HasSwitchedOnce,"E after A before ladder remains denied");
        Check(GameObject.Find("LanternDiscoveryZone").GetComponent<Collider2D>().enabled,"Independent discovery collider survives pickup");
        Place(2.8f);yield return .4f;Stage(GameState.FirstBellStage.Inspected,"Ladder exploration after pickup works");
        yield return Tap(Key.Escape);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"End edge tests at Menu");
    }
    static IEnumerator Drive(float target, bool jump=false)
    {
        float initial = Player.transform.position.x; bool right=target>initial; Key direction=right?Key.D:Key.A;
        Keys(jump?new[]{direction,Key.Space}:new[]{direction});
        yield return Until(()=>SceneManager.GetActiveScene().name=="03_EndCard" || (Player && (right?Player.transform.position.x>=target:Player.transform.position.x<=target)),10,"walk to "+target);
        Keys();yield return .35f;
    }
    public static void StartRecording()
    {
        string dir=Path.Combine(Directory.GetCurrentDirectory(),"_CodexCaptures/2026-11-15_Home_FirstBell_Exploration");Directory.CreateDirectory(dir);
        var settings=ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie=ScriptableObject.CreateInstance<MovieRecorderSettings>();movie.name="FirstBellRoute";movie.Enabled=true;
        movie.EncoderSettings=new CoreEncoderSettings { Codec=CoreEncoderSettings.OutputCodec.MP4, EncodingQuality=CoreEncoderSettings.VideoEncodingQuality.High };
        movie.ImageInputSettings=new GameViewInputSettings { OutputWidth=1920,OutputHeight=1080 };
        movie.AudioInputSettings.PreserveAudio=true;movie.OutputFile=Path.Combine(dir,"FirstBell_ContinuousRoute");
        settings.AddRecorderSettings(movie);settings.SetRecordModeToManual();settings.FrameRate=30;settings.CapFrameRate=true;
        recorder=new RecorderController(settings);recorder.PrepareRecording();recorder.StartRecording();Log("Recorder started with audio: "+movie.OutputFile);
    }
    public static void StopRecording(){if(recorder!=null){recorder.StopRecording();recorder=null;}}
    static IEnumerator Route()
    {
        Check(SceneManager.GetActiveScene().name=="00_StartMenu","Continuous route starts at normal menu");
        StartRecording();yield return 2f;yield return Tap(Key.Enter);
        yield return Until(()=>SceneManager.GetActiveScene().name=="00b_Prologue",8,"Prologue");
        yield return Until(()=>Player && Player.enabled && State,60,"Prologue naturally reaches Home");yield return 2f;
        Stage(GameState.FirstBellStage.Unexplored,"Route new Home");yield return Tap(Key.E);Check(!LanternSwitch.Instance.HasSwitchedOnce,"Route premature E rejected");Capture("03_route_initial");
        yield return Drive(-3f);Stage(GameState.FirstBellStage.Discovered,"Route discovery entry");yield return 2f;Capture("04_route_discovery");
        yield return Tap(Key.T);yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"Route Story A");
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive && State.StoryACompleted,40,"Route A natural end");yield return 2f;
        Stage(GameState.FirstBellStage.Discovered,"Route A preserves first step only");yield return Tap(Key.E);Check(!LanternSwitch.Instance.HasSwitchedOnce,"Route E still denied after A");
        yield return Drive(-2.65f);yield return Drive(-.2f,true);yield return Drive(2.8f);Stage(GameState.FirstBellStage.Inspected,"Route actual movement into second zone");
        yield return Drive(1.1f);yield return 5f;Capture("05_route_both_fixed_hints");
        transitions=0;State.OnWorldSwitched+=CountSwitch;yield return Tap(Key.E);
        Check(Player.ControlsLocked && LanternSwitch.Instance.IsBellPlaying,"Route bell control lock");
        yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,12,"Route bell completion");yield return 1f;
        Check(State.MemoryLayer && transitions==1,"Route first bell switches exactly once");Capture("06_route_memory_ladder");State.OnWorldSwitched-=CountSwitch;
        yield return Drive(2.5f);yield return Until(()=>Player && Player.transform.position.y>2f && !Player.ControlsLocked,12,"Automatic attic transition");yield return 1f;Capture("07_route_attic");
        yield return Drive(7.3f);yield return Until(()=>SceneManager.GetActiveScene().name=="03_EndCard",12,"Attic window reaches EndCard");
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive && Object.FindFirstObjectByType<EndCardController>(),50,"Natural B5 menu");yield return 2f;
        Capture("08_endcard_natural");InspectEndCard();yield return Tap(Key.DownArrow);Capture("09_endcard_quit_keyboard");yield return 2f;
        StopRecording();Log("Continuous route video completed");
        yield return EndCardInteractions();
    }
    static void CountSwitch(bool memory) => transitions++;
    static IEnumerator MouseAt(Vector2 position, bool click = false)
    {
        InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = position }); yield return .4f;
        if (!click) yield break;
        InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = position }.WithButton(MouseButton.Left)); yield return .15f;
        InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = position }); yield return .5f;
    }
    static IEnumerator EndCardInteractions()
    {
        var root=GameObject.Find("EndCardButtons").GetComponent<RectTransform>(); var natural=root.anchoredPosition;
        var buttons=root.GetComponentsInChildren<Button>();
        var back=buttons.Single(b=>b.GetComponentInChildren<TMP_Text>().text=="Back to Menu");
        var quit=buttons.Single(b=>b.GetComponentInChildren<TMP_Text>().text=="Quit");
        Vector2 quitPoint=RectTransformUtility.WorldToScreenPoint(null,quit.transform.position);
        Vector2 backPoint=RectTransformUtility.WorldToScreenPoint(null,back.transform.position);
        yield return MouseAt(backPoint);Check(back.GetComponentInChildren<TMP_Text>().color==(Color)new Color32(0xE8,0xB4,0x5A,255),"Actual mouse hover selects Back at moved position");
        yield return MouseAt(quitPoint);Check(quit.GetComponentInChildren<TMP_Text>().color==(Color)new Color32(0xE8,0xB4,0x5A,255),"Actual mouse hover selects Quit at moved position");
        int clicked=0;quit.onClick.AddListener(()=>clicked++);yield return MouseAt(quitPoint,true);Check(clicked==1,"Actual mouse click hits moved Quit button (Editor only)");
        yield return MouseAt(backPoint,true);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Mouse Back to Menu");Log("PASS actual mouse Back click returned to menu");
        SceneLoader.Load("03_EndCard");yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,8,"B for skip path");yield return 1f;yield return Tap(Key.Escape);
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive,8,"B skip");yield return 1f;
        root=GameObject.Find("EndCardButtons").GetComponent<RectTransform>();Check(root.anchoredPosition==natural,"Natural and skipped B5 share identical menu position");
        Capture("10_endcard_skip");InspectEndCard();
        yield return Tap(Key.DownArrow);yield return Tap(Key.UpArrow);yield return Tap(Key.Enter);
        yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Keyboard Enter Back to Menu");Log("PASS keyboard selection and Enter return to menu");
    }
    public static void InspectEndCard()
    {
        var root=GameObject.Find("EndCardButtons").GetComponent<RectTransform>();
        Log("EndCard root "+root.anchoredPosition);
        foreach(var text in root.GetComponentsInChildren<TMP_Text>()) {text.ForceMeshUpdate();var b=text.textBounds;Log(text.text+" glyphWorldMin="+text.rectTransform.TransformPoint(b.min)+" max="+text.rectTransform.TransformPoint(b.max));}
        foreach(var button in root.GetComponentsInChildren<Button>())
        {
            var rect=button.GetComponent<RectTransform>();Vector2 screen=RectTransformUtility.WorldToScreenPoint(null,rect.position);
            var data=new PointerEventData(EventSystem.current){position=screen};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
            Check(hits.Any(h=>h.gameObject==button.gameObject),"UI raycast hits moved "+button.name+" at "+screen);
        }
    }
}


