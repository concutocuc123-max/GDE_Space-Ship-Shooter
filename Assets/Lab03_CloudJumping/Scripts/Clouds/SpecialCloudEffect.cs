using UnityEngine;

namespace Lab03
{
    public class SpecialCloudEffect : MonoBehaviour, ICloudEffect
    {
        [SerializeField] private GameObject _rewardPrefab;
        [SerializeField] private Vector3 _rewardOffset = new Vector3(0f, 1.1f, 0f);
        [SerializeField] private Renderer _cloudRenderer;
        [SerializeField] private Color _glowColor = new Color(1f, 0.85f, 0.2f);

        private void Start()
        {
            if (_cloudRenderer != null)
            {
                Material mat = _cloudRenderer.material;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", _glowColor * 0.35f);
            }

            if (_rewardPrefab != null)
            {
                Instantiate(_rewardPrefab, transform.position + _rewardOffset, Quaternion.identity, transform);
            }
        }

        public void OnPlayerLand(CloudPlatform cloud, PlayerMover player)
        {
            if (_cloudRenderer != null)
            {
                _cloudRenderer.material.SetColor("_EmissionColor", _glowColor * 0.8f);
            }
        }

        public void OnPlayerLeave(CloudPlatform cloud, PlayerMover player)
        {
            if (_cloudRenderer != null)
            {
                _cloudRenderer.material.SetColor("_EmissionColor", _glowColor * 0.35f);
            }
        }
    }
}