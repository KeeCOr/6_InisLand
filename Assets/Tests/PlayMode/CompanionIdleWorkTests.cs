using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class CompanionIdleWorkTests
    {
        private GameObject _root;private Rigidbody2D _player;
        private static readonly MethodInfo Step=typeof(Companion).GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic);
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1;InputReader.HudBlocked=false;
            yield return SceneManager.LoadSceneAsync("BootScene");yield return null;
            yield return SceneManager.LoadSceneAsync("SnowfieldScene");yield return null;
            var hud=Object.FindFirstObjectByType<SimpleHud>();
            typeof(SimpleHud).GetMethod("PrepareHudPreview",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(hud,null);
            hud.enabled=false;hud.Player.enabled=false;hud.Attacker.enabled=false;
            GameSession.Instance.Cycle.Restore(new DayNightSnapshot{day=1,phase=Phase.Day});
            _root=new GameObject("Idle work test");
            var player=Make("player",Vector3.zero);_player=player.AddComponent<Rigidbody2D>();_player.gravityScale=0;
        }
        private GameObject Make(string name,Vector3 offset)
        {var go=new GameObject(name);go.transform.SetParent(_root.transform);go.transform.position=new Vector3(8000,8000)+offset;return go;}
        private Companion Ally(Vector3 offset)
        {var c=Make("ally",offset).AddComponent<Companion>();c.enabled=false;c.Player=_player.transform;c.IsCombat=false;return c;}
        private Gatherable Tree(Vector3 offset)
        {var g=Make("tree",offset).AddComponent<Gatherable>();g.DurationSec=.8f;g.EnsureTreeHealth();return g;}
        private static void Tick(Companion c,int count=100){for(int i=0;i<count;i++)Step.Invoke(c,null);}
        [UnityTest] public IEnumerator IdleCompanionsChooseSeparateResourcesThenRecallOnMovement()
        {
            var a=Ally(Vector3.right);var b=Ally(Vector3.left);var t=Tree(Vector3.right*2);var u=Tree(Vector3.left*2);
            Tick(a,10);Assert.That(a.Target,Is.Null,"Brief stops should not start work");
            Tick(a);Tick(b);
            Assert.That(a.CurrentMode,Is.EqualTo(Companion.Mode.Working));Assert.That(b.CurrentMode,Is.EqualTo(Companion.Mode.Working));
            Assert.That(a.Target,Is.Not.EqualTo(b.Target));
            _player.velocity=Vector2.right*5;Tick(a,1);Tick(b,1);
            Assert.That(a.Target,Is.Null);Assert.That(b.Target,Is.Null);
            Assert.That(a.CurrentMode,Is.EqualTo(Companion.Mode.Follow));yield return null;
        }
        [UnityTest] public IEnumerator IdleWorkerDamagesTreeAndPreservesManualAssignments()
        {
            var a=Ally(Vector3.right);var t=Tree(Vector3.right*1.2f);Tick(a);
            Assert.That(t.EnsureTreeHealth().CurrentHp,Is.LessThan(t.EnsureTreeHealth().MaxHp));
            _player.velocity=Vector2.right;Tick(a,1);a.AssignGather(t);Tick(a,1);
            Assert.That(a.Target,Is.EqualTo(t),"Explicit work retains the existing distance leash");yield return null;
        }
        [UnityTest] public IEnumerator NightHoldAndFullStoresDoNotStartAutomaticWork()
        {
            var a=Ally(Vector3.right);Tree(Vector3.right*2);
            a.SetStance(Companion.Stance.Hold);Tick(a);Assert.That(a.Target,Is.Null);
            a.SetStance(Companion.Stance.Follow);GameSession.Instance.Cycle.Restore(new DayNightSnapshot{phase=Phase.Night});Tick(a);Assert.That(a.Target,Is.Null);
            GameSession.Instance.Cycle.Restore(new DayNightSnapshot{phase=Phase.Day});var store=GameSession.Instance.Resources;store.Add(ResourceKind.Wood,store.GetCap(ResourceKind.Wood));Tick(a);Assert.That(a.Target,Is.Null);yield return null;
        }
        [UnityTest] public IEnumerator NearbyPreyIsHuntedWhileIdleAndAbandonedWhenPlayerLeaves()
        {
            var a=Ally(Vector3.right);a.IsCombat=true;
            var prey=Make("prey",Vector3.right*3).AddComponent<DeerAi>();prey.InitHp(100);prey.enabled=false;
            Tick(a);
            var hunt=typeof(Companion).GetField("_idleHunt",BindingFlags.Instance|BindingFlags.NonPublic);
            Assert.That(hunt,Is.Not.Null);Assert.That(hunt.GetValue(a),Is.EqualTo(prey));
            typeof(Companion).GetMethod("TryAttack",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(a,null);
            float deadline=Time.time+2;while(prey.CurrentHp==100 && Time.time<deadline)yield return null;
            Assert.That(prey.CurrentHp,Is.LessThan(100));
            _player.velocity=Vector2.right*5;Tick(a,1);Assert.That(hunt.GetValue(a),Is.Null);
        }
        [UnityTest] public IEnumerator MovementIntentWinsOverPhysicsNudges()
        {
            var input=_player.gameObject.AddComponent<InputReader>();input.enabled=false;
            var ally=Ally(Vector3.right);Tree(Vector3.right*2);_player.velocity=Vector2.right*.3f;
            Tick(ally);Assert.That(ally.Target,Is.Not.Null);
            typeof(InputReader).GetField("<MoveAxis>k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(input,Vector2.up);
            _player.velocity=Vector2.zero;Tick(ally,1);Assert.That(ally.Target,Is.Null,"Movement input recalls before physics movement");yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup(){Object.Destroy(_root);Time.timeScale=1;InputReader.HudBlocked=false;yield return SceneManager.LoadSceneAsync("BootScene");}
    }
}
