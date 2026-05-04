namespace Ecs
{
	public interface IGameplayViewLookup
	{
		bool TryGetCannonTower(int viewInstanceId, out CannonTower tower);
		bool TryGetSimpleTower(int viewInstanceId, out SimpleTower tower);
		bool TryGetMonster(int viewInstanceId, out Monster monster);
		bool TryGetCannonProjectile(int viewInstanceId, out CannonProjectile projectile);
		bool TryGetGuidedProjectile(int viewInstanceId, out GuidedProjectile projectile);
	}
}
