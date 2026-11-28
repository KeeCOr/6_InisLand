using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class CompanionIdleWorkVisualTests
    {
        [UnityTest] public IEnumerator IdleWorkThenRecallInTheSnowfield()
        {
            if(Application.isBatchMode)Assert.Ignore("Requires native Game View");
            Assert.That(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY"),Is.Not.Null.And.Not.Empty);
#if UNITY_EDITOR
            float volume=AudioListener.volume;AudioListener.volume=0;
            var type=System.Type.GetType("UnityEditor.GameView,UnityEditor");var view=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            view.position=new Rect(40,40,1280,742);view.ShowUtility();
            type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,0);
            try
            {
                Time.timeScale=1;BootController.SkipLobbyOnce=false;
                yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
                yield return SceneManager.LoadSceneAsync("SnowfieldScene");yield return new WaitForSecondsRealtime(1);
                var hud=Object.FindFirstObjectByType<SimpleHud>();
                typeof(SimpleHud).GetMethod("PrepareHudPreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                foreach(var spawner in Object.FindObjectsByType<ProceduralSpawner>(FindObjectsSortMode.None))spawner.enabled=false;
                hud.Player.enabled=true;hud.Attacker.enabled=false;hud.enabled=false;
                var input=hud.Player.GetComponent<InputReader>();input.enabled=false;
                var axis=typeof(InputReader).GetField("<MoveAxis>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic);axis.SetValue(input,Vector2.zero);
                GameSession.Instance.Cycle.Restore(new DayNightSnapshot{phase=Phase.Day});
                hud.Player.transform.position=new Vector3(300,298,0);hud.Player.GetComponent<Rigidbody2D>().velocity=Vector2.zero;
                var playerBody=hud.Player.GetComponent<Rigidbody2D>();playerBody.constraints=RigidbodyConstraints2D.FreezeAll;
                var camera=Camera.main;var follow=camera.GetComponent<CameraFollow>();if(follow!=null)follow.enabled=false;
                camera.transform.position=new Vector3(300,299,-10);camera.orthographicSize=4.1f;
                var create=typeof(ProceduralSpawner).GetMethod("CreateTree",BindingFlags.NonPublic|BindingFlags.Static);
                create.Invoke(null,new object[]{297f,300f});create.Invoke(null,new object[]{303f,300f});
                var companions=new Companion[3];
                for(int i=0;i<3;i++)
                {
                    var go=new GameObject("Idle worker "+i);go.transform.position=new Vector3(298+i*2,297,0);
                    string role=i==2?"Hunter":"Farmer";
                    go.transform.localScale=SpriteBank.CompanionScaleForRole(role);
                    var sr=go.AddComponent<SpriteRenderer>();sr.sprite=SpriteBank.CompanionSpriteForRole(role);
                    go.AddComponent<DirectionalCharacterVisual>().Configure(role);go.AddComponent<CharacterActionVisual>();ActorSnowPresentation.Attach(sr);
                    var c=go.AddComponent<Companion>();c.Player=hud.Player.transform;c.IsCombat=i==2;companions[i]=c;
                }
                var preyGo=new GameObject("Idle hunting prey");preyGo.transform.position=new Vector3(302,296,0);
                preyGo.AddComponent<SpriteRenderer>().sprite=SpriteBank.Deer();var prey=preyGo.AddComponent<DeerAi>();prey.InitHp(100);prey.enabled=false;
                yield return new WaitForSeconds(3f);
                yield return new WaitForEndOfFrame();Capture("idle-work-diagnostic");
                Debug.Log("IDLE DIAGNOSTIC phase="+GameSession.Instance.Cycle.Phase+" blocked="+InputReader.HudBlocked+" scale="+Time.timeScale+" player="+hud.Player.transform.position+" velocity="+hud.Player.GetComponent<Rigidbody2D>().velocity);
                foreach(var c in companions)Debug.Log("IDLE ALLY mode="+c.CurrentMode+" pos="+c.transform.position+" idle="+typeof(Companion).GetField("_idleSeconds",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(c)+" target="+c.Target);
                Assert.That(companions[0].CurrentMode,Is.EqualTo(Companion.Mode.Working));
                Assert.That(companions[1].CurrentMode,Is.EqualTo(Companion.Mode.Working));
                yield return new WaitForEndOfFrame();Capture("idle-work-active");
                playerBody.constraints=RigidbodyConstraints2D.FreezeRotation;axis.SetValue(input,Vector2.down);
                yield return new WaitForFixedUpdate();yield return new WaitForFixedUpdate();
                Assert.That(companions[0].Target,Is.Null);Assert.That(companions[1].Target,Is.Null);
                yield return new WaitForEndOfFrame();Capture("idle-work-recall");
                Assert.That(AudioListener.volume,Is.Zero);yield return SceneManager.LoadSceneAsync("BootScene");
            }
            finally
            {
                Music.Stop();foreach(var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();
                AudioListener.volume=volume;view.Close();Time.timeScale=1;InputReader.HudBlocked=false;
            }
#endif
        }
        private static void Capture(string name)
        {var image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),name+".png"),image.EncodeToPNG());Object.Destroy(image);}
    }
}
