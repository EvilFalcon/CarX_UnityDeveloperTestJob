using Leopotam.EcsProto;
using UnityEngine;

namespace Ecs
{
    public sealed class CannonProjectileMovementSystem : IProtoRunSystem, IProtoInitSystem
    {
        private GameplayAspect _aspect;
        private readonly IGameplayViewLookup _viewLookup;

        public CannonProjectileMovementSystem(IGameplayViewLookup viewLookup)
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

            foreach (var projectileEntity in _aspect.CannonProjectileIt)
            {
                ref var projectileComponent = ref _aspect.CannonProjectilePool.Get(projectileEntity);

                if (!_viewLookup.TryGetCannonProjectile(projectileComponent.ViewInstanceId, out var projectile))
                    continue;

                if (projectile == null || !projectile || !projectile.gameObject.activeInHierarchy)
                    continue;

                projectile.StepBallistic(deltaTime);

                var maxTravel = projectile.Config.MaxTravelDistance;

                if (maxTravel > 0f &&
                    (projectile.transform.position - projectile.SpawnPosition).sqrMagnitude > maxTravel * maxTravel)

                    projectile.ReleaseToPool();
            }
        }
    }
}