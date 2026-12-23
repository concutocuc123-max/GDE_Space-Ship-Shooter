using DG.Tweening;
using Lab02;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class FlyingMonster : MonoBehaviour, IDamageable
    {
        [Header("Movement")]
        [SerializeField] private float _flySpeed = 3.5f;
        [SerializeField] private float _patrolDistance = 5f;
        [SerializeField] private float _bobAmplitude = 0.25f;
        [SerializeField] private float _bobFrequency = 2.5f;

        [Header("Combat")]
        [SerializeField] private int _maxHp = 1;
        [SerializeField] private int _contactDamage = 1;
        [SerializeField] private int _killBonusScore = 25;
        [SerializeField] private AudioClip _defeatClip;

        private Rigidbody _body;
        private Vector3 _originPosition;
        private int _currentHp;
        private int _direction = -1;
        private bool _isAlive = true;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.useGravity = false;

            Collider col = GetComponent<Collider>();
            col.isTrigger = true;

            _originPosition = transform.position;
            _currentHp = _maxHp;
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        private void FixedUpdate()
        {
            if (!_isAlive) return;

            Vector3 nextPos = _body.position;
            nextPos.x += _direction * _flySpeed * Time.fixedDeltaTime;

            if (nextPos.x <= _originPosition.x - _patrolDistance)
            {
                nextPos.x = _originPosition.x - _patrolDistance;
                _direction = 1;
                UpdateFacing();
            }
            else if (nextPos.x >= _originPosition.x + _patrolDistance)
            {
                nextPos.x = _originPosition.x + _patrolDistance;
                _direction = -1;
                UpdateFacing();
            }

            nextPos.y = _originPosition.y + Mathf.Sin(Time.time * _bobFrequency) * _bobAmplitude;
            _body.MovePosition(nextPos);
        }

        private void UpdateFacing()
        {
            float yaw = _direction > 0 ? 90f : -90f;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isAlive) return;
            if (!other.CompareTag("Player")) return;

            if (other.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(_contactDamage);
            }
        }

        public void TakeDamage(int damage)
        {
            if (!_isAlive || damage <= 0) return;

            _currentHp -= damage;
            if (_currentHp <= 0)
            {
                Defeat();
            }
        }

        private void Defeat()
        {
            _isAlive = false;
            GetComponent<Collider>().enabled = false;

            if (_defeatClip != null)
            {
                AudioManager.Instance?.PlaySfx(_defeatClip, 0.9f);
            }

            CloudGameManager.Instance?.AddBonusScore(_killBonusScore);

            transform.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InBack)
                .SetLink(gameObject)
                .OnComplete(() => Destroy(gameObject));
        }
    }
}