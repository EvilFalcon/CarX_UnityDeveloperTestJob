using System;
using System.Collections.Generic;
using Leopotam.EcsProto;
using Pooling;
using VContainer.Unity;

namespace Ecs
{
    public sealed class EcsGameplayRuntime
        : IStartable, ITickable, IDisposable, IEcsGameplayRegistrar, IGameplayViewLookup
    {
        private readonly HashSet<CannonTower> _pendingTowerAdds = new HashSet<CannonTower>();
        private readonly HashSet<CannonTower> _pendingTowerRemoves = new HashSet<CannonTower>();
        private readonly HashSet<Monster> _pendingMonsterAdds = new HashSet<Monster>();
        private readonly HashSet<Monster> _pendingMonsterRemoves = new HashSet<Monster>();
        private readonly HashSet<CannonProjectile> _pendingProjectileAdds = new HashSet<CannonProjectile>();
        private readonly HashSet<CannonProjectile> _pendingProjectileRemoves = new HashSet<CannonProjectile>();
        private readonly HashSet<SimpleTower> _pendingSimpleTowerAdds = new HashSet<SimpleTower>();
        private readonly HashSet<SimpleTower> _pendingSimpleTowerRemoves = new HashSet<SimpleTower>();
        private readonly HashSet<GuidedProjectile> _pendingGuidedProjectileAdds = new HashSet<GuidedProjectile>();
        private readonly HashSet<GuidedProjectile> _pendingGuidedProjectileRemoves = new HashSet<GuidedProjectile>();

        private readonly Dictionary<CannonTower, ProtoEntity> _towerEntities = new Dictionary<CannonTower, ProtoEntity>();
        private readonly Dictionary<Monster, ProtoEntity> _monsterEntities = new Dictionary<Monster, ProtoEntity>();
        private readonly Dictionary<CannonProjectile, ProtoEntity> _projectileEntities = new Dictionary<CannonProjectile, ProtoEntity>();
        private readonly Dictionary<SimpleTower, ProtoEntity> _simpleTowerEntities = new Dictionary<SimpleTower, ProtoEntity>();
        private readonly Dictionary<GuidedProjectile, ProtoEntity> _guidedProjectileEntities = new Dictionary<GuidedProjectile, ProtoEntity>();

        private readonly Dictionary<int, CannonTower> _cannonTowerByViewId = new Dictionary<int, CannonTower>();
        private readonly Dictionary<int, SimpleTower> _simpleTowerByViewId = new Dictionary<int, SimpleTower>();
        private readonly Dictionary<int, Monster> _monsterByViewId = new Dictionary<int, Monster>();
        private readonly Dictionary<int, CannonProjectile> _cannonProjectileByViewId = new Dictionary<int, CannonProjectile>();
        private readonly Dictionary<int, GuidedProjectile> _guidedProjectileByViewId = new Dictionary<int, GuidedProjectile>();

        private int _nextCannonTowerViewId;
        private int _nextSimpleTowerViewId;
        private int _nextMonsterViewId;
        private int _nextCannonProjectileViewId;
        private int _nextGuidedProjectileViewId;

        private ProtoWorld _world;
        private IProtoSystems _systems;
        private GameplayAspect _aspect;
        private bool _started;
        private bool _disposed;
        private readonly IComponentPoolService _poolService;
        private readonly CannonProjectileSpawnBinding _cannonProjectileSpawnBinding;
        private readonly GuidedProjectileSpawnBinding _guidedProjectileSpawnBinding;

        public EcsGameplayRuntime(
            IComponentPoolService poolService,
            CannonProjectileSpawnBinding cannonProjectileSpawnBinding,
            GuidedProjectileSpawnBinding guidedProjectileSpawnBinding)
        {
            _poolService = poolService ?? throw new ArgumentNullException(nameof(poolService));
            _cannonProjectileSpawnBinding = cannonProjectileSpawnBinding
                                            ?? throw new ArgumentNullException(nameof(cannonProjectileSpawnBinding));
            _guidedProjectileSpawnBinding = guidedProjectileSpawnBinding
                                            ?? throw new ArgumentNullException(nameof(guidedProjectileSpawnBinding));
        }

        public void Start()
        {
            _aspect = new GameplayAspect();
            _world = new ProtoWorld(_aspect);
            _systems = new ProtoSystems(_world)
                .AddSystem(new MonsterMovementSystem(this))
                .AddSystem(new CannonTowerCombatSystem(this, _poolService, _cannonProjectileSpawnBinding))
                .AddSystem(new SimpleTowerCombatSystem(this, _poolService, _guidedProjectileSpawnBinding))
                .AddSystem(new CannonProjectileMovementSystem(this))
                .AddSystem(new GuidedProjectileMovementSystem(this))
                .AddSystem(new CannonProjectileHitSystem(this))
                .AddSystem(new GuidedProjectileHitSystem(this));
            _systems.Init();

            _started = true;
            FlushPending();
        }

        public void Tick()
        {
            if (_disposed || !_started || _systems == null || _world == null)
                return;

            FlushPending();
            _systems.Run();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _started = false;

            _systems?.Destroy();
            _world?.Destroy();
            _systems = null;
            _world = null;
            _aspect = null;

            _pendingTowerAdds.Clear();
            _pendingTowerRemoves.Clear();
            _pendingMonsterAdds.Clear();
            _pendingMonsterRemoves.Clear();
            _pendingProjectileAdds.Clear();
            _pendingProjectileRemoves.Clear();
            _pendingSimpleTowerAdds.Clear();
            _pendingSimpleTowerRemoves.Clear();
            _pendingGuidedProjectileAdds.Clear();
            _pendingGuidedProjectileRemoves.Clear();
            _towerEntities.Clear();
            _monsterEntities.Clear();
            _projectileEntities.Clear();
            _simpleTowerEntities.Clear();
            _guidedProjectileEntities.Clear();
            _cannonTowerByViewId.Clear();
            _simpleTowerByViewId.Clear();
            _monsterByViewId.Clear();
            _cannonProjectileByViewId.Clear();
            _guidedProjectileByViewId.Clear();
        }

        public bool TryGetCannonTower(int viewInstanceId, out CannonTower tower)
        {
            if (!_disposed)
                return _cannonTowerByViewId.TryGetValue(viewInstanceId, out tower);

            tower = null;
            return false;
        }

        public bool TryGetSimpleTower(int viewInstanceId, out SimpleTower tower)
        {
            if (!_disposed)
                return _simpleTowerByViewId.TryGetValue(viewInstanceId, out tower);

            tower = null;
            return false;
        }

        public bool TryGetMonster(int viewInstanceId, out Monster monster)
        {
            if (!_disposed)
                return _monsterByViewId.TryGetValue(viewInstanceId, out monster);

            monster = null;
            return false;
        }

        public bool TryGetCannonProjectile(int viewInstanceId, out CannonProjectile projectile)
        {
            if (!_disposed)
                return _cannonProjectileByViewId.TryGetValue(viewInstanceId, out projectile);

            projectile = null;
            return false;
        }

        public bool TryGetGuidedProjectile(int viewInstanceId, out GuidedProjectile projectile)
        {
            if (!_disposed)
                return _guidedProjectileByViewId.TryGetValue(viewInstanceId, out projectile);

            projectile = null;
            return false;
        }

        public void RegisterCannonTower(CannonTower tower)
        {
            if (_disposed || tower == null)
                return;

            _pendingTowerRemoves.Remove(tower);
            _pendingTowerAdds.Add(tower);
        }

        public void UnregisterCannonTower(CannonTower tower)
        {
            if (_disposed || tower == null)
                return;

            _pendingTowerAdds.Remove(tower);
            _pendingTowerRemoves.Add(tower);
        }

        public void RegisterMonster(Monster monster)
        {
            if (_disposed || monster == null)
                return;

            _pendingMonsterRemoves.Remove(monster);
            _pendingMonsterAdds.Add(monster);
        }

        public void UnregisterMonster(Monster monster)
        {
            if (_disposed || monster == null)
                return;

            _pendingMonsterAdds.Remove(monster);
            _pendingMonsterRemoves.Add(monster);
        }

        public void RegisterCannonProjectile(CannonProjectile projectile)
        {
            if (_disposed || projectile == null)
                return;

            _pendingProjectileRemoves.Remove(projectile);
            _pendingProjectileAdds.Add(projectile);
        }

        public void UnregisterCannonProjectile(CannonProjectile projectile)
        {
            if (_disposed || projectile == null)
                return;

            _pendingProjectileAdds.Remove(projectile);
            _pendingProjectileRemoves.Remove(projectile);
            RemoveCannonProjectileEntityImmediate(projectile);
        }

        public void RegisterSimpleTower(SimpleTower tower)
        {
            if (_disposed || tower == null)
                return;

            _pendingSimpleTowerRemoves.Remove(tower);
            _pendingSimpleTowerAdds.Add(tower);
        }

        public void UnregisterSimpleTower(SimpleTower tower)
        {
            if (_disposed || tower == null)
                return;

            _pendingSimpleTowerAdds.Remove(tower);
            _pendingSimpleTowerRemoves.Add(tower);
        }

        public void RegisterGuidedProjectile(GuidedProjectile projectile)
        {
            if (_disposed || projectile == null)
                return;

            _pendingGuidedProjectileRemoves.Remove(projectile);
            _pendingGuidedProjectileAdds.Add(projectile);
        }

        public void UnregisterGuidedProjectile(GuidedProjectile projectile)
        {
            if (_disposed || projectile == null)
                return;

            _pendingGuidedProjectileAdds.Remove(projectile);
            _pendingGuidedProjectileRemoves.Remove(projectile);
            RemoveGuidedProjectileEntityImmediate(projectile);
        }

        private void RemoveCannonProjectileEntityImmediate(CannonProjectile projectile)
        {
            if (_aspect == null || !_projectileEntities.TryGetValue(projectile, out var entity))
                return;

            ref var component = ref _aspect.CannonProjectilePool.Get(entity);
            var viewId = component.ViewInstanceId;
            _cannonProjectileByViewId.Remove(viewId);
            _aspect.CannonProjectilePool.Del(entity);
            _projectileEntities.Remove(projectile);
        }

        private void RemoveGuidedProjectileEntityImmediate(GuidedProjectile projectile)
        {
            if (_aspect == null || !_guidedProjectileEntities.TryGetValue(projectile, out var entity))
                return;

            ref var component = ref _aspect.GuidedProjectilePool.Get(entity);
            var viewId = component.ViewInstanceId;
            _guidedProjectileByViewId.Remove(viewId);
            _aspect.GuidedProjectilePool.Del(entity);
            _guidedProjectileEntities.Remove(projectile);
        }

        private void FlushPending()
        {
            if (_disposed || _aspect == null)
                return;

            foreach (var tower in _pendingTowerRemoves)
            {
                if (!_towerEntities.TryGetValue(tower, out var entity))
                    continue;

                ref var component = ref _aspect.CannonTowerPool.Get(entity);
                var viewId = component.ViewInstanceId;
                _cannonTowerByViewId.Remove(viewId);
                _aspect.CannonTowerPool.Del(entity);
                _towerEntities.Remove(tower);
            }

            _pendingTowerRemoves.Clear();

            foreach (var simpleTower in _pendingSimpleTowerRemoves)
            {
                if (!_simpleTowerEntities.TryGetValue(simpleTower, out var entity))
                    continue;

                ref var component = ref _aspect.SimpleTowerPool.Get(entity);
                var viewId = component.ViewInstanceId;
                _simpleTowerByViewId.Remove(viewId);
                _aspect.SimpleTowerPool.Del(entity);
                _simpleTowerEntities.Remove(simpleTower);
            }

            _pendingSimpleTowerRemoves.Clear();

            foreach (var monster in _pendingMonsterRemoves)
            {
                if (!_monsterEntities.TryGetValue(monster, out var entity))
                    continue;

                ref var component = ref _aspect.MonsterPool.Get(entity);
                var viewId = component.ViewInstanceId;
                _monsterByViewId.Remove(viewId);
                _aspect.MonsterPool.Del(entity);
                _monsterEntities.Remove(monster);
            }

            _pendingMonsterRemoves.Clear();

            foreach (var projectile in _pendingProjectileRemoves)
            {
                if (!_projectileEntities.TryGetValue(projectile, out var entity))
                    continue;

                ref var component = ref _aspect.CannonProjectilePool.Get(entity);
                var viewId = component.ViewInstanceId;
                _cannonProjectileByViewId.Remove(viewId);
                _aspect.CannonProjectilePool.Del(entity);
                _projectileEntities.Remove(projectile);
            }

            _pendingProjectileRemoves.Clear();

            foreach (var projectile in _pendingGuidedProjectileRemoves)
            {
                if (!_guidedProjectileEntities.TryGetValue(projectile, out var entity))
                    continue;

                ref var component = ref _aspect.GuidedProjectilePool.Get(entity);
                var viewId = component.ViewInstanceId;
                _guidedProjectileByViewId.Remove(viewId);
                _aspect.GuidedProjectilePool.Del(entity);
                _guidedProjectileEntities.Remove(projectile);
            }

            _pendingGuidedProjectileRemoves.Clear();

            foreach (var tower in _pendingTowerAdds)
            {
                if (tower == null || _towerEntities.ContainsKey(tower))
                    continue;

                var viewId = ++_nextCannonTowerViewId;
                ref var component = ref _aspect.CannonTowerPool.NewEntity(out var entity);
                component.ViewInstanceId = viewId;
                _cannonTowerByViewId[viewId] = tower;
                _towerEntities[tower] = entity;
            }

            _pendingTowerAdds.Clear();

            foreach (var simpleTower in _pendingSimpleTowerAdds)
            {
                if (simpleTower == null || _simpleTowerEntities.ContainsKey(simpleTower))
                    continue;

                var viewId = ++_nextSimpleTowerViewId;
                ref var component = ref _aspect.SimpleTowerPool.NewEntity(out var entity);
                component.ViewInstanceId = viewId;
                _simpleTowerByViewId[viewId] = simpleTower;
                _simpleTowerEntities[simpleTower] = entity;
            }

            _pendingSimpleTowerAdds.Clear();

            foreach (var monster in _pendingMonsterAdds)
            {
                if (monster == null || _monsterEntities.ContainsKey(monster))
                    continue;

                var viewId = ++_nextMonsterViewId;
                ref var component = ref _aspect.MonsterPool.NewEntity(out var entity);
                component.ViewInstanceId = viewId;
                _monsterByViewId[viewId] = monster;
                _monsterEntities[monster] = entity;
            }

            _pendingMonsterAdds.Clear();

            foreach (var projectile in _pendingProjectileAdds)
            {
                if (projectile == null || _projectileEntities.ContainsKey(projectile))
                    continue;

                var viewId = ++_nextCannonProjectileViewId;
                ref var component = ref _aspect.CannonProjectilePool.NewEntity(out var entity);
                component.ViewInstanceId = viewId;
                _cannonProjectileByViewId[viewId] = projectile;
                _projectileEntities[projectile] = entity;
            }

            _pendingProjectileAdds.Clear();

            foreach (var projectile in _pendingGuidedProjectileAdds)
            {
                if (projectile == null || _guidedProjectileEntities.ContainsKey(projectile))
                    continue;

                var viewId = ++_nextGuidedProjectileViewId;
                ref var component = ref _aspect.GuidedProjectilePool.NewEntity(out var entity);

                component.ViewInstanceId = viewId;
                _guidedProjectileByViewId[viewId] = projectile;
                _guidedProjectileEntities[projectile] = entity;
            }

            _pendingGuidedProjectileAdds.Clear();
        }
    }
}