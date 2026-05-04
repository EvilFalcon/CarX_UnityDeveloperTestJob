using System.Collections.Generic;

namespace Targeting
{
    public sealed class MonsterRegistry : IMonsterRegistry
    {
        private readonly HashSet<Monster> _alive = new HashSet<Monster>();

        /// <summary>
        /// Итерация как по множеству; порядок не гарантирован.
        /// </summary>
        public IEnumerable<Monster> Alive => _alive;

        public void Register(Monster monster)
        {
            if (monster == null) return;

            _alive.Add(monster);
        }

        public void Unregister(Monster monster)
        {
            if (monster == null) return;

            _alive.Remove(monster);
        }
    }
}