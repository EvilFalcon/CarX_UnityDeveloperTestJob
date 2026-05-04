using Config;
using UnityEngine;

namespace Pooling
{
    public sealed class CannonProjectileSpawnBinding
    {
        private CannonProjectileConfig _config;
        private Vector3 _velocity;

        public void Begin(in CannonProjectileConfig config, Vector3 launchVelocity)
        {
            _config = config;
            _velocity = launchVelocity;
        }

        public void Apply(CannonProjectile projectile)
        {
            projectile.Configure(_config);
            projectile.BindLaunchVelocity(_velocity);
        }
    }
}