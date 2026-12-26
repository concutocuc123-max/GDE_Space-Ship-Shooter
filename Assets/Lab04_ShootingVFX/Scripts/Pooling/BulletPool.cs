using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Lab04
{
    public class BulletPool : MonoBehaviour
    {
        public static BulletPool Instance { get; private set; }

        private readonly Dictionary<BulletProjectile, ObjectPool<BulletProjectile>> _pools = new();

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

        public BulletProjectile Spawn(BulletProjectile prefab)
        {
            if (prefab == null) return null;

            ObjectPool<BulletProjectile> pool = GetOrCreatePool(prefab);
            return pool.Get();
        }

        private ObjectPool<BulletProjectile> GetOrCreatePool(BulletProjectile prefab)
        {
            if (_pools.TryGetValue(prefab, out ObjectPool<BulletProjectile> existingPool))
            {
                return existingPool;
            }

            ObjectPool<BulletProjectile> newPool = null;
            newPool = new ObjectPool<BulletProjectile>(
                createFunc: () =>
                {
                    BulletProjectile created = Instantiate(prefab, transform);
                    created.Initialize(item => newPool.Release(item));
                    return created;
                },
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item =>
                {
                    if (item != null) Destroy(item.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: 15,
                maxSize: 80
            );

            _pools.Add(prefab, newPool);
            return newPool;
        }
    }
}