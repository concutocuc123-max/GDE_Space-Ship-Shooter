using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class FallingCloudEffect : MonoBehaviour, ICloudEffect
    {
        [SerializeField] private float _fallDelay = 1.2f;
        [SerializeField] private float _fallDamping = 2.5f;
        [SerializeField] private float _destroyAfterFall = 3f;
        [SerializeField] private float _shakeStrength = 0.08f;

        private Rigidbody _body;
        private bool _isFalling;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.useGravity = false;
            _body.constraints = RigidbodyConstraints.FreezePositionX
                | RigidbodyConstraints.FreezePositionZ
                | RigidbodyConstraints.FreezeRotation;
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        public void OnPlayerLand(CloudPlatform cloud, PlayerMover player)
        {
            if (_isFalling) return;
            _isFalling = true;
            StartCoroutine(FallRoutine());
        }

        public void OnPlayerLeave(CloudPlatform cloud, PlayerMover player)
        {
        }

        private IEnumerator FallRoutine()
        {
            transform.DOShakePosition(_fallDelay, new Vector3(_shakeStrength, 0.03f, 0f), 18)
                .SetLink(gameObject);

            yield return new WaitForSeconds(_fallDelay);

            _body.linearDamping = _fallDamping;
            _body.isKinematic = false;
            _body.useGravity = true;

            yield return new WaitForSeconds(_destroyAfterFall);
            Destroy(gameObject);
        }
    }
}