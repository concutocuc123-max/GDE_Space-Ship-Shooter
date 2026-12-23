using Lab02;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Collider))]
    public abstract class RewardBase : MonoBehaviour, ICollectable
    {
        [SerializeField] protected int _Amount = 1;
        [SerializeField] private float _rotateSpeed = 90f;
        [SerializeField] private AudioClip _collectClip;

        private bool _isCollected;

        protected virtual void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime, Space.World);
        }

        public void Collect(GameObject collector)
        {
            if (_isCollected) return;
            if (!collector.TryGetComponent(out PlayerStats stats)) return;

            _isCollected = true;
            ApplyReward(stats);

            if (_collectClip != null)
            {
                AudioManager.Instance?.PlaySfx(_collectClip, 0.85f);
            }

            Destroy(gameObject);
        }

        protected abstract void ApplyReward(PlayerStats stats);
    }
}