using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class AutomaticLoadingTests
    {
        [UnityTest] public IEnumerator StoryAdvancesAndEntersVillageWithoutInputWhilePaused()
        {
            if(string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY")))Assert.Ignore("Requires isolated saves");
            SaveLoad.SelectSlot(3);SaveLoad.Clear();Time.timeScale=1;BootController.SkipLobbyOnce=false;
            yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
            Object.FindFirstObjectByType<LobbyController>().RequestNew(3);
            float deadline=Time.realtimeSinceStartup+8;
            while(Object.FindFirstObjectByType<NewAdventureLoading>()==null && Time.realtimeSinceStartup<deadline)yield return null;
            var loading=Object.FindFirstObjectByType<NewAdventureLoading>();Assert.That(loading,Is.Not.Null);
            Time.timeScale=0;
            yield return new WaitForSecondsRealtime(7);
            Assert.That(loading.CurrentCard,Is.GreaterThan(0),"Story must advance without Next or Enter, even with the game clock paused");
            deadline=Time.realtimeSinceStartup+28;
            while(SceneManager.GetActiveScene().name!="SnowfieldScene" && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("SnowfieldScene"));
            Assert.That(GameSession.Instance.StoryIntroSeen,Is.True);Assert.That(GameSession.Instance.StoryVillageRuined,Is.True);
            Assert.That(SaveLoad.LoadSlot(3).storyIntroSeen,Is.True);
            Time.timeScale=0;yield return new WaitForSecondsRealtime(1);
            Assert.That(Object.FindFirstObjectByType<LoadingEntryFade>(),Is.Null,"Entry fade must finish while tutorial/game time is paused");
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            var loading=Object.FindFirstObjectByType<NewAdventureLoading>();
            if(loading!=null){for(int i=0;i<4;i++)loading.Advance();yield return new WaitForSecondsRealtime(1.5f);}
            Time.timeScale=1;InputReader.HudBlocked=false;
            yield return SceneManager.LoadSceneAsync("BootScene");SaveLoad.SelectSlot(3);SaveLoad.Clear();SaveLoad.SelectSlot(1);
        }
    }
}
