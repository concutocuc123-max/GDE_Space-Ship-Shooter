using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Collider))]
    public class CloudPlatform : MonoBehaviour
    {
        private ICloudEffect[] _effects;
        private Collider _collider;

        private void Awake()
        {
            _effects = GetComponents<ICloudEffect>();
            _collider = GetComponent<Collider>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.TryGetComponent(out PlayerMover player)) return;
            if (!IsPlayerLandingOnTop(collision)) return;

            foreach (ICloudEffect effect in _effects)
            {
                effect.OnPlayerLand(this, player);
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if (!collision.collider.TryGetComponent(out PlayerMover player)) return;

            foreach (ICloudEffect effect in _effects)
            {
                effect.OnPlayerLeave(this, player);
            }
        }

        private bool IsPlayerLandingOnTop(Collision collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y < -0.4f)
                {
                    return true;
                }
            }
            return collision.collider.bounds.min.y >= _collider.bounds.center.y;
        }

        public Vector3 GetTeleportLandingPosition(Vector3 hitPoint, float playerHalfHeight)
        {
            Bounds bounds = _collider.bounds;
            float safeX = Mathf.Clamp(hitPoint.x, bounds.min.x + 0.35f, bounds.max.x - 0.35f);
            float safeY = bounds.max.y + playerHalfHeight + 0.1f;
            return new Vector3(safeX, safeY, transform.position.z);
        }
    }
}