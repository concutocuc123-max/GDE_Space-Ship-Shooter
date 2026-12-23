using System.Collections.Generic;
using UnityEngine;

namespace Lab03
{
    public class CloudSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private Transform _startAnchor;
        [SerializeField] private Transform _killZoneTransform;

        [Header("Cloud Prefabs")]
        [SerializeField] private GameObject _normalCloudPrefab;
        [SerializeField] private GameObject _slipperyCloudPrefab;
        [SerializeField] private GameObject _specialCloudPrefab;

        [Header("Cloud Spawn Weights")]
        [SerializeField, Range(0f, 100f)] private float _normalWeight = 55f;
        [SerializeField, Range(0f, 100f)] private float _slipperyWeight = 30f;
        [SerializeField, Range(0f, 100f)] private float _specialWeight = 15f;

        [Header("Spacing & Bounds")]
        [SerializeField] private float _spawnAheadDistance = 35f;
        [SerializeField] private float _despawnBehindDistance = 22f;
        [SerializeField] private float _minGapX = 4.5f;
        [SerializeField] private float _maxGapX = 7.2f;
        [SerializeField] private float _minDeltaY = -1.8f;
        [SerializeField] private float _maxDeltaY = 2.0f;
        [SerializeField] private float _minY = -2f;
        [SerializeField] private float _maxY = 6f;
        [SerializeField] private float _spawnZ = 0f;

        [Header("Rewards (Optional)")]
        [SerializeField] private bool _isSpawningRewardOnSpecial = true;
        [SerializeField] private GameObject[] _rewardPrefabs;
        [SerializeField] private float _rewardOffsetY = 1.6f;

        [Header("Monsters (Optional)")]
        [SerializeField] private bool _isSpawningMonsters = true;
        [SerializeField] private GameObject _monsterPrefab;
        [SerializeField, Range(0f, 1f)] private float _monsterSpawnChance = 0.25f;
        [SerializeField] private float _monsterOffsetY = 2.2f;

        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();
        private float _nextSpawnX;
        private float _lastSpawnY;
        private bool _isInitialized;

        private void Start()
        {
            ResolvePlayer();
            InitializeStartPosition();
            _isInitialized = true;
            SpawnUntilAhead();
        }

        private void Update()
        {
            if (!_isInitialized || _playerTransform == null) return;

            if (CloudGameManager.Instance != null &&
                (!CloudGameManager.Instance.IsPlaying || CloudGameManager.Instance.IsPaused))
            {
                return;
            }

            FollowKillZone();
            SpawnUntilAhead();
            CleanupBehindPlayer();
        }

        private void ResolvePlayer()
        {
            if (_playerTransform != null) return;

            PlayerStats stats = FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                _playerTransform = stats.transform;
            }
        }

        private void InitializeStartPosition()
        {
            if (_startAnchor != null)
            {
                _nextSpawnX = _startAnchor.position.x;
                _lastSpawnY = _startAnchor.position.y;
                _spawnZ = _startAnchor.position.z;
                return;
            }

            CloudPlatform[] existingClouds = FindObjectsByType<CloudPlatform>(FindObjectsSortMode.None);
            if (existingClouds.Length > 0)
            {
                Transform rightmost = existingClouds[0].transform;
                for (int i = 1; i < existingClouds.Length; i++)
                {
                    if (existingClouds[i].transform.position.x > rightmost.position.x)
                    {
                        rightmost = existingClouds[i].transform;
                    }
                }

                _nextSpawnX = rightmost.position.x;
                _lastSpawnY = rightmost.position.y;
                _spawnZ = rightmost.position.z;
                return;
            }

            Vector3 fallbackPos = _playerTransform != null ? _playerTransform.position : transform.position;
            _nextSpawnX = fallbackPos.x;
            _lastSpawnY = fallbackPos.y;
            _spawnZ = fallbackPos.z;
        }

        private void SpawnUntilAhead()
        {
            if (_playerTransform == null) return;

            float targetX = _playerTransform.position.x + _spawnAheadDistance;
            while (_nextSpawnX < targetX)
            {
                SpawnNextCloud();
            }
        }

        private void SpawnNextCloud()
        {
            float gapX = Random.Range(_minGapX, _maxGapX);
            float nextY = Mathf.Clamp(_lastSpawnY + Random.Range(_minDeltaY, _maxDeltaY), _minY, _maxY);
            _nextSpawnX += gapX;
            _lastSpawnY = nextY;

            Vector3 spawnPos = new Vector3(_nextSpawnX, nextY, _spawnZ);
            GameObject cloudPrefab = PickCloudPrefab(out bool isSpecial);
            if (cloudPrefab == null) return;

            GameObject cloudInstance = Instantiate(cloudPrefab, spawnPos, Quaternion.identity, transform);
            _spawnedObjects.Add(cloudInstance);

            if (isSpecial && _isSpawningRewardOnSpecial)
            {
                TrySpawnReward(spawnPos);
            }
            else if (!isSpecial && _isSpawningMonsters)
            {
                TrySpawnMonster(spawnPos);
            }
        }

        private GameObject PickCloudPrefab(out bool isSpecial)
        {
            isSpecial = false;

            float wNormal = _normalCloudPrefab != null ? _normalWeight : 0f;
            float wSlippery = _slipperyCloudPrefab != null ? _slipperyWeight : 0f;
            float wSpecial = _specialCloudPrefab != null ? _specialWeight : 0f;
            float totalWeight = wNormal + wSlippery + wSpecial;

            if (totalWeight <= 0f) return null;

            float roll = Random.Range(0f, totalWeight);
            if (roll < wNormal)
            {
                return _normalCloudPrefab;
            }

            if (roll < wNormal + wSlippery)
            {
                return _slipperyCloudPrefab;
            }

            isSpecial = true;
            return _specialCloudPrefab;
        }

        private void TrySpawnReward(Vector3 cloudPos)
        {
            if (_rewardPrefabs == null || _rewardPrefabs.Length == 0) return;

            GameObject rewardPrefab = _rewardPrefabs[Random.Range(0, _rewardPrefabs.Length)];
            if (rewardPrefab == null) return;

            Vector3 rewardPos = cloudPos + Vector3.up * _rewardOffsetY;
            GameObject rewardInstance = Instantiate(rewardPrefab, rewardPos, Quaternion.identity, transform);
            _spawnedObjects.Add(rewardInstance);
        }

        private void TrySpawnMonster(Vector3 cloudPos)
        {
            if (_monsterPrefab == null || Random.value > _monsterSpawnChance) return;

            Vector3 monsterPos = cloudPos + Vector3.up * _monsterOffsetY;
            GameObject monsterInstance = Instantiate(_monsterPrefab, monsterPos, Quaternion.identity, transform);
            _spawnedObjects.Add(monsterInstance);
        }

        private void FollowKillZone()
        {
            if (_killZoneTransform == null || _playerTransform == null) return;

            Vector3 pos = _killZoneTransform.position;
            pos.x = _playerTransform.position.x;
            _killZoneTransform.position = pos;
        }

        private void CleanupBehindPlayer()
        {
            float despawnX = _playerTransform.position.x - _despawnBehindDistance;

            for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
            {
                GameObject obj = _spawnedObjects[i];
                if (obj == null)
                {
                    _spawnedObjects.RemoveAt(i);
                    continue;
                }

                if (obj.transform.position.x < despawnX)
                {
                    Destroy(obj);
                    _spawnedObjects.RemoveAt(i);
                }
            }
        }
    }
}