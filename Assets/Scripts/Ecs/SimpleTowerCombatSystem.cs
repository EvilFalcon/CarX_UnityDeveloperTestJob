using Leopotam.EcsProto;
using Pooling;
using UnityEngine;

namespace Ecs
{
    public sealed class SimpleTowerCombatSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;
        private readonly IComponentPoolService _poolService;
        private readonly GuidedProjectileSpawnBinding _spawnBinding;
        private readonly System.Action<GuidedProjectile> _applySpawn;

        public SimpleTowerCombatSystem(
            IGameplayViewLookup viewLookup,
            IComponentPoolService poolService,
            GuidedProjectileSpawnBinding spawnBinding)
        {
            _viewLookup = viewLookup ?? throw new System.ArgumentNullException(nameof(viewLookup));
            _poolService = poolService ?? throw new System.ArgumentNullException(nameof(poolService));
            _spawnBinding = spawnBinding ?? throw new System.ArgumentNullException(nameof(spawnBinding));
            _applySpawn = spawnBinding.Apply;
        }

        public void Init(IProtoSystems systems)
        {
            _aspect = (GameplayAspect)systems.World().Aspect(typeof(GameplayAspect));
        }

        public void Run()
        {
            foreach (var towerEntity in _aspect.SimpleTowerIt)
            {
                ref var towerComponent = ref _aspect.SimpleTowerPool.Get(towerEntity);
                
                if (!_viewLookup.TryGetSimpleTower(towerComponent.ViewInstanceId, out SimpleTower tower))
                    continue;
                
                if (!tower.isActiveAndEnabled)
                    continue;

                RunForTower(tower);
            }
        }

        private void RunForTower(SimpleTower tower)
        {
            if (!tower.TryGetCombatSetup(out var shootPoint,
                    out var projectilePrefab,
                    out var towerConfig,
                    out var projectileConfig
                ))
                return;

            var shootPosition = shootPoint != null ? shootPoint.position : tower.transform.position + Vector3.up * 1.5f;

            Monster targetMonster = null;
            var targetDistanceSqr = towerConfig.Range * towerConfig.Range;

            foreach (var monsterEntity in _aspect.MonsterIt)
            {
                ref var monsterComponent = ref _aspect.MonsterPool.Get(monsterEntity);

                if (!_viewLookup.TryGetMonster(monsterComponent.ViewInstanceId, out var monster))
                    continue;

                if (!monster.gameObject.activeInHierarchy || monster.IsDead)
                    continue;

                var monsterPosition = monster.Transform.position;
                var offsetX = monsterPosition.x - shootPosition.x;
                var offsetZ = monsterPosition.z - shootPosition.z;
                var distanceSqr = offsetX * offsetX + offsetZ * offsetZ;

                if (distanceSqr > targetDistanceSqr)
                    continue;

                targetDistanceSqr = distanceSqr;
                targetMonster = monster;
            }

            tower.AdvanceCooldown(Time.deltaTime);

            if (targetMonster == null)
                return;

            if (!tower.IsReadyToShoot())
                return;

            _spawnBinding.Begin(projectileConfig, targetMonster);
            var projectile = _poolService.Get(projectilePrefab, shootPosition, Quaternion.identity, _applySpawn);

            if (projectile == null)
                return;

            tower.ResetCooldown(towerConfig.ShootInterval);
        }
    }
}