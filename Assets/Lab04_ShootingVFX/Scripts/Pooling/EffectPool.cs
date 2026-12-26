using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Lab04
{
    public class EffectPool : MonoBehaviour
    {
        public static EffectPool Instance { get; private set; }

        private readonly Dictionary<PooledEffect, ObjectPool<PooledEffect>> _pools = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Play(PooledEffect prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return;

            ObjectPool<PooledEffect> pool = GetOrCreatePool(prefab);
            PooledEffect instance = pool.Get();
            instance.PlayAt(position, rotation);
        }

        private ObjectPool<PooledEffect> GetOrCreatePool(PooledEffect prefab)
        {
            if (_pools.TryGetValue(prefab, out ObjectPool<PooledEffect> existingPool))
            {
                return existingPool;
            }

            ObjectPool<PooledEffect> newPool = null;
            newPool = new ObjectPool<PooledEffect>(
                createFunc: () =>
                {
                    PooledEffect created = Instantiate(prefab, transform);
                    created.Initialize(item => newPool.Release(item));
                    return created;
                },
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item =>
                {
                    if (item != null) Destroy(item.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: 10,
                maxSize: 60
            );

            _pools.Add(prefab, newPool);
            return newPool;
        }
    }
}