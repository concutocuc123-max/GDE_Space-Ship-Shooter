using System;
using UnityEngine;

namespace Lab04
{
    [RequireComponent(typeof(ParticleSystem))]
    public class PooledEffect : MonoBehaviour
    {
        private ParticleSystem _particleSystem;
        private Action<PooledEffect> _onRelease;
        private bool _isReleased;

        private void Awake()
        {
            _particleSystem = GetComponent<ParticleSystem>();
            ParticleSystem.MainModule main = _particleSystem.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }

        public void Initialize(Action<PooledEffect> onRelease)
        {
            _onRelease = onRelease;
        }

        public void PlayAt(Vector3 position, Quaternion rotation)
        {
            _isReleased = false;
            transform.SetPositionAndRotation(position, rotation);
            gameObject.SetActive(true);
            _particleSystem.Clear(true);
            _particleSystem.Play(true);
        }

        private void OnParticleSystemStopped()
        {
            ReleaseSelf();
        }

        private void ReleaseSelf()
        {
            if (_isReleased) return;
            _isReleased = true;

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