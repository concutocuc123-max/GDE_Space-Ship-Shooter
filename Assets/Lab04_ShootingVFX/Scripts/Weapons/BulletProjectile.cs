using System;
using System.Collections.Generic;
using Lab02;
using Lab03;
using UnityEngine;

namespace Lab04
{
    [RequireComponent(typeof(Rigidbody))]
    public class BulletProjectile : MonoBehaviour
    {
        [SerializeField] private TrailRenderer _trail;

        private Rigidbody _body;
        private Action<BulletProjectile> _onRelease;
        private WeaponSO _weaponData;
        private float _lifeTimer;
        private bool _isReleased;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            if (_trail == null)
            {
                _trail = GetComponentInChildren<TrailRenderer>();
            }
        }

        public void Initialize(Action<BulletProjectile> onRelease)
        {
            _onRelease = onRelease;
        }

        public void Launch(Vector3 spawnPosition, Vector3 direction, WeaponSO weaponData)
        {
            _weaponData = weaponData;
            _lifeTimer = weaponData.BulletLifetime;
            _isReleased = false;

            transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(direction));
            gameObject.SetActive(true);

            if (_trail != null)
            {
                _trail.Clear();
            }

            _body.linearVelocity = direction * weaponData.BulletSpeed;
            _body.angularVelocity = Vector3.zero;
        }

        private void Update()
        {
            if (_isReleased) return;

            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f)
            {
                ReleaseSelf();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_isReleased || _weaponData == null) return;

            ContactPoint contact = collision.GetContact(0);
            Vector3 hitPoint = contact.point;
            Vector3 hitNormal = contact.normal;

            SpawnHitEffect(hitPoint, hitNormal);
            ApplyDamage(collision, hitPoint);
            ReleaseSelf();
        }

        private void SpawnHitEffect(Vector3 hitPoint, Vector3 hitNormal)
        {
            if (_weaponData.HitEffectPrefab != null && EffectPool.Instance != null)
            {
                Quaternion rot = hitNormal.sqrMagnitude > 0.001f
                    ? Quaternion.LookRotation(hitNormal)
                    : Quaternion.identity;
                EffectPool.Instance.Play(_weaponData.HitEffectPrefab, hitPoint, rot);
            }

            if (_weaponData.HitClip != null)
            {
                AudioManager.Instance?.PlaySfx(_weaponData.HitClip, 0.8f);
            }
        }

        private void ApplyDamage(Collision collision, Vector3 hitPoint)
        {
            if (_weaponData.ExplosionRadius > 0f)
            {
                ApplyExplosionDamage(hitPoint);
                return;
            }

            IDamageable damageable = collision.collider.GetComponentInParent<IDamageable>();
            damageable?.TakeDamage(_weaponData.Damage);

            if (collision.rigidbody != null)
            {
                Vector3 pushDir = _body.linearVelocity.sqrMagnitude > 0.01f
                    ? _body.linearVelocity.normalized
                    : transform.forward;
                collision.rigidbody.AddForce(pushDir * _weaponData.HitForce, ForceMode.Impulse);
            }
        }

        private void ApplyExplosionDamage(Vector3 center)
        {
            Collider[] hits = Physics.OverlapSphere(center, _weaponData.ExplosionRadius);
            HashSet<IDamageable> damagedTargets = new();

            foreach (Collider col in hits)
            {
                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target != null && damagedTargets.Add(target))
                {
                    target.TakeDamage(_weaponData.Damage);
                }

                if (col.attachedRigidbody != null)
                {
                    col.attachedRigidbody.AddExplosionForce(
                        _weaponData.ExplosionForce,
                        center,
                        _weaponData.ExplosionRadius,
                        1f,
                        ForceMode.Impulse
                    );
                }
            }
        }

        private void ReleaseSelf()
        {
            if (_isReleased) return;
            _isReleased = true;

            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;

            if (_onRelease != null)
            {
                _onRelease.Invoke(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}