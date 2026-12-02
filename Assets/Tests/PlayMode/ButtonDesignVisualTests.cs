using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class ButtonDesignVisualTests
    {
        [UnityTest] public IEnumerator CaptureButtonRolesInRealScreens()
        {
            if(Application.isBatchMode)Assert.Ignore("Requires interactive Game View");
            Assert.That(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY"),Is.Not.Null.And.Not.Empty);
#if UNITY_EDITOR
            float volume=AudioListener.volume;AudioListener.volume=0;
            var type=System.Type.GetType("UnityEditor.GameView,UnityEditor");
            var view=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            view.position=new Rect(40,40,1280,742);view.ShowUtility();
            type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,0);
            float original=HudViewSettings.UiScale;bool hadUi=PlayerPrefs.HasKey("IL6.UiScale");
            try
            {
                SaveLoad.SelectSlot(1);SaveLoad.Save(new SaveFileV1{currentDay=9,storyTutorialComplete=true});
                SaveLoad.SelectSlot(2);SaveLoad.Clear();
                SaveLoad.SelectSlot(3);SaveLoad.Save(new SaveFileV1{currentDay=3,storyTutorialComplete=true});SaveLoad.SelectSlot(1);
                BootController.SkipLobbyOnce=false;yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
                var lobby=Object.FindFirstObjectByType<LobbyController>();Assert.That(lobby,Is.Not.Null);
                Assert.That(lobby.Screen,Is.EqualTo(LobbyScreen.Main));Assert.That(lobby.Logo,Is.Not.Null);
                foreach(float scale in new[]{1f,.8f})foreach(int width in new[]{960,1280})
                {
                    HudViewSettings.UiScale=scale;view.position=new Rect(40,40,width,width*9/16+22);view.Focus();Screen.SetResolution(width,width*9/16,false);
                    lobby.BackToMain();
                    yield return new WaitForSecondsRealtime(.3f);yield return new WaitForEndOfFrame();
                    Capture($"buttons-main-{width}-{Mathf.RoundToInt(scale*100)}");
                    lobby.ShowContinueSlots();yield return new WaitForSecondsRealtime(.2f);yield return new WaitForEndOfFrame();
                    Capture($"buttons-slots-{width}-{Mathf.RoundToInt(scale*100)}");
                }
                lobby.BackToMain();lobby.ShowNewSlots();
                yield return new WaitForSecondsRealtime(.2f);yield return new WaitForEndOfFrame();Capture("buttons-new");
                lobby.RequestNew(1);yield return new WaitForSecondsRealtime(.2f);yield return new WaitForEndOfFrame();
                Assert.That(lobby.PendingOverwriteSlot,Is.EqualTo(1));
                var modal=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"buttons-confirm.png"),modal.EncodeToPNG());Object.Destroy(modal);lobby.CancelOverwrite();
                foreach(UiButtonRole role in System.Enum.GetValues(typeof(UiButtonRole)))Assert.That(GeneratedButtonSkin.Texture(role),Is.Not.Null);
                yield return SceneManager.LoadSceneAsync("SnowfieldScene");yield return new WaitForSecondsRealtime(1);
                var hud=Object.FindFirstObjectByType<SimpleHud>();var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                typeof(SimpleHud).GetMethod("PrepareHudPreview",flags).Invoke(hud,null);hud.Player.enabled=false;hud.Attacker.enabled=false;
                HudViewSettings.UiScale=1;yield return new WaitForEndOfFrame();Capture("buttons-hud");
                typeof(SimpleHud).GetMethod("ToggleMenu",flags).Invoke(hud,null);yield return new WaitForEndOfFrame();Capture("buttons-menu");
                typeof(SimpleHud).GetMethod("ToggleMenu",flags).Invoke(hud,null);
                typeof(SimpleHud).GetField("_buildCatalogOpen",flags).SetValue(hud,true);typeof(SimpleHud).GetMethod("BeginBuildPause",flags).Invoke(hud,null);
                yield return new WaitForEndOfFrame();Capture("buttons-build");
                Assert.That(AudioListener.volume,Is.Zero);
            }
            finally
            {
                HudViewSettings.UiScale=original;if(!hadUi)PlayerPrefs.DeleteKey("IL6.UiScale");PlayerPrefs.Save();view.Close();
                Music.Stop();foreach(var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();AudioListener.volume=volume;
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
