using System;
using Lab02;
using Lab03;
using UnityEngine;

namespace Lab04
{
    public class TargetCrate : MonoBehaviour, IDamageable
    {
        [Header("Stats")]
        [SerializeField] private int _maxHp = 3;

        [Header("Effects & Audio")]
        [SerializeField] private PooledEffect _destroyEffectPrefab;
        [SerializeField] private AudioClip _hitClip;
        [SerializeField] private AudioClip _destroyClip;

        public event Action<TargetCrate> onDestroyed;

        private int _currentHp;
        private bool _isDestroyed;

        private void Awake()
        {
            _currentHp = _maxHp;
        }

        public void TakeDamage(int damage)
        {
            if (_isDestroyed || damage <= 0) return;

            _currentHp -= damage;
            if (_currentHp <= 0)
            {
                DestroyCrate();
            }
            else if (_hitClip != null)
            {
                AudioManager.Instance?.PlaySfx(_hitClip, 0.7f);
            }
        }

        private void DestroyCrate()
        {
            _isDestroyed = true;

            if (_destroyEffectPrefab != null && EffectPool.Instance != null)
            {
                EffectPool.Instance.Play(_destroyEffectPrefab, transform.position, Quaternion.identity);
            }

            if (_destroyClip != null)
            {
                AudioManager.Instance?.PlaySfx(_destroyClip, 0.9f);
            }

            onDestroyed?.Invoke(this);
            Destroy(gameObject);
        }
    }
}