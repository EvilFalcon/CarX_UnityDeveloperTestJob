using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Pooling
{
    public sealed class ComponentPoolService : IComponentPoolService
    {
        private readonly Dictionary<Object, object> _pools =
            new(ReferenceEqualityComparer.Instance);

        private readonly IObjectResolver _resolver;

        public ComponentPoolService(IObjectResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public T Get<T>(T prefab, Vector3 position, Quaternion rotation, Action<T> prepareInstance = null) where T : Component
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));

            if (!_pools.TryGetValue(prefab, out var poolContainer))
            {
                poolContainer = new ComponentPool<T>(prefab, _resolver);
                _pools[prefab] = poolContainer;
            }

            var pool = (ComponentPool<T>)poolContainer;
            
            return pool.Get(position, rotation, prepareInstance);
        }

        public void Release<T>(T instance) where T : Component
        {
            if (instance == null) return;

            var pooled = instance.GetComponent<PooledInstance>();
            var poolKey = pooled != null ? pooled.SourcePrefab : null;

            if (pooled == null || poolKey == null)
            {
                Object.Destroy(instance.gameObject);
                return;
            }

            if (!_pools.TryGetValue(poolKey, out var poolContainer))
            {
                Object.Destroy(instance.gameObject);
                return;
            }

            var poolBase = (IComponentPool)poolContainer;
            poolBase.Release(instance);
        }

        private interface IComponentPool
        {
            void Release(Component instance);
        }
        
        private sealed class ReferenceEqualityComparer : IEqualityComparer<Object>
        {
            internal static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

            public bool Equals(UnityEngine.Object x, UnityEngine.Object y) => ReferenceEquals(x, y);

            public int GetHashCode(UnityEngine.Object obj) => RuntimeHelpers.GetHashCode(obj);
        }

        private sealed class ComponentPool<T> : IComponentPool where T : Component
        {
            private readonly T _prefab;
            private readonly Stack<T> _stack = new Stack<T>();
            private readonly IObjectResolver _resolver;

            public ComponentPool(T prefab, IObjectResolver resolver)
            {
                _prefab = prefab;
                _resolver = resolver;
            }

            public T Get(Vector3 position, Quaternion rotation, Action<T> prepareInstance)
            {
                T instance;

                while (_stack.Count > 0)
                {
                    instance = _stack.Pop();
                    
                    if (instance != null) 
                        return Activate(instance, position, rotation, prepareInstance);
                }

                instance = Object.Instantiate(_prefab, position, rotation);
                instance.gameObject.SetActive(false);
                _resolver.InjectGameObject(instance.gameObject);
                var pooled = instance.gameObject.GetComponent<PooledInstance>();
                
                if (pooled == null)
                    pooled = instance.gameObject.AddComponent<PooledInstance>();
                
                pooled.SourcePrefab = _prefab;
                
                return Activate(instance, position, rotation, prepareInstance);
            }

            private static T Activate(T instance, Vector3 position, Quaternion rotation, Action<T> prepareInstance)
            {
                var instanceTransform = instance.transform;
                instanceTransform.SetPositionAndRotation(position, rotation);
                var pooled = instance.GetComponent<PooledInstance>();
                
                if (pooled != null)
                    pooled.IsInPool = false;
                
                if (prepareInstance != null)
                    prepareInstance.Invoke(instance);
                
                instance.gameObject.SetActive(true);
                
                return instance;
            }

            public void Release(Component instance)
            {
                if (instance is not T typedInstance) return;

                var pooled = typedInstance.GetComponent<PooledInstance>();
                
                if (pooled != null && pooled.IsInPool) return;

                if (pooled != null)
                    pooled.IsInPool = true;
                
                typedInstance.gameObject.SetActive(false);
                _stack.Push(typedInstance);
            }
        }
    }
}