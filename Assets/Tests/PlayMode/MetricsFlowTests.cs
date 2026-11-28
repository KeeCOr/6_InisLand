using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace IL6.Tests
{
    public class MetricsFlowTests
    {
        GameObject owned;
        [UnityTest] public IEnumerator ActualResourceNightAndDeathTransitionsAreRecordedOnce()
        {
            AudioListener.volume=0;
            var args=Environment.GetCommandLineArgs();
            int option=Array.IndexOf(args,"-metrics-root");
            Assert.That(option,Is.GreaterThanOrEqualTo(0),"Requires isolated QA log root");
            Assert.That(Environment.GetEnvironmentVariable("IL6_TEST_SAVE_DIRECTORY"),Is.Not.Null.And.Not.Empty);
            Assert.That(GameSession.Instance,Is.Null);
            GameSession.IgnoreSaveOnce=true;
            owned=new GameObject("MetricsFixtureSession");
            var session=owned.AddComponent<GameSession>();
            yield return null;
            int before=session.Resources.Get(ResourceKind.Wood);
            session.Resources.Add(ResourceKind.Wood,7);
            Assert.That(session.Resources.Spend(ResourceKind.Wood,2),Is.True);
            Assert.That(session.Resources.Spend(ResourceKind.Wood,999999),Is.False);
            Assert.That(session.Resources.Get(ResourceKind.Wood),Is.EqualTo(before+5));
            session.Cycle.Restore(new DayNightSnapshot{day=1,phase=Phase.Evening,duration=1,elapsedInPhase=.9f});
            session.Cycle.Update(.2f);
            session.OnZombieKilled();
            session.Cycle.Restore(new DayNightSnapshot{day=1,phase=Phase.Night,duration=1,elapsedInPhase=.9f});
            session.Cycle.Update(.2f);
            session.Cycle.Restore(new DayNightSnapshot{day=2,phase=Phase.Evening,duration=1,elapsedInPhase=.9f});
            session.Cycle.Update(.2f);
            session.MarkPlayerDied(1);session.MarkPlayerDied(1);
            var folder=Path.Combine(args[option+1],"telemetry","game-06");
            Assert.That(Directory.Exists(folder),Is.True,"Actual game hooks create local telemetry");
            string[] lines;
            using(var stream=new FileStream(Directory.GetFiles(folder,"*.jsonl").Single(),FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
            using(var reader=new StreamReader(stream)) lines=reader.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"run_started\"")),Is.EqualTo(1));
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"resource_changed\"")),Is.EqualTo(2));
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"night_started\"")),Is.EqualTo(2));
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"night_resolved\"")),Is.EqualTo(2));
            Assert.That(lines.Single(x=>x.Contains("\"event_name\":\"night_resolved\"")&&x.Contains("\"survived\":true")),Does.Contain("\"kills\":1"));
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"night_resolved\"")&&x.Contains("\"survived\":false")),Is.EqualTo(1));
            Assert.That(lines.Count(x=>x.Contains("\"event_name\":\"run_ended\"")),Is.EqualTo(1));
            Assert.That(lines.Single(x=>x.Contains("\"event_name\":\"run_ended\"")),Does.Contain("\"outcome\":\"loss\""));
            Assert.That(lines.All(x=>x.Contains("\"actor_type\":\"automation\"")&&x.Contains("\"environment\":\"qa\"")),Is.True);
        }
        [TearDown] public void Cleanup(){if(owned!=null)UnityEngine.Object.DestroyImmediate(owned);Time.timeScale=1;}
    }
}
