using Leopotam.EcsProto;

namespace Ecs
{
    public sealed class GuidedProjectileHitSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;

        public GuidedProjectileHitSystem(IGameplayViewLookup viewLookup)
        {
            _viewLookup = viewLookup ?? throw new System.ArgumentNullException(nameof(viewLookup));
        }

        public void Init(IProtoSystems systems)
        {
            _aspect = (GameplayAspect)systems.World().Aspect(typeof(GameplayAspect));
        }

        public void Run()
        {
            foreach (var projectileEntity in _aspect.GuidedProjectileIt)
            {
                ref var projectileComponent = ref _aspect.GuidedProjectilePool.Get(projectileEntity);
                
                if (!_viewLookup.TryGetGuidedProjectile(projectileComponent.ViewInstanceId, out GuidedProjectile projectile))
                    continue;
                
                if (projectile == null || !projectile || !projectile.gameObject.activeInHierarchy)
                    continue;

                var target = projectile.TargetMonster;
                
                if (target == null || !target.gameObject.activeInHierarchy || target.IsDead)
                    continue;

                var hitDistance = projectile.Config.HitRadius + target.Config.HitRadius;
                var offset = target.Transform.position - projectile.transform.position;
                
                if (offset.sqrMagnitude > hitDistance * hitDistance)
                    continue;

                target.ApplyDamage(projectile.Config.Damage);
                projectile.ReleaseToPool();
            }
        }
    }
}