using Leopotam.EcsProto;
using Pooling;
using Targeting;
using UnityEngine;

namespace Ecs
{
    public sealed class CannonTowerCombatSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;
        private readonly IComponentPoolService _poolService;
        private readonly CannonProjectileSpawnBinding _spawnBinding;
        private readonly System.Action<CannonProjectile> _applySpawn;

        public CannonTowerCombatSystem(
            IGameplayViewLookup viewLookup,
            IComponentPoolService poolService,
            CannonProjectileSpawnBinding spawnBinding)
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
            foreach (var towerEntity in _aspect.CannonTowerIt)
            {
                ref var towerComponent = ref _aspect.CannonTowerPool.Get(towerEntity);
                
                if (!_viewLookup.TryGetCannonTower(towerComponent.ViewInstanceId, out var tower))
                    continue;
                
                if (!tower.isActiveAndEnabled)
                    continue;

                RunForTower(tower);
            }
        }

        private void RunForTower(CannonTower tower)
        {
            if (!tower.TryGetCombatSetup(out var spawnOrigin, out var projectilePrefab, out var towerConfig,
                    out var projectileConfig))
                return;

            var shootPosition = spawnOrigin.position;
            Monster targetMonster = null;
            var targetDistanceSqr = towerConfig.Range * towerConfig.Range;

            foreach (var monsterEntity in _aspect.MonsterIt)
            {
                ref var monsterComponent = ref _aspect.MonsterPool.Get(monsterEntity);
                
                if (!_viewLookup.TryGetMonster(monsterComponent.ViewInstanceId, out Monster monster))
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

            var targetPosition = targetMonster.Transform.position;
            var targetVelocity = targetMonster.Velocity;

            var horizontalDx = targetPosition.x - shootPosition.x;
            var horizontalDz = targetPosition.z - shootPosition.z;
            var horizontalDist = Mathf.Sqrt(horizontalDx * horizontalDx + horizontalDz * horizontalDz);
            var tGuess = Mathf.Clamp(horizontalDist / Mathf.Max(0.01f, projectileConfig.Speed), 0.12f, 8f);
            Vector3 launchVelocity = default;

            for (var iter = 0; iter < 6; iter++)
            {
                Vector3 aimPoint = targetPosition + targetVelocity * tGuess;
                
                if (!BallisticLaunchSolver.TrySolve(shootPosition, aimPoint, projectileConfig.BallisticDownAcceleration,
                        projectileConfig.Speed, out launchVelocity, out var tFlight, towerConfig.PreferMortarHighArc))
                    return;

                if (Mathf.Abs(tFlight - tGuess) < 0.035f)
                    break;

                tGuess = tFlight;
            }

            if (launchVelocity.sqrMagnitude < 1e-8f)
                return;

            var angleTolerance = Mathf.Clamp(towerConfig.FireAngleToleranceDeg, 0f, 180f);
            const float minTolDeg = 22f;
            
            if (angleTolerance < minTolDeg) 
                angleTolerance = minTolDeg;

            tower.UpdateBallisticAim(launchVelocity.normalized, towerConfig.AimDirectionSmoothing, Time.deltaTime, towerConfig.TurnSpeedDegPerSec,
                out var aimErrorDeg);
            
            if (aimErrorDeg > angleTolerance)
                return;
            
            if (!tower.IsReadyToShoot())
                return;

            _spawnBinding.Begin(projectileConfig, launchVelocity);
            var projectile = _poolService.Get(projectilePrefab, spawnOrigin.position, spawnOrigin.rotation, _applySpawn);
            
            if (projectile == null)
                return;

            tower.ResetCooldown(towerConfig.ShootInterval);
        }
    }
}