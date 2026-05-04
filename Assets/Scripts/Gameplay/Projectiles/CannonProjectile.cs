using Bootstrap;
using Config;
using Ecs;
using Pooling;
using UnityEngine;
using VContainer;

public class CannonProjectile : MonoBehaviour, IAutoInject
{
	private CannonProjectileConfig _config;
	private Vector3 _velocity;
	private bool _launched;
	private IComponentPoolService _poolService;
	private IEcsGameplayRegistrar _gameplayRegistrar;

	public float ProjectileSpeed => _config != null ? _config.Speed : 0f;

	[Inject]
	public void Construct(IComponentPoolService poolService, IEcsGameplayRegistrar gameplayRegistrar)
	{
		_poolService = poolService;
		_gameplayRegistrar = gameplayRegistrar;
	}

	public void Configure(CannonProjectileConfig config)
	{
		if (config == null)
			throw new System.ArgumentNullException(nameof(config));
		
		_config = config;
		_launched = false;
	}

	public void BindLaunchVelocity(Vector3 worldVelocity)
	{
		if (_config == null)
			return;
		
		_velocity = worldVelocity;
		_launched = true;
		
		if (_velocity.sqrMagnitude > 1e-8f)
			transform.rotation = Quaternion.LookRotation(_velocity.normalized);
	}

	public void StepBallistic(float deltaTime)
	{
		if (!_launched || _config == null || deltaTime <= 0f)
			return;
		
		_velocity += Vector3.down * (_config.BallisticDownAcceleration * deltaTime);
		transform.position += _velocity * deltaTime;
		
		if (_velocity.sqrMagnitude > 1e-8f)
			transform.rotation = Quaternion.LookRotation(_velocity.normalized);
	}

	public CannonProjectileConfig Config
	{
		get { return _config; }
	}

	public Vector3 SpawnPosition { get; private set; }

	private void OnEnable()
	{
		SpawnPosition = transform.position;
		if (_gameplayRegistrar != null)
			_gameplayRegistrar.RegisterCannonProjectile(this);
	}

	private void OnDisable()
	{
		if (_gameplayRegistrar != null)
			_gameplayRegistrar.UnregisterCannonProjectile(this);
	}

	public void ReleaseToPool()
	{
		if (_poolService != null)
			_poolService.Release(this);
	}
}
