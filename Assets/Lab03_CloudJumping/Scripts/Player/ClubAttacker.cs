using System.Collections.Generic;
using DG.Tweening;
using Lab02;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab03
{
    public class ClubAttacker : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private Transform _attackPoint;
        [SerializeField] private float _attackRadius = 1.4f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _attackCooldown = 0.4f;
        [SerializeField] private LayerMask _enemyMask;

        [Header("Club Swing Animation")]
        [SerializeField] private Transform _clubPivot;
        [SerializeField] private Vector3 _swingEulerOffset = new Vector3(95f, 0f, 0f);
        [SerializeField] private float _swingDuration = 0.12f;
        [SerializeField] private AudioClip _swingClip;

        private PlayerMover _playerMover;
        private PlayerStats _playerStats;
        private Sequence _swingSequence;
        private Vector3 _defaultClubEuler;
        private float _cooldownTimer;
        private bool _canAttack = true;

        private void Awake()
        {
            _playerMover = GetComponent<PlayerMover>();
            _playerStats = GetComponent<PlayerStats>();
            if (_clubPivot != null)
            {
                _defaultClubEuler = _clubPivot.localEulerAngles;
            }
        }

        private void OnDestroy()
        {
            _swingSequence?.Kill();
            if (_clubPivot != null) _clubPivot.DOKill();
        }

        private void Update()
        {
            if (CloudGameManager.Instance != null && (!CloudGameManager.Instance.IsPlaying || CloudGameManager.Instance.IsPaused))
                return;

            if (_playerStats != null && _playerStats.IsDead) return;

            if (!_canAttack)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f) _canAttack = true;
            }

            if (IsAttackInputPressed() && _canAttack)
            {
                PerformAttack();
            }
        }

        private bool IsAttackInputPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.jKey.wasPressedThisFrame) return true;

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return false;
                return true;
            }

            return false;
        }

        private void PerformAttack()
        {
            _canAttack = false;
            _cooldownTimer = _attackCooldown;

            PlaySwingAnimation();

            if (_swingClip != null)
            {
                AudioManager.Instance?.PlaySfx(_swingClip, 0.8f);
            }

            Vector3 attackCenter = GetAttackCenter();
            Collider[] hits = Physics.OverlapSphere(
                attackCenter,
                _attackRadius,
                _enemyMask,
                QueryTriggerInteraction.Collide
            );

            HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
            foreach (Collider hit in hits)
            {
                IDamageable target = hit.GetComponentInParent<IDamageable>();
                if (target != null && !ReferenceEquals(target, _playerStats) && damagedTargets.Add(target))
                {
                    target.TakeDamage(_damage);
                }
            }
        }

        private Vector3 GetAttackCenter()
        {
            if (_attackPoint != null) return _attackPoint.position;

            int facing = _playerMover != null ? _playerMover.FacingDirection : 1;
            return transform.position + Vector3.up * 0.9f + Vector3.right * (facing * 1.0f);
        }

        private void PlaySwingAnimation()
        {
            if (_clubPivot == null) return;

            _swingSequence?.Kill();
            _clubPivot.DOKill();
            _clubPivot.localEulerAngles = _defaultClubEuler;

            _swingSequence = DOTween.Sequence()
                .Append(_clubPivot.DOLocalRotate(_defaultClubEuler + _swingEulerOffset, _swingDuration).SetEase(Ease.OutQuad))
                .Append(_clubPivot.DOLocalRotate(_defaultClubEuler, _swingDuration * 1.4f).SetEase(Ease.InOutSine))
                .SetLink(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = _attackPoint != null
                ? _attackPoint.position
                : transform.position + Vector3.up * 0.9f + Vector3.right;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center, _attackRadius);
        }
    }
}