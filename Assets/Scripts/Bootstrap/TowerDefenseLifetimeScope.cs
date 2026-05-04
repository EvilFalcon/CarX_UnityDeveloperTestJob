using System;
using Config;
using Ecs;
using Pooling;
using Targeting;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Bootstrap
{
    public sealed class TowerDefenseLifetimeScope : LifetimeScope
    {
        [SerializeField] private TowerDefenseConfig _towerDefenseConfig;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_towerDefenseConfig == null)
                throw new InvalidOperationException("TowerDefenseConfig is null");

            builder.RegisterInstance(_towerDefenseConfig).AsSelf();
            builder.Register<ITowerDefenseConfigProvider, SerializedTowerDefenseConfigProvider>(Lifetime.Singleton);

            builder.Register<IMonsterRegistry, MonsterRegistry>(Lifetime.Singleton);
            builder.Register<IComponentPoolService, ComponentPoolService>(Lifetime.Singleton);
            builder.Register<CannonProjectileSpawnBinding>(Lifetime.Singleton);
            builder.Register<GuidedProjectileSpawnBinding>(Lifetime.Singleton);
            builder.Register<MonsterSpawnBinding>(Lifetime.Singleton);
            builder
                .Register<EcsGameplayRuntime>(Lifetime.Singleton)
                .AsSelf()
                .As<IEcsGameplayRegistrar>()
                .As<IGameplayViewLookup>()
                .As<IStartable>()
                .As<ITickable>()
                .As<IDisposable>();
            builder.Register<SceneAutoInjector>(Lifetime.Singleton);
            builder.RegisterEntryPoint<SceneEntryPoint>();
        }

        private sealed class SceneEntryPoint : IInitializable
        {
            private readonly SceneAutoInjector _injector;

            public SceneEntryPoint(SceneAutoInjector injector)
            {
                _injector = injector;
            }

            public void Initialize()
            {
                _injector.InjectScene();
            }
        }
    }
}