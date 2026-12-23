using System;
using System.Collections;
using Lab02;
using UnityEngine;

namespace Lab03
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [Header("Health")]
        [SerializeField] private int _maxHp = 5;
        [SerializeField] private float _invincibleDuration = 1f;

        [Header("Energy")]
        [SerializeField] private float _maxEnergy = 100f;
        [SerializeField] private float _startEnergy = 60f;
        [SerializeField] private float _energyRegenPerSecond = 0f;

        [Header("Visual & Audio")]
        [SerializeField] private Renderer _bodyRenderer;
        [SerializeField] private Color _hurtEmissionColor = Color.red;
        [SerializeField] private AudioClip _hurtClip;

        public event Action<int, int> onHpChanged;
        public event Action<float, float> onEnergyChanged;
        public event Action onDied;

        private int _currentHp;
        private float _currentEnergy;
        private bool _isInvincible;
        private bool _isDead;
        private Material _runtimeMaterial;

        public int CurrentHp => _currentHp;
        public int MaxHp => _maxHp;
        public float CurrentEnergy => _currentEnergy;
        public float MaxEnergy => _maxEnergy;
        public bool IsDead => _isDead;

        private void Awake()
        {
            _currentHp = _maxHp;
            _currentEnergy = Mathf.Clamp(_startEnergy, 0f, _maxEnergy);

            if (_bodyRenderer != null)
            {
                _runtimeMaterial = _bodyRenderer.material;
            }
        }

        private void Start()
        {
            onHpChanged?.Invoke(_currentHp, _maxHp);
            onEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        }

        private void Update()
        {
            if (_isDead || _energyRegenPerSecond <= 0f || _currentEnergy >= _maxEnergy) return;

            AddEnergy(_energyRegenPerSecond * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isDead) return;

            if (other.TryGetComponent(out ICollectable collectable))
            {
                collectable.Collect(gameObject);
            }
        }

        public void TakeDamage(int damage)
        {
            if (_isDead || _isInvincible || damage <= 0) return;

            _currentHp = Mathf.Max(0, _currentHp - damage);
            onHpChanged?.Invoke(_currentHp, _maxHp);

            if (_hurtClip != null)
            {
                AudioManager.Instance?.PlaySfx(_hurtClip, 0.9f);
            }

            if (_currentHp <= 0)
            {
                Die();
                return;
            }

            StartCoroutine(InvincibleCoroutine());
        }

        public void Heal(int amount)
        {
            if (_isDead || amount <= 0) return;

            _currentHp = Mathf.Min(_maxHp, _currentHp + amount);
            onHpChanged?.Invoke(_currentHp, _maxHp);
        }

        public void AddEnergy(float amount)
        {
            if (_isDead || amount <= 0f) return;

            _currentEnergy = Mathf.Min(_maxEnergy, _currentEnergy + amount);
            onEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        }

        public bool HasEnoughEnergy(float cost)
        {
            return !_isDead && _currentEnergy >= cost;
        }

        public bool TryConsumeEnergy(float cost)
        {
            if (!HasEnoughEnergy(cost)) return false;

            _currentEnergy = Mathf.Max(0f, _currentEnergy - cost);
            onEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
            return true;
        }

        public void KillImmediately()
        {
            if (_isDead) return;

            _currentHp = 0;
            onHpChanged?.Invoke(_currentHp, _maxHp);
            Die();
        }

        private void Die()
        {
            _isDead = true;
            if (TryGetComponent(out PlayerMover mover))
            {
                mover.SetMovementLocked(true);
            }
            onDied?.Invoke();
        }

        private IEnumerator InvincibleCoroutine()
        {
            _isInvincible = true;

            if (_runtimeMaterial != null)
            {
                _runtimeMaterial.EnableKeyword("_EMISSION");
                _runtimeMaterial.SetColor("_EmissionColor", _hurtEmissionColor * 0.6f);
            }

            yield return new WaitForSeconds(_invincibleDuration);

            if (_runtimeMaterial != null)
            {
                _runtimeMaterial.SetColor("_EmissionColor", Color.black);
            }

            _isInvincible = false;
        }
    }
}