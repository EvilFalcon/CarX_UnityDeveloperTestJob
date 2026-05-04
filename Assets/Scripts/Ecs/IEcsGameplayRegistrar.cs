namespace Ecs
{
    public interface IEcsGameplayRegistrar
    {
        void RegisterCannonTower(CannonTower tower);
        void UnregisterCannonTower(CannonTower tower);
        void RegisterMonster(Monster monster);
        void UnregisterMonster(Monster monster);
        void RegisterCannonProjectile(CannonProjectile projectile);
        void UnregisterCannonProjectile(CannonProjectile projectile);
        void RegisterSimpleTower(SimpleTower tower);
        void UnregisterSimpleTower(SimpleTower tower);
        void RegisterGuidedProjectile(GuidedProjectile projectile);
        void UnregisterGuidedProjectile(GuidedProjectile projectile);
    }
}