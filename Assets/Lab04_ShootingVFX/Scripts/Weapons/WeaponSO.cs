using UnityEngine;

namespace Lab04
{
    [CreateAssetMenu(fileName = "Weapon_New", menuName = "Lab04/Weapon")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Info")]
        public string WeaponName = "Pistol";

        [Header("Shooting")]
        public bool IsAutomatic;
        public float FireRate = 4f;
        public float BulletSpeed = 40f;
        public float BulletLifetime = 3f;
        public int Damage = 1;
        public float HitForce = 6f;

        [Header("Area Damage (0 = Single Target)")]
        public float ExplosionRadius;
        public float ExplosionForce = 12f;

        [Header("Prefabs & Audio")]
        public BulletProjectile BulletPrefab;
        public PooledEffect HitEffectPrefab;
        public AudioClip FireClip;
        public AudioClip HitClip;
    }
}