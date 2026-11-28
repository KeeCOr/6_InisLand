using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class AutomaticLoadingVisualTests
    {
        [UnityTest] public IEnumerator CaptureAutomaticFadeAndVillageEntry()
        {
            if(Application.isBatchMode)Assert.Ignore("Requires native Game View");
            if(string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY")))Assert.Ignore("Requires isolated saves");
#if UNITY_EDITOR
            float volume=AudioListener.volume;AudioListener.volume=0;
            var type=System.Type.GetType("UnityEditor.GameView,UnityEditor");var view=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            view.position=new Rect(40,40,1280,742);view.ShowUtility();
            type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,0);
            try
            {
                Time.timeScale=1;SaveLoad.SelectSlot(3);SaveLoad.Clear();BootController.SkipLobbyOnce=false;
                yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
                Object.FindFirstObjectByType<LobbyController>().RequestNew(3);
                float deadline=Time.realtimeSinceStartup+8;
                while(Object.FindFirstObjectByType<NewAdventureLoading>()==null && Time.realtimeSinceStartup<deadline)yield return null;
                var loading=Object.FindFirstObjectByType<NewAdventureLoading>();Assert.That(loading,Is.Not.Null);
                while(loading.CoverOpacity>.001f)yield return null;
                yield return new WaitForEndOfFrame();Capture("auto-loading-clear-1280");
                while(loading.CurrentCard==0 && loading.CoverOpacity<.35f)yield return null;
                Assert.That(loading.CurrentCard,Is.Zero);Assert.That(loading.CoverOpacity,Is.LessThan(.8f));
                yield return new WaitForEndOfFrame();Capture("auto-loading-fade-1280");
                while(loading.CurrentCard<1 || loading.CoverOpacity>.001f)yield return null;
                view.position=new Rect(40,40,960,562);view.Focus();
                yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();Capture("auto-loading-clear-960");
                deadline=Time.realtimeSinceStartup+30;
                while(SceneManager.GetActiveScene().name!="SnowfieldScene" && Time.realtimeSinceStartup<deadline)yield return null;
                Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("SnowfieldScene"));
                yield return new WaitForSecondsRealtime(1);yield return new WaitForEndOfFrame();Capture("auto-loading-village-960");
                Assert.That(Object.FindFirstObjectByType<LoadingEntryFade>(),Is.Null);Assert.That(AudioListener.volume,Is.Zero);
                yield return SceneManager.LoadSceneAsync("BootScene");
            }
            finally
            {
                Music.Stop();foreach(var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();
                AudioListener.volume=volume;view.Close();Time.timeScale=1;InputReader.HudBlocked=false;SaveLoad.SelectSlot(1);
            }
#endif
        }
        private static void Capture(string name)
        {
            var image=ScreenCapture.CaptureScreenshotAsTexture();Assert.That(image,Is.Not.Null);
            File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),name+".png"),image.EncodeToPNG());Object.Destroy(image);
        }
    }
}
