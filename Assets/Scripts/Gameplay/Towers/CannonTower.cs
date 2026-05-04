using Bootstrap;
using Config;
using Ecs;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;

public class CannonTower : MonoBehaviour, IAutoInject
{
    [FormerlySerializedAs("m_projectilePrefab")] [SerializeField]
    private CannonProjectile _projectilePrefab;

    [SerializeField] private Transform _barrelTransform;
    [SerializeField] private Transform _muzzleEnd;

    [FormerlySerializedAs("m_shootPoint")] [SerializeField]
    private Transform _shootPoint;

    private Transform SpawnOrigin => _muzzleEnd != null ? _muzzleEnd : (_shootPoint != null ? _shootPoint : transform);

    private float _cooldown;
    private CannonTowerConfig _config;
    private CannonProjectileConfig _projectileConfig;
    private Vector3 _smoothedAimDirection;
    private IEcsGameplayRegistrar _gameplayRegistrar;

    [Inject]
    public void Construct(ITowerDefenseConfigProvider configProvider, IEcsGameplayRegistrar gameplayRegistrar)
    {
        _config = configProvider.Config.CannonTower;
        _projectileConfig = configProvider.Config.CannonProjectile;
        _gameplayRegistrar = gameplayRegistrar;
    }
    
    public void UpdateBallisticAim(Vector3 launchDirectionWorld, float smoothingRate, float deltaTime, float turnSpeedDegPerSec, out float aimErrorDeg)
    {
        var targetDir = launchDirectionWorld.sqrMagnitude > 1e-8f
            ? launchDirectionWorld.normalized
            : transform.forward;

        if (_smoothedAimDirection.sqrMagnitude < 1e-6f)
            _smoothedAimDirection = targetDir;

        if (smoothingRate <= 0f)
            _smoothedAimDirection = targetDir;
        else
        {
            var exponentialBlendFactor = 1f - Mathf.Exp(-smoothingRate * deltaTime);
            _smoothedAimDirection = Vector3.Slerp(_smoothedAimDirection, targetDir, exponentialBlendFactor).normalized;
        }

        var smoothedAimDirection = _smoothedAimDirection;
        var maxTurnDegreesThisFrame = turnSpeedDegPerSec * deltaTime;

        if (_barrelTransform != null && _barrelTransform != transform)
        {
            var horizontal = Vector3.ProjectOnPlane(smoothedAimDirection, Vector3.up);
            if (horizontal.sqrMagnitude < 1e-8f)
                horizontal = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            horizontal.Normalize();

            var yawRotation = Quaternion.LookRotation(horizontal, Vector3.up);

            transform.rotation = turnSpeedDegPerSec > 0f 
                ? Quaternion.RotateTowards(transform.rotation, yawRotation, maxTurnDegreesThisFrame) 
                : yawRotation;

            var pitchPivot = _barrelTransform.parent != null 
                ? _barrelTransform.parent 
                : transform;
            
            var directionForBarrelPitch = smoothedAimDirection;

            if (_config != null && _config.ForbidBarrelDepression && directionForBarrelPitch.y < 0f)
            {
                directionForBarrelPitch = Vector3.ProjectOnPlane(directionForBarrelPitch, Vector3.up);

                if (directionForBarrelPitch.sqrMagnitude < 1e-6f)
                    directionForBarrelPitch = Vector3.ProjectOnPlane(pitchPivot.forward, Vector3.up);
                
                directionForBarrelPitch.Normalize();
            }

            var localAim = Quaternion.Inverse(pitchPivot.rotation) * directionForBarrelPitch;
            var rawPitchDeg = Mathf.Atan2(localAim.y, localAim.z) * Mathf.Rad2Deg;
            var desiredPitch = rawPitchDeg;

            if (_config != null && Mathf.Abs(_config.BarrelPitchEulerSign) > 1e-4f)
                desiredPitch *= _config.BarrelPitchEulerSign;

            var barrelLocalEuler = _barrelTransform.localEulerAngles;

            barrelLocalEuler.x = turnSpeedDegPerSec > 0f 
                ? Mathf.MoveTowardsAngle(barrelLocalEuler.x, desiredPitch, maxTurnDegreesThisFrame) 
                : desiredPitch;
            
            _barrelTransform.localRotation = Quaternion.Euler(barrelLocalEuler.x, barrelLocalEuler.y, barrelLocalEuler.z);
        }
        else
        {
            var aimDirection = smoothedAimDirection;

            if (_config != null && _config.ForbidBarrelDepression && aimDirection.y < 0f)
            {
                aimDirection = Vector3.ProjectOnPlane(aimDirection, Vector3.up);
                if (aimDirection.sqrMagnitude < 1e-6f) aimDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
                
                aimDirection.Normalize();
            }

            var desiredTowerFacing = Quaternion.LookRotation(aimDirection, Vector3.up);
            transform.rotation = turnSpeedDegPerSec > 0f 
                ? Quaternion.RotateTowards(transform.rotation, desiredTowerFacing, maxTurnDegreesThisFrame) 
                : desiredTowerFacing;
        }

        Transform boreAxis;
        
        if (_muzzleEnd != null)
            boreAxis = _muzzleEnd;
        else if (_barrelTransform != null && _barrelTransform != transform)
            boreAxis = _barrelTransform;
        else
            boreAxis = SpawnOrigin;

        var referenceAimDirection = launchDirectionWorld.sqrMagnitude > 1e-8f ? launchDirectionWorld.normalized : smoothedAimDirection;
        aimErrorDeg = Vector3.Angle(boreAxis.forward, referenceAimDirection);
    }

    public bool TryGetCombatSetup(out Transform spawnOrigin, out CannonProjectile projectilePrefab, out CannonTowerConfig towerConfig,
        out CannonProjectileConfig projectileConfig)
    {
        spawnOrigin = SpawnOrigin;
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
        EnsureTowerTransforms();
    }

    private void OnValidate()
    {
        EnsureTowerTransforms();
    }

    private void Awake()
    {
        EnsureTowerTransforms();
    }

    private void EnsureTowerTransforms()
    {
        if (_muzzleEnd == null && _shootPoint == null)
            _shootPoint = transform;
    }
    
    private void OnEnable()
    {
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.RegisterCannonTower(this);
    }

    private void OnDisable()
    {
        if (_gameplayRegistrar != null)
            _gameplayRegistrar.UnregisterCannonTower(this);
    }
}