using Config;
using UnityEngine;

namespace Pooling
{
    public sealed class MonsterSpawnBinding
    {
        private MonsterConfig _config;
        private GameObject _moveTarget;

        public void Begin(in MonsterConfig config, GameObject moveTarget)
        {
            _config = config;
            _moveTarget = moveTarget;
        }

        public void Apply(Monster monster)
        {
            monster.Configure(_config);
            monster.SetMoveTarget(_moveTarget);
        }
    }
}