using UnityEngine;

namespace Lab03
{
    public class SlipperyCloudEffect : MonoBehaviour, ICloudEffect
    {
        [SerializeField] private PhysicsMaterial _slipperyMaterial;

        private void Awake()
        {
            if (_slipperyMaterial != null && TryGetComponent(out Collider col))
            {
                col.material = _slipperyMaterial;
            }
        }

        public void OnPlayerLand(CloudPlatform cloud, PlayerMover player)
        {
            player.SetOnSlippery(true);
        }

        public void OnPlayerLeave(CloudPlatform cloud, PlayerMover player)
        {
            player.SetOnSlippery(false);
        }
    }
}