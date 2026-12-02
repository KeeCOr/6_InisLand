using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class SnowVisibilityVisualTests
    {
        [UnityTest] public IEnumerator SnowRemainsVisibleAcrossZoomLevels()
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
                hud.Player.enabled=false;hud.Attacker.enabled=false;hud.enabled=false;
                var camera=Camera.main;var follow=camera.GetComponent<CameraFollow>();if(follow!=null)follow.enabled=false;
                camera.transform.position=new Vector3(300,301.4f,-10);camera.orthographicSize=4.1f;
                var create=typeof(ProceduralSpawner).GetMethod("CreateTree",BindingFlags.NonPublic|BindingFlags.Static);
                int[] variants={7,9,10,11};
                for(int i=0;i<variants.Length;i++)
                {
                    var tree=(GameObject)create.Invoke(null,new object[]{294.6f+i*3.6f,300f});
                    var renderer=tree.GetComponent<SpriteRenderer>();
                    TreeVisualStyle.Apply(renderer,variants[i]);
                    Assert.That(renderer.sprite.name,Is.EqualTo(new[]{"cedar","cedar_young","cedar_broad","cedar_sparse"}[i]));
                    Assert.That(tree.GetComponent<CircleCollider2D>().radius,Is.EqualTo(.16f));
                }
                hud.Player.transform.position=new Vector3(300f,298.3f,0);Physics2D.SyncTransforms();
                yield return new WaitForSecondsRealtime(.5f);yield return new WaitForEndOfFrame();
                var image=ScreenCapture.CaptureScreenshotAsTexture();Assert.That(image,Is.Not.Null);
                File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"snow-visible-world.png"),image.EncodeToPNG());Object.Destroy(image);
                camera.orthographicSize=8;yield return new WaitForSecondsRealtime(.5f);yield return new WaitForEndOfFrame();
                image=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"snow-visible-zoom8.png"),image.EncodeToPNG());Object.Destroy(image);
                Assert.That(AudioListener.volume,Is.Zero);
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
