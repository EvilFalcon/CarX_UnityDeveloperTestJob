using System.Collections.Generic;

namespace Targeting
{
    public interface IMonsterRegistry
    {
        IEnumerable<Monster> Alive { get; }
        void Register(Monster monster);
        void Unregister(Monster monster);
    }
}