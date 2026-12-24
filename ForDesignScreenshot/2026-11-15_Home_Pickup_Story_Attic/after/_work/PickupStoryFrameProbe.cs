using System.IO;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
public sealed class PickupStoryFrameProbe:MonoBehaviour
{
    public string output;
    readonly System.Text.StringBuilder rows=new System.Text.StringBuilder("frame,time,storyPage,storyElapsed,storyPlaying,storyBlack,storyImageEnabled,captionAlpha,x,y,grounded,locked,atticBlack,stage,memory,musicSample,musicVolume,wavesVolume,windVolume\n");
    void LateUpdate()
    {
        var p=GetComponent<PlayerController>();var s=Object.FindFirstObjectByType<StoryboardPlayer>();
        var fade=GameObject.Find("AtticTransitionCanvas");var cg=fade?fade.GetComponentInChildren<CanvasGroup>():null;
        var sources=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        var music=sources.FirstOrDefault(a=>a.isPlaying&&a.clip&&a.clip.name.Contains("ArMorDu"));
        float Volume(string name)=>sources.Where(a=>a.isPlaying&&a.clip&&a.clip.name.Contains(name)).Sum(a=>a.volume);
        rows.AppendLine($"{Time.frameCount},{Time.time:F4},{(s?s.CurrentFrameIndex:-1)},{(s?s.CurrentFrameElapsed:0):F3},{StoryboardPlayer.AnyPlaybackActive},{(s?s.blackFade.alpha:0):F4},{(s&&s.CurrentFrameImage?s.CurrentFrameImage.enabled:false)},{(s?s.captionGroup.alpha:0):F3},{transform.position.x:F4},{transform.position.y:F4},{p.IsGrounded},{p.ControlsLocked},{(cg?cg.alpha:0):F4},{GameState.Instance.ExplorationStage},{GameState.Instance.MemoryLayer},{(music?music.timeSamples:0)},{(music?music.volume:0):F3},{Volume("Story_Waves"):F3},{Volume("Story_Wind"):F3}");
    }
    void OnDestroy(){if(!string.IsNullOrEmpty(output)){Directory.CreateDirectory(Path.GetDirectoryName(output));File.WriteAllText(output,rows.ToString());}}
}
