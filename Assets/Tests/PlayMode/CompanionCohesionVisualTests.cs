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
    public class CompanionCohesionVisualTests
    {
        [UnityTest] public IEnumerator CompareTheHeroWithEveryRoleAndAnimationFamily()
        {
            if(Application.isBatchMode)Assert.Ignore("Requires native Game View");
            Assert.That(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY"),Is.Not.Null.And.Not.Empty);
#if UNITY_EDITOR
            float volume=AudioListener.volume;AudioListener.volume=0;
            var type=System.Type.GetType("UnityEditor.GameView,UnityEditor");var view=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            view.position=new Rect(40,40,1600,922);view.ShowUtility();
            type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,0);
            try
            {
                Time.timeScale=1;BootController.SkipLobbyOnce=false;
                yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
                yield return SceneManager.LoadSceneAsync("SnowfieldScene");yield return new WaitForSecondsRealtime(1);
                var hud=Object.FindFirstObjectByType<SimpleHud>();
                typeof(SimpleHud).GetMethod("PrepareHudPreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
                foreach(var spawner in Object.FindObjectsByType<ProceduralSpawner>(FindObjectsSortMode.None))spawner.enabled=false;
                hud.Player.enabled=false;hud.Attacker.enabled=false;hud.enabled=false;
                hud.Player.gameObject.SetActive(false);
                var camera=Camera.main;var follow=camera.GetComponent<CameraFollow>();if(follow!=null)follow.enabled=false;
                camera.transform.position=new Vector3(300,300.5f,-10);camera.orthographicSize=2.15f;
                string[] roles={"hero_axe","hunter","warrior","farmer","cook","hero_axe","healer","aunt","uncle","child"};
                var renderers=new List<SpriteRenderer>();
                for(int i=0;i<roles.Length;i++)
                {
                    var go=new GameObject("Art comparison "+roles[i]);go.transform.position=new Vector3(297.3f+(i%5)*1.35f,301.1f-(i/5)*2.2f);
                    go.transform.localScale=roles[i]=="hero_axe"?hud.Player.transform.localScale:SpriteBank.CompanionScaleForRole(roles[i]);
                    var renderer=go.AddComponent<SpriteRenderer>();ActorSnowPresentation.Attach(renderer);renderers.Add(renderer);
                }
                foreach(string state in new[]{"front","back","side","walk0","walk1","attackStart","attackLoop","attackEnd"})
                {
                    for(int i=0;i<roles.Length;i++)
                    {
                        string key=roles[i];Sprite sprite=state switch
                        {
                            "front"=>DirectionalCharacterVisual.DirectionSprite(key,CharacterFacing.Front),
                            "back"=>DirectionalCharacterVisual.DirectionSprite(key,CharacterFacing.Back),
                            "side"=>key=="hero_axe"?DirectionalCharacterVisual.HeroSideIdle(key):SpriteBank.CompanionSpriteForRole(key),
                            "walk0"=>DirectionalCharacterVisual.WalkSprite(key,CharacterFacing.Right,0),
                            "walk1"=>DirectionalCharacterVisual.WalkSprite(key,CharacterFacing.Right,1),
                            _=>CharacterActionVisual.Frame(key,CharacterFacing.Right,state=="attackStart"?ActionPhase.Start:state=="attackLoop"?ActionPhase.Loop:ActionPhase.End)
                        };
                        Assert.That(sprite,Is.Not.Null,key+"/"+state);renderers[i].sprite=sprite;
                    }
                    yield return new WaitForSecondsRealtime(.12f);yield return new WaitForEndOfFrame();
                    var image=ScreenCapture.CaptureScreenshotAsTexture();Assert.That(image,Is.Not.Null);
                    File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"companion-cohesion-"+state+".png"),image.EncodeToPNG());Object.Destroy(image);
                }
                Assert.That(AudioListener.volume,Is.Zero);yield return SceneManager.LoadSceneAsync("BootScene");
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
