using System;
using Bootstrap;
using Config;
using Ecs;
using Pooling;
using Targeting;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;

public class Monster : MonoBehaviour, IAutoInject
{
    [FormerlySerializedAs("m_moveTarget")] [SerializeField]
    private GameObject _moveTarget;

    private int _hp;
    private Vector3 _velocity;
    private MonsterConfig _config;
    private MonsterConfig _injectedMonsterDefaults;
    private IMonsterRegistry _monsterRegistry;
    private IEcsGameplayRegistrar _gameplayRegistrar;
    private IComponentPoolService _poolService;

    public Vector3 Velocity => _velocity;
    public Transform Transform => transform;
    public GameObject MoveTarget => _moveTarget;
    public MonsterConfig Config => _config;
    public bool IsDead => _hp <= 0;

    public void SetMoveTarget(GameObject target)
    {
        _moveTarget = target;
    }

    public void Configure(MonsterConfig config)
    {
        if (config == null)
            throw new ArgumentNullException(nameof(config));

        _config = config;
    }

    [Inject]
    public void Construct(
        ITowerDefenseConfigProvider configProvider,
        IMonsterRegistry monsterRegistry,
        IEcsGameplayRegistrar gameplayRegistrar,
        IComponentPoolService poolService)
    {
        _injectedMonsterDefaults = configProvider.Config.Monster;
        _monsterRegistry = monsterRegistry;
        _gameplayRegistrar = gameplayRegistrar;
        _poolService = poolService;
        TryBindAndRegister();
    }

    public void SetVelocity(Vector3 velocity)
    {
        _velocity = velocity;
    }

    public void ApplyDamage(int damage)
    {
        _hp -= damage;
    }

    public void ReleaseToPool()
    {
        if (_poolService != null)
            _poolService.Release(this);
    }

    private void TryBindAndRegister()
    {
        if (_config == null && _injectedMonsterDefaults != null)
            _config = _injectedMonsterDefaults;

        if (_config == null)
            return;

        _hp = _config.MaxHp;
        _velocity = Vector3.zero;

        if (!isActiveAndEnabled)
            return;

        if (_monsterRegistry != null)
            _monsterRegistry.Register(this);

        if (_gameplayRegistrar != null)
            _gameplayRegistrar.RegisterMonster(this);
    }

    private void OnEnable()
    {
        TryBindAndRegister();
    }

    private void OnDisable()
    {
        if (_monsterRegistry != null)
            _monsterRegistry.Unregister(this);
        
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.UnregisterMonster(this);
    }
}