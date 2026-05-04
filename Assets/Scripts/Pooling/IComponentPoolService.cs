using System;
using UnityEngine;

namespace Pooling
{
    public interface IComponentPoolService
    {
        T Get<T>(T prefab, Vector3 position, Quaternion rotation, Action<T> prepareInstance = null) where T : Component;
        void Release<T>(T instance) where T : Component;
    }
}

