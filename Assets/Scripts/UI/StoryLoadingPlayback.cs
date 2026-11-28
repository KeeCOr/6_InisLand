using UnityEngine;
namespace IL6
{
    public sealed class StoryLoadingPlayback
    {
        private enum Stage { FadeIn, Hold, FadeOut, Complete }
        private Stage _stage;
        private float _elapsed;
        private readonly int _cardCount;
        public int CurrentCard {get;private set;}
        public float CoverOpacity {get;private set;}=1f;
        public bool Complete=>_stage==Stage.Complete;
        public StoryLoadingPlayback(int cardCount){_cardCount=Mathf.Max(1,cardCount);}
        public void Tick(float unscaledDelta,bool ready,float holdSeconds,float fadeSeconds)
        {
            if(Complete)return;
            // A long frame must not skip the readable part of a story card.
            _elapsed+=Mathf.Clamp(unscaledDelta,0,.25f);
            float fade=Mathf.Max(.01f,fadeSeconds);
            if(_stage==Stage.FadeIn)
            {
                CoverOpacity=1-Mathf.SmoothStep(0,1,_elapsed/fade);
                if(_elapsed>=fade){_stage=Stage.Hold;_elapsed=0;CoverOpacity=0;}
            }
            else if(_stage==Stage.Hold)
            {
                if(_elapsed>=Mathf.Max(.01f,holdSeconds) && (CurrentCard<_cardCount-1 || ready))
                {_stage=Stage.FadeOut;_elapsed=0;}
            }
            else
            {
                CoverOpacity=Mathf.SmoothStep(0,1,_elapsed/fade);
                if(_elapsed<fade)return;
                CoverOpacity=1;_elapsed=0;
                if(CurrentCard<_cardCount-1){CurrentCard++;_stage=Stage.FadeIn;}
                else if(ready)_stage=Stage.Complete;
                else{_stage=Stage.Hold;CoverOpacity=0;}
            }
        }
        // Retain the existing preview/test driver; the player has no Next button/key binding.
        public void AdvancePreview(bool ready)
        {
            if(Complete)return;
            if(CurrentCard<_cardCount-1){CurrentCard++;_stage=Stage.FadeIn;CoverOpacity=1;_elapsed=0;}
            else if(ready){_stage=Stage.FadeOut;_elapsed=0;}
        }
    }
}
