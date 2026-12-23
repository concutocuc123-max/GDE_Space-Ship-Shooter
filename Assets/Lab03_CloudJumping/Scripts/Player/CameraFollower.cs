using UnityEngine;

namespace Lab03
{
    public class CameraFollower : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(3f, 2f, -14f);
        [SerializeField] private float _smoothTime = 0.2f;
        [SerializeField] private float _minY = -2f;

        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desiredPosition = _target.position + _offset;
            desiredPosition.y = Mathf.Max(_minY, desiredPosition.y);

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref _velocity,
                _smoothTime
            );
        }
    }
}