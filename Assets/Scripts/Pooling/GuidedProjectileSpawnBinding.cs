using Config;

namespace Pooling
{
    public sealed class GuidedProjectileSpawnBinding
    {
        private GuidedProjectileConfig _config;
        private Monster _target;

        public void Begin(in GuidedProjectileConfig config, Monster target)
        {
            _config = config;
            _target = target;
        }

        public void Apply(GuidedProjectile projectile)
        {
            projectile.Configure(_config);
            projectile.SetTarget(_target);
        }
    }
}