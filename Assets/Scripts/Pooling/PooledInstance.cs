using UnityEngine;

namespace Pooling
{
    public sealed class PooledInstance : MonoBehaviour
    {
        public Object SourcePrefab;
        public bool IsInPool;
    }
}