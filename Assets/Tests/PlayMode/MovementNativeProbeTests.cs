using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class MovementNativeProbeTests
    {
        [UnityTest] public IEnumerator RecordPlayerMovementThroughNewChunksAndFootstepReuse()
        {
            if(Application.isBatchMode)Assert.Ignore("Requires native rendered movement");
            Assert.That(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY"),Is.Not.Null.And.Not.Empty);
#if UNITY_EDITOR
            float volume=AudioListener.volume;AudioListener.volume=0;
            var type=System.Type.GetType("UnityEditor.GameView,UnityEditor");var view=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            view.position=new Rect(40,40,1280,742);view.ShowUtility();view.Focus();
            type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,0);
            try
            {
                Time.timeScale=1;BootController.SkipLobbyOnce=false;
                yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
                yield return SceneManager.LoadSceneAsync("SnowfieldScene");yield return new WaitForSecondsRealtime(1);
                var hud=Object.FindFirstObjectByType<SimpleHud>();typeof(SimpleHud).GetMethod("PrepareHudPreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                hud.Attacker.enabled=false;hud.enabled=false;GameSession.Instance.enabled=false;
                var player=hud.Player;var input=player.GetComponent<InputReader>();input.enabled=false;
                foreach(var collider in player.GetComponents<Collider2D>())collider.enabled=false;
                player.transform.position=new Vector3(150,150,0);
                var axis=typeof(InputReader).GetField("<MoveAxis>k__BackingField",BindingFlags.NonPublic|BindingFlags.Instance);
                var body=player.GetComponent<Rigidbody2D>();var spawner=Object.FindFirstObjectByType<ProceduralSpawner>();
                var visited=(HashSet<(int,int)>)typeof(ProceduralSpawner).GetField("_everVisited",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(spawner);
                yield return new WaitForSecondsRealtime(1);
                var reports=new List<string>();var textures=new HashSet<int>();
                foreach(var direction in new[]{Vector2.right,new Vector2(1,1).normalized})
                {
                    axis.SetValue(input,direction);var frames=new List<float>();float until=Time.realtimeSinceStartup+8;
                    float maximum=0,chunkMaximum=0;int previous=visited.Count,chunkFrames=0;
                    while(Time.realtimeSinceStartup<until)
                    {
                        yield return null;float ms=Time.unscaledDeltaTime*1000;frames.Add(ms);maximum=Mathf.Max(maximum,ms);
                        if(visited.Count>previous){chunkFrames++;chunkMaximum=Mathf.Max(chunkMaximum,ms);}previous=visited.Count;
                    }
                    Assert.That(body.velocity.magnitude,Is.EqualTo(BalanceConfig.Instance.PlayerMoveSpeed).Within(.01f));
                    foreach(var renderer in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                        if(renderer.name=="__snowpuff" && renderer.sprite!=null)textures.Add(renderer.sprite.texture.GetInstanceID());
                    frames.Sort();float sum=0;foreach(float ms in frames)sum+=ms;
                    reports.Add($"{{\"x\":{direction.x},\"y\":{direction.y},\"speed\":{body.velocity.magnitude},\"frames\":{frames.Count},\"mean_ms\":{sum/frames.Count},\"p95_ms\":{frames[Mathf.FloorToInt((frames.Count-1)*.95f)]},\"max_ms\":{maximum},\"new_chunk_frames\":{chunkFrames},\"new_chunk_max_ms\":{chunkMaximum}}}");
                }
                axis.SetValue(input,Vector2.zero);
                File.WriteAllText(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"movement-native-profile.json"),"{\"footstep_textures\":"+textures.Count+",\"phases\":["+string.Join(",",reports)+"]}");
                Assert.That(textures.Count,Is.EqualTo(1));Assert.That(AudioListener.volume,Is.Zero);Assert.That(Time.timeScale,Is.EqualTo(1));
                yield return SceneManager.LoadSceneAsync("BootScene");
            }
            finally
            {
                Music.Stop();foreach(var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();
                AudioListener.volume=volume;view.Close();Time.timeScale=1;InputReader.HudBlocked=false;
            }
#endif
        }
    }
}
