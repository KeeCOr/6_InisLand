using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace IL6.Tests
{
    public class MovementResourceTests
    {
        [UnityTest] public IEnumerator RepeatedFootstepPuffsDoNotCreateOneTexturePerStep()
        {
            Time.timeScale=1;InputReader.HudBlocked=false;
            yield return new WaitForSeconds(.6f);
            try
            {
                for(int i=0;i<40;i++)GameFeel.SnowPuff(new Vector3(9000+i,9000));
                yield return null;yield return null;
                var textures=new HashSet<int>();var sprites=new HashSet<int>();
                foreach(var body in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                    if(body.name=="__snowpuff" && body.sprite!=null)
                    {textures.Add(body.sprite.texture.GetInstanceID());sprites.Add(body.sprite.GetInstanceID());}
                Assert.That(textures,Is.Not.Empty);
                yield return new WaitForSeconds(.65f);yield return null;
                int aliveTextures=0,aliveSprites=0;
                foreach(var texture in Resources.FindObjectsOfTypeAll<Texture2D>())if(textures.Contains(texture.GetInstanceID()))aliveTextures++;
                foreach(var sprite in Resources.FindObjectsOfTypeAll<Sprite>())if(sprites.Contains(sprite.GetInstanceID()))aliveSprites++;
                string report=$"{{\"puffs\":40,\"textures_created\":{textures.Count},\"sprites_created\":{sprites.Count},\"textures_after_puffs_gone\":{aliveTextures},\"sprites_after_puffs_gone\":{aliveSprites}}}";
                File.WriteAllText(Path.Combine(System.Environment.GetEnvironmentVariable("TEMP"),"movement-puff-resources.json"),report);
                Debug.Log("[MovementResourceProbe] "+report);
                Assert.That(textures.Count,Is.EqualTo(1),"Identical repeated movement effects must reuse their immutable image geometry");
                Assert.That(sprites.Count,Is.EqualTo(1));
            }
            finally
            {
                foreach(var body in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))if(body.name=="__snowpuff")Object.Destroy(body.gameObject);
            }
        }
        [UnityTest] public IEnumerator SharedFallbackShapesKeepIndependentTintAndExistingArtwork()
        {
            var a=new GameObject("fallback tint a");var b=new GameObject("fallback tint b");var c=new GameObject("existing artwork");
            try
            {
                var first=a.AddComponent<ColorFallback>();first.PixelSize=16;first.OutlineWidth=0;first.Tint=Color.red;
                var second=b.AddComponent<ColorFallback>();second.PixelSize=16;second.OutlineWidth=0;second.Tint=Color.green;
                var artwork=c.AddComponent<SpriteRenderer>();artwork.sprite=SpriteBank.PlayerIdle();artwork.color=Color.blue;
                var original=artwork.sprite;c.AddComponent<ColorFallback>().Tint=Color.yellow;
                yield return null;
                var left=a.GetComponent<SpriteRenderer>();var right=b.GetComponent<SpriteRenderer>();
                Assert.That(left.sprite,Is.SameAs(right.sprite));Assert.That(left.color,Is.EqualTo(Color.red));Assert.That(right.color,Is.EqualTo(Color.green));
                Assert.That(artwork.sprite,Is.SameAs(original));Assert.That(artwork.color,Is.EqualTo(Color.blue));
            }
            finally{Object.Destroy(a);Object.Destroy(b);Object.Destroy(c);}
        }
    }
}
