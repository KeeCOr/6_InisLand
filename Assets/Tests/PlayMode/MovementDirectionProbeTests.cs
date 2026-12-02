using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class MovementDirectionProbeTests
    {
        [UnityTest] public IEnumerator UnobstructedMovementHasTheSameSpeedInEightDirections()
        {
            Time.timeScale=1;InputReader.HudBlocked=false;
            var actor=new GameObject("Directional movement probe");actor.transform.position=Vector3.one*9000;
            actor.AddComponent<SpriteRenderer>().sprite=SpriteBank.PlayerIdle();
            var input=actor.AddComponent<InputReader>();input.enabled=false;
            var player=actor.AddComponent<PlayerController>();var body=actor.GetComponent<Rigidbody2D>();
            var field=typeof(InputReader).GetField("<MoveAxis>k__BackingField",BindingFlags.NonPublic|BindingFlags.Instance);
            var samples=new List<string>();
            try
            {
                foreach(var vector in new[]{Vector2.right,Vector2.left,Vector2.up,Vector2.down,new Vector2(1,1),new Vector2(1,-1),new Vector2(-1,1),new Vector2(-1,-1)})
                {
                    actor.transform.position=Vector3.one*9000;body.velocity=Vector2.zero;player.Actions.ResetToIdle();
                    field.SetValue(input,vector.normalized);yield return new WaitForFixedUpdate();
                    Vector2 start=body.position;float time=Time.fixedTime;
                    for(int i=0;i<10;i++)yield return new WaitForFixedUpdate();
                    float distance=Vector2.Distance(start,body.position),elapsed=Time.fixedTime-time,expected=BalanceConfig.Instance.PlayerMoveSpeed*elapsed;
                    samples.Add($"{{\"x\":{vector.x},\"y\":{vector.y},\"speed\":{body.velocity.magnitude},\"distance\":{distance},\"expected\":{expected},\"time_scale\":{Time.timeScale}}}");
                    Assert.That(distance,Is.InRange(expected*.85f,expected*1.15f),vector.ToString());
                }
                File.WriteAllText(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"movement-directions.json"),"["+string.Join(",",samples)+"]");
            }
            finally{Object.Destroy(actor);InputReader.HudBlocked=false;Time.timeScale=1;}
        }
    }
}
