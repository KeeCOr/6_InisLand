using NUnit.Framework;
namespace IL6.Tests
{
    public class StoryLoadingPlaybackTests
    {
        [Test] public void AutoPlaybackWaitsVisiblyOnLastCardUntilTheSceneIsReady()
        {
            var playback=new StoryLoadingPlayback(4);
            for(int i=0;i<300;i++)playback.Tick(.05f,false,.2f,.1f);
            Assert.That(playback.CurrentCard,Is.EqualTo(3));Assert.That(playback.Complete,Is.False);Assert.That(playback.CoverOpacity,Is.Zero);
            for(int i=0;i<6;i++)playback.Tick(.05f,true,.2f,.1f);
            Assert.That(playback.Complete,Is.True);Assert.That(playback.CoverOpacity,Is.EqualTo(1));
        }
        [Test] public void CardChangesOnlyBehindAnOpaqueCover()
        {
            var playback=new StoryLoadingPlayback(4);int previous=0,changes=0;bool sawPartialFade=false;
            for(int i=0;i<300 && !playback.Complete;i++)
            {
                playback.Tick(.05f,true,.2f,.3f);Assert.That(playback.CoverOpacity,Is.InRange(0f,1f));
                if(playback.CoverOpacity>0 && playback.CoverOpacity<1)sawPartialFade=true;
                if(playback.CurrentCard!=previous){changes++;Assert.That(playback.CoverOpacity,Is.EqualTo(1));previous=playback.CurrentCard;}
            }
            Assert.That(changes,Is.EqualTo(3));Assert.That(sawPartialFade,Is.True);Assert.That(playback.Complete,Is.True);
        }
        [Test] public void OneLongFrameCannotSkipTheStory()
        {
            var playback=new StoryLoadingPlayback(4);playback.Tick(100,true,4.5f,.65f);
            Assert.That(playback.CurrentCard,Is.Zero);Assert.That(playback.Complete,Is.False);Assert.That(playback.CoverOpacity,Is.GreaterThan(0));
        }
    }
}
