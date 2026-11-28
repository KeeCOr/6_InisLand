using UnityEngine;
namespace IL6
{
    public sealed partial class Companion
    {
        private const float IdleWorkRadius=4.5f;
        private float _idleSeconds,_idleScan,_workSwing;
        private Vector2 _idlePlayerPosition;
        private Transform _idlePlayer;
        private bool _idleGather;
        private AnimalAi _idleHunt;

        private void CancelIdleWork()
        {
            if(_idleGather)
            {
                if(CurrentMode==Mode.Working){Target=null;CurrentMode=Mode.Follow;_treeWorkTimer=0;}
                GetComponent<CharacterActionVisual>()?.Cancel();
            }
            _idleGather=false;_idleHunt=null;
        }

        private bool WithinIdleArea(Transform target)
        {
            return target!=null && Vector2.Distance(target.position,Player.position)<=IdleWorkRadius
                && IsInsideVillageBounds(target.position)==IsInsideVillageBounds(Player.position);
        }

        private void UpdateIdleWork()
        {
            _workSwing-=Time.fixedDeltaTime;
            if(Player==null){CancelIdleWork();_idleSeconds=0;return;}
            CachePlayerStateReaders();
            Vector2 position=Player.position;
            if(_idlePlayer!=Player){_idlePlayer=Player;_idlePlayerPosition=position;_idleSeconds=0;}
            // Actor collisions can nudge a stationary player: use their movement intent.
            var input=Player.GetComponent<InputReader>();
            bool moving=input!=null ? input.MoveAxis.sqrMagnitude>.001f
                : IsPlayerMoving() || (position-_idlePlayerPosition).sqrMagnitude>.0001f;
            _idlePlayerPosition=position;
            var session=GameSession.Instance;
            bool available=!IsDead && !moving && session!=null && session.Cycle.Phase==Phase.Day
                && Time.timeScale>0 && !InputReader.HudBlocked && CurrentStance==Stance.Follow
                && Vector2.Distance(transform.position,position)<=GatherLeashDistance;
            if(!available){CancelIdleWork();_idleSeconds=0;_idleScan=0;return;}
            if(_idleGather && (CurrentMode!=Mode.Working || Target==null || !WithinIdleArea(Target.transform)
                || session.Resources.Get(Target.YieldKind)>=session.Resources.GetCap(Target.YieldKind)))CancelIdleWork();
            if(_idleHunt!=null && (_idleHunt.IsDead || !WithinIdleArea(_idleHunt.transform)
                || session.Resources.Get(ResourceKind.Meat)>=session.Resources.GetCap(ResourceKind.Meat)))_idleHunt=null;
            _idleSeconds+=Time.fixedDeltaTime;
            _idleScan-=Time.fixedDeltaTime;
            if(_idleSeconds<.8f || _idleScan>0)return;
            // Stagger scans, rather than searching every physics frame for every follower.
            _idleScan=.65f+Mathf.Abs(GetInstanceID()%7)*.05f;
            if(FindNearestZombie(SightRange)!=null || FindNearestAnimal(SightRange,true)!=null)
            {CancelIdleWork();return;}
            if(CurrentMode!=Mode.Follow || _idleHunt!=null)return;
            Gatherable node=null;float best=float.MaxValue;
            var allies=Object.FindObjectsByType<Companion>(FindObjectsSortMode.None);
            foreach(var candidate in Object.FindObjectsByType<Gatherable>(FindObjectsSortMode.None))
            {
                if(!candidate.isActiveAndEnabled || candidate.GetComponent<AnimalAi>()!=null
                    || candidate.GetComponent<DiscoverySite>()!=null || !WithinIdleArea(candidate.transform)
                    || (!candidate.IsTree && !candidate.IsRock)
                    || session.Resources.Get(candidate.YieldKind)>=session.Resources.GetCap(candidate.YieldKind))continue;
                bool claimed=false;foreach(var ally in allies)
                    if(ally!=this && !ally.IsDead && ally.Target==candidate){claimed=true;break;}
                if(claimed)continue;
                if(candidate.IsTree && candidate.EnsureTreeHealth().CurrentHp<=0)continue;
                if(candidate.IsRock && candidate.EnsureRockHealth().CurrentHp<=0)continue;
                float distance=Vector2.Distance(transform.position,candidate.transform.position);
                if(distance<best){best=distance;node=candidate;}
            }
            if(IsCombat && session.Resources.Get(ResourceKind.Meat)<session.Resources.GetCap(ResourceKind.Meat))
                foreach(var animal in Object.FindObjectsByType<AnimalAi>(FindObjectsSortMode.None))
                {
                    if(animal.IsDead || !WithinIdleArea(animal.transform))continue;
                    bool claimed=false;foreach(var ally in allies)
                        if(ally!=this && !ally.IsDead && ally._idleHunt==animal){claimed=true;break;}
                    float distance=Vector2.Distance(transform.position,animal.transform.position);
                    if(!claimed && distance<best){best=distance;node=null;_idleHunt=animal;}
                }
            if(node!=null){AssignGather(node);_idleGather=true;}
        }

        private void PlayWorkSwing(Vector2 direction)
        {
            if(_workSwing>0)return;
            _workSwing=.65f;
            GetComponent<CharacterActionVisual>()?.PlayAttack(direction);
        }
    }
}
