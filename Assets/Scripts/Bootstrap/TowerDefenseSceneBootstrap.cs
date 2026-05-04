using Ecs;
using UnityEngine;
using VContainer;

namespace Bootstrap
{
    public sealed class TowerDefenseSceneBootstrap : MonoBehaviour, IAutoInject
    {
        [SerializeField] private CannonTower[] _cannonTowers;
        [SerializeField] private SimpleTower[] _simpleTowers;
        [SerializeField] private Monster[] _monsters;

        private IEcsGameplayRegistrar _registrar;

        [Inject]
        public void Construct(IEcsGameplayRegistrar registrar)
        {
            _registrar = registrar;
        }

        private void Start()
        {
            if (_registrar == null)
                return;

            RegisterArray(_cannonTowers, _registrar.RegisterCannonTower);
            RegisterArray(_simpleTowers, _registrar.RegisterSimpleTower);
            RegisterArray(_monsters, _registrar.RegisterMonster);
        }

        private static void RegisterArray<T>(T[] items, System.Action<T> register)
            where T : Object
        {
            if (items == null) return;

            for (var itemIndex = 0; itemIndex < items.Length; itemIndex++)
            {
                var item = items[itemIndex];
                if (item != null)
                    register(item);
            }
        }
    }
}