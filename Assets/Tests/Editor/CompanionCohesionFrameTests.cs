using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace IL6.Tests
{
    public class CompanionCohesionFrameTests
    {
        [TestCase("hunter")][TestCase("warrior")][TestCase("farmer")][TestCase("cook")]
        [TestCase("healer")][TestCase("aunt")][TestCase("uncle")][TestCase("child")]
        public void StandingActionsKeepIdleHeightAndTheSameFootGround(string role)
        {
            float scale=SpriteBank.CompanionScaleForRole(role).y;
            float idle=Height(SpriteBank.CompanionSpriteForRole(role),scale);
            foreach(var facing in new[]{CharacterFacing.Right,CharacterFacing.Front,CharacterFacing.Back})
            {
                var frame=CharacterActionVisual.Frame(role,facing,ActionPhase.End);
                Assert.That(frame,Is.Not.Null);
                float height=Height(frame,scale);
                Assert.That(height/idle,Is.InRange(.83f,1.19f),role+" standing action must not change into a different sized person");
                Assert.That(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(frame.texture)).userData,Is.EqualTo("IL6.CompanionCohesion20261129"),"Legacy action import must preserve the new sheet metadata");
            }
        }
        private static float Height(Sprite sprite,float scale)
        {
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite.texture)));
                var pixels=texture.GetPixels32();var rect=sprite.rect;
                int min=(int)rect.height,max=-1;
                for(int y=0;y<(int)rect.height;y++)for(int x=0;x<(int)rect.width;x++)
                    if(pixels[((int)rect.y+y)*texture.width+(int)rect.x+x].a>127){min=Mathf.Min(min,y);max=Mathf.Max(max,y);}
                Assert.That(max,Is.GreaterThan(min),sprite.name+" must contain a complete visible pose");
                Assert.That((min-sprite.pivot.y)/sprite.pixelsPerUnit*scale,Is.EqualTo(0).Within(.02f),sprite.name+" feet must stay on ground");
                return (max-min+1)/sprite.pixelsPerUnit*scale;
            }
            finally {Object.DestroyImmediate(texture);}
        }
    }
}
