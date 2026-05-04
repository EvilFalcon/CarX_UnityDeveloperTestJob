using Leopotam.EcsProto;
using UnityEngine;

namespace Ecs
{
    public sealed class GuidedProjectileMovementSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;

        public GuidedProjectileMovementSystem(IGameplayViewLookup viewLookup)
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
            
            if (deltaTime <= 0f) 
                return;

            foreach (var projectileEntity in _aspect.GuidedProjectileIt)
            {
                ref var projectileComponent = ref _aspect.GuidedProjectilePool.Get(projectileEntity);

                if (!_viewLookup.TryGetGuidedProjectile(projectileComponent.ViewInstanceId, out GuidedProjectile projectile))
                    continue;

                if (projectile == null || !projectile || !projectile.gameObject.activeInHierarchy)
                    continue;

                var target = projectile.TargetMonster;

                if (target == null || !target.gameObject.activeInHierarchy || target.IsDead)
                {
                    projectile.ReleaseToPool();
                    continue;
                }

                var toTarget = target.Transform.position - projectile.transform.position;
                var maxStep = projectile.Config.Speed * deltaTime;
                var movementDelta = toTarget.magnitude > maxStep ? toTarget.normalized * maxStep : toTarget;
                projectile.transform.position += movementDelta;
            }
        }
    }
}