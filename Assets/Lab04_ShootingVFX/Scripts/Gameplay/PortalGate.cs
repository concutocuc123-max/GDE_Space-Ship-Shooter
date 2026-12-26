using System;
using Lab02;
using UnityEngine;
using UnityEngine.VFX;

namespace Lab04
{
    [RequireComponent(typeof(Collider))]
    public class PortalGate : MonoBehaviour
    {
        [Header("Visual Effects")]
        [SerializeField] private ParticleSystem _portalParticles;
        [SerializeField] private VisualEffect _portalVfx;
        [SerializeField] private GameObject _closedBlocker;
        [SerializeField] private AudioClip _openClip;

        public event Action onPlayerEntered;

        private Collider _triggerCollider;
        private bool _isOpen;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            _triggerCollider = GetComponent<Collider>();
            _triggerCollider.isTrigger = true;
            SetClosedState();
        }

        private void SetClosedState()
        {
            _isOpen = false;
            _triggerCollider.enabled = false;

            if (_closedBlocker != null) _closedBlocker.SetActive(true);
            if (_portalParticles != null) _portalParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (_portalVfx != null) _portalVfx.SendEvent("OnStop");
        }

        public void Open()
        {
            if (_isOpen) return;

            _isOpen = true;
            _triggerCollider.enabled = true;

            if (_closedBlocker != null) _closedBlocker.SetActive(false);
            if (_portalParticles != null) _portalParticles.Play(true);
            if (_portalVfx != null) _portalVfx.SendEvent("OnPlay");
            if (_openClip != null) AudioManager.Instance?.PlaySfx(_openClip, 1f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isOpen || !other.CompareTag("Player")) return;
            onPlayerEntered?.Invoke();
        }
    }
}