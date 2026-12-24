using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.IO;
[InitializeOnLoad]
public static class ReleaseWalkTemp
{
    static int step = -1;
    static double next;
    static float x;
    static ReleaseWalkTemp() { EditorApplication.update += Tick; }
    public static void Begin() { step = 0; }
    static void Tick()
    {
        if(step<0 || !EditorApplication.isPlaying || EditorApplication.timeSinceStartup<next) return;
        if(step==0){SceneLoader.Load("01_Home");step=1;return;}
        var p=Object.FindFirstObjectByType<PlayerController>();
        var anchor=GameObject.Find("AtticLanding");
        if(!p||!p.enabled||!anchor)return;
        if(step==1){p.PlaceOnGround(anchor.transform);Object.FindFirstObjectByType<AtticCameraZone>().LatchAttic();next=EditorApplication.timeSinceStartup+.5;step=2;return;}
        if(step==2){x=p.transform.position.x;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(Key.LeftShift,Key.D));next=EditorApplication.timeSinceStartup+.75;step=3;return;}
        float dx=p.transform.position.x-x;
        bool ok=dx>.4f&&dx<.8f&&p.IsGrounded&&p.IsWalking;
        InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());
        File.WriteAllText(@"\\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\ForDesignScreenshot\2026-11-15_AtticBaseline_EndCard_Release\after\slow_walk_checks.txt",(ok?"PASS":"FAIL")+" Shift+D dx="+dx+" grounded="+p.IsGrounded+" walking="+p.IsWalking+" y="+p.transform.position.y);
        step=-1;EditorApplication.isPlaying=false;
    }
}
