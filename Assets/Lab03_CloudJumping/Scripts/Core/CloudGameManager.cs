using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab03
{
    public class CloudGameManager : MonoBehaviour
    {
        public static CloudGameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private PlayerStats _playerStats;

        [Header("Scoring")]
        [SerializeField] private float _distanceScoreMultiplier = 2f;
        [SerializeField] private int _scorePerCoin = 10;
        [SerializeField] private float _fallFailSafeY = -12f;

        public event Action<int> onScoreChanged;
        public event Action<int> onCoinsChanged;
        public event Action<bool> onPauseChanged;
        public event Action<int> onGameOver;

        private float _startX;
        private float _maxDistance;
        private int _coins;
        private int _bonusScore;
        private int _currentScore;
        private bool _isPlaying = true;
        private bool _isPaused;

        public bool IsPlaying => _isPlaying;
        public bool IsPaused => _isPaused;
        public int CurrentScore => _currentScore;
        public int Coins => _coins;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            if (_playerTransform != null)
            {
                _startX = _playerTransform.position.x;
            }

            if (_playerStats != null)
            {
                _playerStats.onDied += OnPlayerDiedEvent;
            }

            onScoreChanged?.Invoke(_currentScore);
            onCoinsChanged?.Invoke(_coins);
        }

        private void OnDestroy()
        {
            if (_playerStats != null)
            {
                _playerStats.onDied -= OnPlayerDiedEvent;
            }

            if (Instance == this)
            {
                Instance = null;
            }

            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (!_isPlaying) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                SetPaused(!_isPaused);
            }

            if (_isPaused || _playerTransform == null) return;

            float traveled = Mathf.Max(0f, _playerTransform.position.x - _startX);
            if (traveled > _maxDistance)
            {
                _maxDistance = traveled;
                RecalculateScore();
            }

            if (_playerTransform.position.y < _fallFailSafeY && _playerStats != null)
            {
                _playerStats.KillImmediately();
            }
        }

        public void AddCoins(int amount)
        {
            if (!_isPlaying || amount <= 0) return;

            _coins += amount;
            onCoinsChanged?.Invoke(_coins);
            RecalculateScore();
        }

        public void AddBonusScore(int amount)
        {
            if (!_isPlaying || amount <= 0) return;

            _bonusScore += amount;
            RecalculateScore();
        }

        public void SetPaused(bool isPaused)
        {
            if (!_isPlaying || _isPaused == isPaused) return;

            _isPaused = isPaused;
            Time.timeScale = _isPaused ? 0f : 1f;
            onPauseChanged?.Invoke(_isPaused);
        }

        private void RecalculateScore()
        {
            int distanceScore = Mathf.FloorToInt(_maxDistance * _distanceScoreMultiplier);
            int total = distanceScore + (_coins * _scorePerCoin) + _bonusScore;

            if (total != _currentScore)
            {
                _currentScore = total;
                onScoreChanged?.Invoke(_currentScore);
            }
        }

        private void OnPlayerDiedEvent()
        {
            if (!_isPlaying) return;

            _isPlaying = false;
            _isPaused = false;
            Time.timeScale = 1f;
            onGameOver?.Invoke(_currentScore);
        }
    }
}