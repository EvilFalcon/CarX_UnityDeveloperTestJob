using Bootstrap;
using Config;
using Pooling;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;

public class Spawner : MonoBehaviour, IAutoInject
{
    [FormerlySerializedAs("m_moveTarget")] [SerializeField]
    private GameObject _moveTarget;

    [SerializeField] private Monster _monsterPrefab;

    private float _cooldown;
    private Monster _runtimePrefab;
    private SpawnerConfig _spawnerConfig;
    private MonsterConfig _monsterConfig;
    private IComponentPoolService _poolService;
    private MonsterSpawnBinding _monsterSpawnBinding;
    private System.Action<Monster> _applyMonsterSpawn;

    [Inject]
    public void Construct(
        ITowerDefenseConfigProvider configProvider,
        IComponentPoolService poolService,
        MonsterSpawnBinding monsterSpawnBinding)
    {
        _spawnerConfig = configProvider.Config.Spawner;
        _monsterConfig = configProvider.Config.Monster;
        _poolService = poolService;
        _monsterSpawnBinding = monsterSpawnBinding;
        _applyMonsterSpawn = monsterSpawnBinding.Apply;
    }

    private void Update()
    {
        _cooldown -= Time.deltaTime;
        
        if (_cooldown > 0f)
            return;
        
        _monsterSpawnBinding.Begin(_monsterConfig, _moveTarget);
        _poolService.Get(_monsterPrefab, transform.position, Quaternion.identity, _applyMonsterSpawn);

        _cooldown = _spawnerConfig.SpawnInterval;
    }
}