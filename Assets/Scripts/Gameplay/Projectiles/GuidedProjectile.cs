using Bootstrap;
using Config;
using Ecs;
using Pooling;
using UnityEngine;
using VContainer;

public class GuidedProjectile : MonoBehaviour, IAutoInject
{
    private Monster _targetMonster;
    private GuidedProjectileConfig _config;
    private IComponentPoolService _poolService;
    private IEcsGameplayRegistrar _gameplayRegistrar;

    [Inject]
    public void Construct(IComponentPoolService poolService, IEcsGameplayRegistrar gameplayRegistrar)
    {
        _poolService = poolService;
        _gameplayRegistrar = gameplayRegistrar;
    }

    public void Configure(GuidedProjectileConfig config)
    {
        if (config == null)
            throw new System.ArgumentNullException(nameof(config));

        _config = config;
    }

    public GuidedProjectileConfig Config => _config;
    public Monster TargetMonster => _targetMonster;

    public void SetTarget(Monster targetMonster)
    {
        _targetMonster = targetMonster;
    }

    private void OnEnable()
    {
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.RegisterGuidedProjectile(this);
    }

    private void OnDisable()
    {
        _targetMonster = null;
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.UnregisterGuidedProjectile(this);
    }

    public void ReleaseToPool()
    {
        if (_poolService != null)
            _poolService.Release(this);
    }
}