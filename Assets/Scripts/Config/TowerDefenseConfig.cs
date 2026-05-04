using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "CarX/TowerDefense Config", fileName = "TowerDefenseConfig")]
    public sealed class TowerDefenseConfig : ScriptableObject
    {
        [SerializeField] private MonsterConfig _monster = new();
        [SerializeField] private SpawnerConfig _spawner = new();
        [SerializeField] private CannonTowerConfig _cannonTower = new();
        [SerializeField] private SimpleTowerConfig _simpleTower = new();
        [SerializeField] private CannonProjectileConfig _cannonProjectile = new();
        [SerializeField] private GuidedProjectileConfig _guidedProjectile = new();

        public MonsterConfig Monster => _monster;
        public SpawnerConfig Spawner => _spawner;
        public CannonTowerConfig CannonTower => _cannonTower;
        public SimpleTowerConfig SimpleTower => _simpleTower;
        public CannonProjectileConfig CannonProjectile => _cannonProjectile;
        public GuidedProjectileConfig GuidedProjectile => _guidedProjectile;
    }

    [System.Serializable]
    public sealed class MonsterConfig
    {
        public float MoveSpeed = 0.1f;
        public int MaxHp = 30;
        public float ReachDistance = 0.3f;
        public float HitRadius = 0.4f;
    }

    [System.Serializable]
    public sealed class SpawnerConfig
    {
        public float SpawnInterval = 3f;
    }

    [System.Serializable]
    public sealed class CannonTowerConfig
    {
        public float ShootInterval = 0.5f;
        public float Range = 4f;
        public float TurnSpeedDegPerSec = 720f;
        public float FireAngleToleranceDeg = 28f;
        public float AimDirectionSmoothing = 12f;
        public bool ForbidBarrelDepression = true;
        public bool PreferMortarHighArc = true;
        public float BarrelPitchEulerSign = -1f;
    }

    [System.Serializable]
    public sealed class SimpleTowerConfig
    {
        public float ShootInterval = 0.5f;
        public float Range = 4f;
    }

    [System.Serializable]
    public sealed class CannonProjectileConfig
    {
        public float Speed = 2f;
        public int Damage = 10;
        public float HitRadius = 0.2f;
        public float MaxTravelDistance = 40f;
        public float BallisticDownAcceleration = 9.81f;
    }

    [System.Serializable]
    public sealed class GuidedProjectileConfig
    {
        public float Speed = 2f;
        public int Damage = 10;
        public float HitRadius = 0.2f;
    }
}

