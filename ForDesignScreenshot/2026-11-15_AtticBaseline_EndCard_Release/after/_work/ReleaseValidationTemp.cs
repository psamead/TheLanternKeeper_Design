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
public static class ReleaseValidationTemp
{
    public const string Output = @"\\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\ForDesignScreenshot\2026-11-15_AtticBaseline_EndCard_Release\after";
    static readonly Stack<IEnumerator> routines = new Stack<IEnumerator>();
    static RecorderController recorder;
    public static string Status = "Idle";
    static string logFile;
    static double waitUntil;
    static int transitions;
    static bool auditB5;
    static int b5Samples;
    static bool wasPlayingB5;
    static Rect lastB5Rect;
    static PlayerController Player => Object.FindFirstObjectByType<PlayerController>();
    static GameState State => GameState.Instance;
    static StoryboardPlayer Story => Object.FindFirstObjectByType<StoryboardPlayer>();
    static ReleaseValidationTemp() { EditorApplication.update += Tick; }
    static void Tick()
    {
        if (auditB5 && EditorApplication.isPlaying && Story)
        {
            var s=Story;
            if(s.CurrentFrameIndex==4)
            {
                b5Samples++;
                if(s.blackFade.alpha>0.001f) {auditB5=false; throw new Exception("B5 black flash");}
                if(wasPlayingB5 && !s.IsPlaying)
                    Log("B5 finish rect before="+lastB5Rect+" after="+s.CurrentFrameImage.uvRect+" black="+s.blackFade.alpha);
                lastB5Rect=s.CurrentFrameImage.uvRect; wasPlayingB5=s.IsPlaying;
            }
        }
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
    public static void StartBaseline() => Begin("baseline", Baseline());
    public static void StartAfter() => Begin("after_baseline", After());
    static IEnumerator After()
    {
        yield return Home();
        Check(Player.PlaceOnGround(GameObject.Find("AtticLanding").transform), "Raised placement");
        Object.FindFirstObjectByType<AtticCameraZone>().LatchAttic();yield return 2f;Measure("attic_after");
    }
    static IEnumerator Baseline()
    {
        yield return Home();
        Check(Player.PlaceOnGround(GameObject.Find("AtticLanding").transform), "Baseline placement");
        Object.FindFirstObjectByType<AtticCameraZone>().LatchAttic();
        StartRecording(); yield return 2f;
        Measure("attic_before"); StopRecording();
    }
    static void Measure(string name)
    {
        var cam=Camera.main;
        Log(name+" root="+Player.transform.position.ToString("F5")+" camera="+cam.transform.position.ToString("F5")+" size="+cam.orthographicSize+" grounded="+Player.IsGrounded);
        foreach(var sr in Player.GetComponentsInChildren<SpriteRenderer>())
            if(sr.name.ToLower().Contains("foot")||sr.name.ToLower().Contains("boot"))
                Log(sr.name+" bounds="+sr.bounds+" viewportMin="+cam.WorldToViewportPoint(sr.bounds.min).ToString("F5"));
        foreach(var c in Player.GetComponents<Collider2D>()) Log("Collider feet="+c.bounds.min.y.ToString("F5"));
        Capture(name);
    }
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
        yield return Home();
        for(int i=0;i<2;i++)
        {
            yield return Drive(-2.65f);yield return Tap(Key.E);
            yield return Drive(-.2f,true);yield return Drive(2.8f);yield return Tap(Key.E);
            yield return Drive(.1f);yield return Drive(-3f,true);yield return Drive(-4.7f);
        }
        Stage(GameState.FirstBellStage.Unexplored,"Actual repeated walking through both zones before pickup rejected");
        Check(!Hint("BrokenLadderFixedHint")&&!Hint("PressEFixedHint")&&!State.MemoryLayer&&!LanternSwitch.Instance.HasSwitchedOnce,"Only pickup prompt; premature E has no bell or layer change");
        yield return Drive(-3f); yield return Tap(Key.T);
        yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"A starts");yield return 1f;
        Check(!State.RecordExploration(true,Player),"State gate denies exploration during A");
        Keys(Key.E,Key.Escape);yield return .15f;Keys(Key.E);
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive&&State.StoryACompleted,8,"Skipped A returns");yield return .5f;
        Stage(GameState.FirstBellStage.Unexplored,"Skip A does not grant exploration");
        Check(Mathf.Abs(Player.transform.position.x+4.7f)<.05f && Player.IsGrounded,"Skip A returns grounded at door: "+Player.transform.position);
        Check(!State.MemoryLayer&&!LanternSwitch.Instance.HasSwitchedOnce,"Held E across A exit is not replayed");
        Keys();yield return .2f;
        var child = new GameObject("ExtraPlayerCollider", typeof(BoxCollider2D));child.transform.SetParent(Player.transform,false);child.transform.localPosition=Vector3.up*.4f;child.GetComponent<BoxCollider2D>().size=Vector2.one*.2f;
        Place(2.8f);yield return .4f;Stage(GameState.FirstBellStage.Unexplored,"Out of order ladder with multiple colliders denied");
        child.transform.localPosition=new Vector3(5.8f,.4f);Place(-3f);yield return .4f;
        Stage(GameState.FirstBellStage.Discovered,"Fresh discovery grants first step only while ladder occupied by child");
        var child2=Object.Instantiate(child,Player.transform);yield return .4f;
        Stage(GameState.FirstBellStage.Discovered,"Another collider in occupied ladder does not grant inspection");
        child.transform.localPosition=Vector3.up*.4f;child2.transform.localPosition=Vector3.up*.6f;Place(-4.7f);yield return .4f;
        Keys(Key.E);yield return .3f;Place(2.8f);yield return .6f;
        Stage(GameState.FirstBellStage.Inspected,"Fresh ladder visit completes ordered exploration");
        Check(!LanternSwitch.Instance.HasSwitchedOnce,"E held across exploration unlock does not ring");
        Object.Destroy(child);Object.Destroy(child2);Keys();yield return .2f;
        yield return RingAndLand();
        yield return AtticEdges();
        yield return Tap(Key.Escape);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Reset menu");
        yield return Home();Stage(GameState.FirstBellStage.Unexplored,"New session resets tutorial");
        Check(!State.HasLantern&&!State.StoryACompleted&&!State.TutorialExited,"New session resets pickup story and handoff");
        Check(Object.FindObjectsByType<BrokenLadderHintZone>(FindObjectsSortMode.None).All(z=>z.enabled&&z.GetComponent<Collider2D>().enabled),"Both exploration colliders restored in new session");
        Place(-3f);yield return .4f;yield return Tap(Key.T);yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"Advance path A");
        var story=Story;
        for(int i=0;i<4;i++){yield return 1.3f;yield return Tap(Key.Space);}
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive&&State.StoryACompleted,10,"Page advances return");
        Check(Player.IsGrounded&&Mathf.Abs(Player.transform.position.x+4.7f)<.05f,"Individual page advances return grounded at door");
        Stage(GameState.FirstBellStage.Unexplored,"Advance path preserves stage zero");
        yield return Tap(Key.Escape);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Finish edges at menu");
    }
    static IEnumerator RingAndLand()
    {
        transitions=0;State.OnWorldSwitched+=CountSwitch;
        yield return Tap(Key.E);
        Check(LanternSwitch.Instance.IsBellPlaying&&Player.ControlsLocked,"First E accepted and controls locked");
        Check(!LanternSwitch.Instance.RequestSwitch(),"Duplicate bell request rejected");
        double deadline=EditorApplication.timeSinceStartup+10;
        while(!State.MemoryLayer)
        {
            CheckSilent(Hint("BrokenLadderFixedHint")&&Hint("PressEFixedHint"),"Hints disappeared before complete bell");
            CheckSilent(!Object.FindFirstObjectByType<LadderAtticTransition>().GetComponent<Collider2D>().enabled,"Ladder armed during bell");
            if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Bell timeout");
            yield return null;
        }
        Check(Hint("BrokenLadderFixedHint")&&Hint("PressEFixedHint"),"Both hints retained through full bell; fade begins at world change");
        yield return Until(()=>State.TutorialExited,5,"Tutorial fade finishes");
        Check(!Hint("BrokenLadderFixedHint")&&!Hint("PressEFixedHint"),"Both hints deactivated after fade");
        Check(Object.FindObjectsByType<BrokenLadderHintZone>(FindObjectsInactive.Include,FindObjectsSortMode.None).All(z=>!z.enabled&&!z.GetComponent<Collider2D>().enabled),"Old zones and recording disabled");
        yield return Until(()=>Player.transform.position.y>2f&&!Player.ControlsLocked,8,"Waiting player automatically enters attic");
        Check(Player.IsGrounded&&Mathf.Abs(Player.transform.position.x-4.7f)<.06f,"Attic reveal finishes grounded at safe anchor: "+Player.transform.position);
        Check(transitions==1,"First E changed world exactly once");State.OnWorldSwitched-=CountSwitch;
    }
    static void CheckSilent(bool pass,string message){if(!pass)throw new Exception(message);}
    static IEnumerator AtticEdges()
    {
        var exit=GameObject.Find("EndTrigger_AtticWindow").GetComponent<Collider2D>();exit.gameObject.SetActive(false);
        // Window is temporarily disabled only in this isolated boundary test; full route uses it normally.
        yield return Drive(2.5f);
        Keys(Key.A);yield return 2f;Keys();yield return .3f;
        Check(Player.transform.position.x>2f&&Player.transform.position.y>2.6f,"Left wall and covered ladder gap contain sustained movement");
        Keys(Key.A,Key.Space);yield return 1f;Keys();yield return 1f;
        Check(Player.IsGrounded&&Player.transform.position.y>2.6f,"Jump against left ladder edge returns to attic floor");
        yield return Tap(Key.E);yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,8,"Attic Present");
        Check(!State.MemoryLayer&&Player.transform.position.y>2.6f,"Present layer retains attic floor");
        yield return Drive(9.3f);Keys(Key.D,Key.Space);yield return 1.5f;Keys(Key.D);yield return 1f;Keys();yield return 1f;
        Check(Player.IsGrounded&&Player.transform.position.x<10f&&Player.transform.position.y>2.6f,"Right boundary contains sustained run and jump");
        yield return Tap(Key.E);yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,8,"Attic Memory");
        Check(State.MemoryLayer&&Player.IsGrounded,"Memory layer retains grounded support");
        Check(Object.FindObjectsByType<BrokenLadderHintZone>(FindObjectsInactive.Include,FindObjectsSortMode.None).All(z=>!z.GetComponent<Collider2D>().enabled),"Later layer switches cannot restore spent zones");
        yield return Drive(4.7f);exit.gameObject.SetActive(true);Capture("edge_attic_safe");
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
        string dir=Path.Combine(Directory.GetCurrentDirectory(),"_CodexCaptures/2026-11-15_AtticBaseline_EndCard_Release");Directory.CreateDirectory(dir);
        var settings=ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie=ScriptableObject.CreateInstance<MovieRecorderSettings>();movie.name="FirstBellRoute";movie.Enabled=true;
        movie.EncoderSettings=new CoreEncoderSettings { Codec=CoreEncoderSettings.OutputCodec.MP4, EncodingQuality=CoreEncoderSettings.VideoEncodingQuality.High };
        movie.ImageInputSettings=new GameViewInputSettings { OutputWidth=1920,OutputHeight=1080 };
        movie.AudioInputSettings.PreserveAudio=true;movie.OutputFile=Path.Combine(dir,"B5_ContinuousFinish");
        settings.AddRecorderSettings(movie);settings.SetRecordModeToManual();settings.FrameRate=30;settings.CapFrameRate=true;
        recorder=new RecorderController(settings);recorder.PrepareRecording();recorder.StartRecording();Log("Recorder started with audio: "+movie.OutputFile);
    }
    public static void StopRecording(){if(recorder!=null){recorder.StopRecording();recorder=null;}}

    static IEnumerator Route()
    {
        Check(SceneManager.GetActiveScene().name=="00_StartMenu","Normal route starts at Menu");
        yield return 2f;yield return Tap(Key.Enter);
        yield return Until(()=>Player&&Player.enabled&&State,60,"Natural Prologue to Home");yield return 2f;

        Stage(GameState.FirstBellStage.Unexplored,"Fresh Home");yield return Drive(-3f);yield return Tap(Key.E);
        Stage(GameState.FirstBellStage.Unexplored,"Pickup zone before T does not count");Capture("01_before_pickup");yield return 2f;
        yield return Tap(Key.T);yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,5,"Natural A start");
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive&&State.StoryACompleted,45,"Natural A end");yield return 1f;
        Check(Player.IsGrounded&&Mathf.Abs(Player.transform.position.x+4.7f)<.05f,"Natural A grounded door return");
        Stage(GameState.FirstBellStage.Unexplored,"Natural A leaves exploration unstarted");Capture("02_door_return");yield return 1f;
        yield return Drive(-3f);Stage(GameState.FirstBellStage.Discovered,"New discovery visit");yield return 1f;
        yield return Drive(-2.65f);yield return Drive(-.2f,true);yield return Drive(2.8f);Stage(GameState.FirstBellStage.Inspected,"New ladder visit");
        yield return 2f;Capture("03_fixed_hints");yield return RingAndLand();Measure("04_attic_first_landing");
        yield return Drive(2.5f);Keys(Key.A);yield return 1f;Keys();yield return .4f;
        Keys(Key.A,Key.Space);yield return 1f;Keys();yield return 1f;
        Check(Player.IsGrounded&&Player.transform.position.y>2.6f,"Normal route left edge jump remains upstairs");
        yield return Tap(Key.E);yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,8,"Normal attic Present");
        yield return Drive(4.7f);yield return Tap(Key.E);yield return Until(()=>!LanternSwitch.Instance.IsBellPlaying,8,"Normal attic Memory");
        yield return Drive(7.3f);yield return Until(()=>SceneManager.GetActiveScene().name=="03_EndCard",12,"Normal window exit");
        yield return Until(()=>Story && Story.CurrentFrameIndex==4,50,"B5 begins");
        b5Samples=0;auditB5=true;StartRecording();
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive&&Object.FindFirstObjectByType<EndCardController>(),50,"Natural B5");yield return 5f;
        CheckEndAudio();Capture("05_endcard_dwell");yield return 3f;StopRecording();auditB5=false;Log("B5 visible continuity samples="+b5Samples);
        yield return Tap(Key.Enter);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"EndCard menu action");
        SceneLoader.Load("03_EndCard");yield return Until(()=>StoryboardPlayer.AnyPlaybackActive,8,"B skip test");yield return 1f;yield return Tap(Key.Escape);
        yield return Until(()=>!StoryboardPlayer.AnyPlaybackActive,8,"B skipped");yield return 2f;CheckEndAudio();
        yield return Tap(Key.DownArrow);yield return Tap(Key.Enter);yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Skip B Quit returns to menu");
    }
    public static void StartOptions() => Begin("endcard_options", Options());
    static IEnumerator Options()
    {
        for(int i=0;i<4;i++)
        {
            SceneLoader.Load("03_EndCard"); yield return Until(()=>Story&&Story.IsPlaying,8,"B loaded");yield return 1f;
            Keys(Key.Escape,Key.Enter);yield return .5f;
            Check(SceneManager.GetActiveScene().name=="03_EndCard"&&!Story.IsPlaying,"Held finish input cannot activate options");
            Check(Story.CurrentFrameIndex==4&&Story.blackFade.alpha==0f&&Story.captionGroup.alpha==1f,"Skip lands on visible captioned B5");
            Keys();yield return .5f;CheckEndAudio();
            if(i<2)
            {
                var button=GameObject.Find(i==0?"BackToMenuButton":"QuitButton");
                var screen=RectTransformUtility.WorldToScreenPoint(null,button.transform.position);
                InputSystem.QueueStateEvent(Mouse.current,new MouseState{position=screen});yield return .2f;
                InputSystem.QueueStateEvent(Mouse.current,new MouseState{position=screen}.WithButton(MouseButton.Left));yield return .15f;
                InputSystem.QueueStateEvent(Mouse.current,new MouseState{position=screen});
            }
            else { if(i==3) yield return Tap(Key.DownArrow); yield return Tap(Key.Enter); }
            yield return Until(()=>SceneManager.GetActiveScene().name=="00_StartMenu",8,"Option "+i+" returns menu");yield return .5f;
            Check(Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length==1&&Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length==1,"One listener and EventSystem after return "+i);
            yield return Home();
            Check(!State.HasLantern&&!State.MemoryLayer&&!State.StoryACompleted&&State.ExplorationStage==GameState.FirstBellStage.Unexplored,"Return "+i+" resets all session progress");
            yield return Tap(Key.Escape);yield return .5f;
        }
    }
    static void CheckEndAudio()
    {
        var sources=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        Check(sources.Count(s=>s.isPlaying&&s.clip&&s.clip.name.Contains("ArMorDu"))==1,"Exactly one continuing ArMorDu voice on B5");
        Check(sources.Any(s=>s.isPlaying&&s.clip&&s.clip.name=="AMB_Story_Wind_loop_v1"&&Mathf.Abs(s.volume-.4f)<.01f),"Independent wind remains at .4 on B5");
        Check(sources.Any(s=>s.isPlaying&&s.clip&&s.clip.name.Contains("ArMorDu")&&Mathf.Abs(s.volume-.6f)<.01f),"B5 music remains .6 instead of stopping");
    }
    static void CountSwitch(bool memory)=>transitions++;
}

