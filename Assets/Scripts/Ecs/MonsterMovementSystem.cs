using System.Collections.Generic;
using Leopotam.EcsProto;
using UnityEngine;

namespace Ecs
{
    public sealed class MonsterMovementSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;
        private readonly List<Monster> _toRelease = new List<Monster>(64);

        public MonsterMovementSystem(IGameplayViewLookup viewLookup)
        {
            _viewLookup = viewLookup ?? throw new System.ArgumentNullException(nameof(viewLookup));
        }

        public void Init(IProtoSystems systems)
        {
            _aspect = (GameplayAspect)systems.World().Aspect(typeof(GameplayAspect));
        }

        public void Run()
        {
            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            _toRelease.Clear();

            foreach (var monsterEntity in _aspect.MonsterIt)
            {
                ref var monsterComponent = ref _aspect.MonsterPool.Get(monsterEntity);
                
                if (!_viewLookup.TryGetMonster(monsterComponent.ViewInstanceId, out Monster monster)) 
                    continue;
                
                if (!monster.gameObject.activeInHierarchy) 
                    continue;

                if (monster.IsDead)
                {
                    _toRelease.Add(monster);
                    continue;
                }

                var movementTarget = monster.MoveTarget;
                
                if (movementTarget == null) 
                    continue;

                var currentPosition = monster.Transform.position;
                var targetPosition = movementTarget.transform.position;
                var toTarget = targetPosition - currentPosition;
                var distanceToTarget = toTarget.magnitude;
                var config = monster.Config;

                if (distanceToTarget <= config.ReachDistance)
                {
                    _toRelease.Add(monster);
                    continue;
                }

                var maxStep = config.MoveSpeed * deltaTime;
                var movementDelta = distanceToTarget > maxStep ? toTarget.normalized * maxStep : toTarget;
                var nextPosition = currentPosition + movementDelta;
                monster.Transform.position = nextPosition;
                monster.SetVelocity(movementDelta / deltaTime);
            }

            for (var releaseIndex = 0; releaseIndex < _toRelease.Count; releaseIndex++)
                _toRelease[releaseIndex].ReleaseToPool();
        }
    }
}