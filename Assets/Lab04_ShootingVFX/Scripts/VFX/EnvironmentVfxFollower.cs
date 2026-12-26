using UnityEngine;

namespace Lab04
{
    public class EnvironmentVfxFollower : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new(0f, 8f, 0f);

        private void LateUpdate()
        {
            if (_target == null) return;
            transform.position = _target.position + _offset;
        }
    }
}