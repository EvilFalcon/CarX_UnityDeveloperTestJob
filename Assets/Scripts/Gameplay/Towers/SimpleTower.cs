using Bootstrap;
using Config;
using Ecs;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;

public class SimpleTower : MonoBehaviour, IAutoInject
{
    [FormerlySerializedAs("m_projectilePrefab")] [SerializeField]
    private GuidedProjectile _projectilePrefab;

    [SerializeField] private Transform _shootPoint;

    private float _cooldown;
    private SimpleTowerConfig _config;
    private GuidedProjectileConfig _projectileConfig;
    private IEcsGameplayRegistrar _gameplayRegistrar;

    [Inject]
    public void Construct(ITowerDefenseConfigProvider configProvider, IEcsGameplayRegistrar gameplayRegistrar)
    {
        _config = configProvider.Config.SimpleTower;
        _projectileConfig = configProvider.Config.GuidedProjectile;
        _gameplayRegistrar = gameplayRegistrar;
    }
    
    public bool TryGetCombatSetup(out Transform shootPoint, out GuidedProjectile projectilePrefab, out SimpleTowerConfig towerConfig,
        out GuidedProjectileConfig projectileConfig)
    {
        shootPoint = _shootPoint;
        projectilePrefab = _projectilePrefab;
        towerConfig = _config;
        projectileConfig = _projectileConfig;

        return projectilePrefab != null && towerConfig != null && projectileConfig != null;
    }

    public void AdvanceCooldown(float deltaTime)
    {
        _cooldown -= deltaTime;
    }

    public bool IsReadyToShoot()
    {
        return _cooldown <= 0f;
    }

    public void ResetCooldown(float value)
    {
        _cooldown = value;
    }

    private void Reset()
    {
        EnsureShootPoint();
    }

    private void OnValidate()
    {
        EnsureShootPoint();
    }

    private void Awake()
    {
        EnsureShootPoint();
    }

    private void EnsureShootPoint()
    {
        if (_shootPoint == null) _shootPoint = transform;
    }

    private void OnEnable()
    {
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.RegisterSimpleTower(this);
    }

    private void OnDisable()
    {
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.UnregisterSimpleTower(this);
    }


}