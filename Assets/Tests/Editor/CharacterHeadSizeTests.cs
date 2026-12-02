using NUnit.Framework;
namespace IL6.Tests
{
    public class CharacterHeadSizeTests
    {
        [TestCase("axe",90f)][TestCase("bow",106f)][TestCase("logging",84f)]
        public void HeroWeaponSheetsKeepTheSameHeadHeight(string sheet,float headPixels)
        {
            var sprites=UnityEngine.Resources.LoadAll<UnityEngine.Sprite>("Sprites/Player/RedHairGirl/"+sheet);
            Assert.That(sprites,Is.Not.Empty);
            Assert.That(headPixels/sprites[0].pixelsPerUnit,Is.EqualTo(.4f).Within(.03f));
        }
        // Reviewed side-idle silhouette spans recorded in art-source/characters/cohesion20261129/manifest.json.
        // Include the cap/hood/fur down to the covered neck, but exclude hanging braids.
        // Pixel spans must be remeasured when source resolution changes; the world-size
        // target/tolerance stays fixed so higher-density art cannot silently enlarge heads.
        [TestCase("Hunter",199f)][TestCase("Warrior",185f)]
        [TestCase("Farmer",201f)][TestCase("Cook",203f)]
        [TestCase("Healer",205f)][TestCase("Aunt",194f)]
        [TestCase("Uncle",194f)][TestCase("Child",195f)]
        public void CompanionHeadMatchesHeroReference(string role,float headPixels)
        {
            var sprite=SpriteBank.CompanionSpriteForRole(role);
            float height=headPixels/sprite.pixelsPerUnit*SpriteBank.CompanionScaleForRole(role).y;
            Assert.That(height,Is.EqualTo(.4f).Within(.09f),role+" head world height");
        }
    }
}
