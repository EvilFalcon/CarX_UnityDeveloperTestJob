using System;
using Leopotam.EcsProto;

namespace Ecs
{
    public struct CannonTowerEcsComponent
    {
        public int ViewInstanceId;
    }

    public struct SimpleTowerEcsComponent
    {
        public int ViewInstanceId;
    }

    public struct MonsterEcsComponent
    {
        public int ViewInstanceId;
    }

    public struct CannonProjectileEcsComponent
    {
        public int ViewInstanceId;
    }

    public struct GuidedProjectileEcsComponent
    {
        public int ViewInstanceId;
    }

    public sealed class GameplayAspect : IProtoAspect
    {
        private static readonly Type[] CannonTowerTypes = { typeof(CannonTowerEcsComponent) };
        private static readonly Type[] SimpleTowerTypes = { typeof(SimpleTowerEcsComponent) };
        private static readonly Type[] MonsterTypes = { typeof(MonsterEcsComponent) };
        private static readonly Type[] CannonProjectileTypes = { typeof(CannonProjectileEcsComponent) };
        private static readonly Type[] GuidedProjectileTypes = { typeof(GuidedProjectileEcsComponent) };

        private ProtoWorld _world;

        public ProtoPool<CannonTowerEcsComponent> CannonTowerPool;
        public ProtoPool<SimpleTowerEcsComponent> SimpleTowerPool;
        public ProtoPool<MonsterEcsComponent> MonsterPool;
        public ProtoPool<CannonProjectileEcsComponent> CannonProjectilePool;
        public ProtoPool<GuidedProjectileEcsComponent> GuidedProjectilePool;

        public ProtoIt CannonTowerIt;
        public ProtoIt SimpleTowerIt;
        public ProtoIt MonsterIt;
        public ProtoIt CannonProjectileIt;
        public ProtoIt GuidedProjectileIt;

        public void Init(ProtoWorld world)
        {
            _world = world;
            world.AddAspect(this);

            world.AddPool(new ProtoPool<CannonTowerEcsComponent>());
            world.AddPool(new ProtoPool<SimpleTowerEcsComponent>());
            world.AddPool(new ProtoPool<MonsterEcsComponent>());
            world.AddPool(new ProtoPool<CannonProjectileEcsComponent>());
            world.AddPool(new ProtoPool<GuidedProjectileEcsComponent>());

            CannonTowerPool = (ProtoPool<CannonTowerEcsComponent>)world.Pool(typeof(CannonTowerEcsComponent));
            SimpleTowerPool = (ProtoPool<SimpleTowerEcsComponent>)world.Pool(typeof(SimpleTowerEcsComponent));
            MonsterPool = (ProtoPool<MonsterEcsComponent>)world.Pool(typeof(MonsterEcsComponent));
            CannonProjectilePool = (ProtoPool<CannonProjectileEcsComponent>)world.Pool(typeof(CannonProjectileEcsComponent));
            GuidedProjectilePool = (ProtoPool<GuidedProjectileEcsComponent>)world.Pool(typeof(GuidedProjectileEcsComponent));
        }

        public void PostInit()
        {
            var world = _world;
            CannonTowerIt = (ProtoIt)new ProtoIt(CannonTowerTypes).Init(world);
            SimpleTowerIt = (ProtoIt)new ProtoIt(SimpleTowerTypes).Init(world);
            MonsterIt = (ProtoIt)new ProtoIt(MonsterTypes).Init(world);
            CannonProjectileIt = (ProtoIt)new ProtoIt(CannonProjectileTypes).Init(world);
            GuidedProjectileIt = (ProtoIt)new ProtoIt(GuidedProjectileTypes).Init(world);
        }

        public ProtoWorld World()
        {
            return _world;
        }
    }
}