using Leopotam.EcsProto;

namespace Ecs
{
    public sealed class CannonProjectileHitSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;

        public CannonProjectileHitSystem(IGameplayViewLookup viewLookup)
        {
            _viewLookup = viewLookup ?? throw new System.ArgumentNullException(nameof(viewLookup));
        }

        public void Init(IProtoSystems systems)
        {
            _aspect = (GameplayAspect)systems.World().Aspect(typeof(GameplayAspect));
        }

        public void Run()
        {
            foreach (var projectileEntity in _aspect.CannonProjectileIt)
            {
                ref var projectileComponent = ref _aspect.CannonProjectilePool.Get(projectileEntity);

                if (!_viewLookup.TryGetCannonProjectile(projectileComponent.ViewInstanceId, out var projectile))
                    continue;

                if (projectile == null || !projectile || !projectile.gameObject.activeInHierarchy) continue;

                var projectilePosition = projectile.transform.position;
                var projectileConfig = projectile.Config;
                var projectileRadius = projectileConfig.HitRadius;
                var hitMonster = false;

                foreach (var monsterEntity in _aspect.MonsterIt)
                {
                    ref var monsterComponent = ref _aspect.MonsterPool.Get(monsterEntity);

                    if (!_viewLookup.TryGetMonster(monsterComponent.ViewInstanceId, out Monster monster))
                        continue;

                    if (!monster.gameObject.activeInHierarchy || monster.IsDead)
                        continue;

                    var hitDistance = projectileRadius + monster.Config.HitRadius;
                    var offset = monster.Transform.position - projectilePosition;

                    if (offset.sqrMagnitude > hitDistance * hitDistance)
                        continue;

                    monster.ApplyDamage(projectileConfig.Damage);
                    projectile.ReleaseToPool();
                    hitMonster = true;
                    break;
                }

                if (hitMonster)
                    continue;
            }
        }
    }
}