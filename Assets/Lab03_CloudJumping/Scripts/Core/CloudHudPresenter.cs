using System;
using Lab02;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab03
{
    public class CloudHudPresenter : MonoBehaviour
    {
        private const string LAB03_HIGH_SCORE_KEY = "Lab03_HighScore";

        [Header("Data Sources")]
        [SerializeField] private CloudGameManager _gameManager;
        [SerializeField] private PlayerStats _playerStats;

        [Header("HUD View")]
        [SerializeField] private Image _hpFillImg;
        [SerializeField] private TMP_Text _hpTxt;
        [SerializeField] private Image _energyFillImg;
        [SerializeField] private TMP_Text _energyTxt;
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _coinsTxt;
        [SerializeField] private Button _pauseBtn;

        [Header("Popups (Lab02)")]
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;
        [SerializeField] private bool _isHomeGoingToStartScene;

        private bool _isResumingFromPopup;

        private void Awake()
        {
            if (_pauseBtn != null) _pauseBtn.onClick.AddListener(OnPressPauseBtn);
        }

        private void Start()
        {
            ResolveMissingReferences();

            if (_playerStats != null)
            {
                _playerStats.onHpChanged += OnHpChangedEvent;
                _playerStats.onEnergyChanged += OnEnergyChangedEvent;
                OnHpChangedEvent(_playerStats.CurrentHp, _playerStats.MaxHp);
                OnEnergyChangedEvent(_playerStats.CurrentEnergy, _playerStats.MaxEnergy);
            }

            if (_gameManager != null)
            {
                _gameManager.onScoreChanged += OnScoreChangedEvent;
                _gameManager.onCoinsChanged += OnCoinsChangedEvent;
                _gameManager.onPauseChanged += OnPauseChangedEvent;
                _gameManager.onGameOver += OnGameOverEvent;
                OnScoreChangedEvent(_gameManager.CurrentScore);
                OnCoinsChangedEvent(_gameManager.Coins);
            }

            Action homeAction = _isHomeGoingToStartScene ? GoToStartScene : ReloadCurrentScene;

            if (_pausePopup != null)
            {
                _pausePopup.SetCustomActions(
                    onResume: OnPopupResumeCompleted,
                    onReplay: ReloadCurrentScene,
                    onHome: homeAction
                );
                _pausePopup.gameObject.SetActive(false);
            }

            if (_resultPopup != null)
            {
                _resultPopup.SetCustomActions(
                    onReplay: ReloadCurrentScene,
                    onHome: homeAction
                );
                _resultPopup.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_pauseBtn != null) _pauseBtn.onClick.RemoveListener(OnPressPauseBtn);

            if (_playerStats != null)
            {
                _playerStats.onHpChanged -= OnHpChangedEvent;
                _playerStats.onEnergyChanged -= OnEnergyChangedEvent;
            }

            if (_gameManager != null)
            {
                _gameManager.onScoreChanged -= OnScoreChangedEvent;
                _gameManager.onCoinsChanged -= OnCoinsChangedEvent;
                _gameManager.onPauseChanged -= OnPauseChangedEvent;
                _gameManager.onGameOver -= OnGameOverEvent;
            }
        }

        private void ResolveMissingReferences()
        {
            if (_gameManager == null)
            {
                _gameManager = CloudGameManager.Instance != null
                    ? CloudGameManager.Instance
                    : FindFirstObjectByType<CloudGameManager>();
            }

            if (_playerStats == null)
            {
                _playerStats = FindFirstObjectByType<PlayerStats>();
            }

            if (_pausePopup == null)
            {
                _pausePopup = GetComponentInChildren<PausePopup>(true);
                if (_pausePopup == null)
                {
                    _pausePopup = FindFirstObjectByType<PausePopup>(FindObjectsInactive.Include);
                }
            }

            if (_resultPopup == null)
            {
                _resultPopup = GetComponentInChildren<ResultPopup>(true);
                if (_resultPopup == null)
                {
                    _resultPopup = FindFirstObjectByType<ResultPopup>(FindObjectsInactive.Include);
                }
            }
        }

        private void OnHpChangedEvent(int currentHp, int maxHp)
        {
            if (_hpFillImg != null) _hpFillImg.fillAmount = maxHp > 0 ? (float)currentHp / maxHp : 0f;
            if (_hpTxt != null) _hpTxt.text = $"{currentHp}/{maxHp}";
        }

        private void OnEnergyChangedEvent(float currentEnergy, float maxEnergy)
        {
            if (_energyFillImg != null) _energyFillImg.fillAmount = maxEnergy > 0f ? currentEnergy / maxEnergy : 0f;
            if (_energyTxt != null) _energyTxt.text = $"{Mathf.FloorToInt(currentEnergy)}/{Mathf.FloorToInt(maxEnergy)}";
        }

        private void OnScoreChangedEvent(int score)
        {
            if (_scoreTxt != null) _scoreTxt.text = $"Score: {score}";
        }

        private void OnCoinsChangedEvent(int coins)
        {
            if (_coinsTxt != null) _coinsTxt.text = $"Coins: {coins}";
        }

        private void OnPauseChangedEvent(bool isPaused)
        {
            if (_pausePopup == null) return;

            if (isPaused)
            {
                _pausePopup.Show();
                return;
            }

            if (_isResumingFromPopup)
            {
                _isResumingFromPopup = false;
                return;
            }

            _pausePopup.Hide();
        }

        private void OnGameOverEvent(int finalScore)
        {
            if (_pausePopup != null) _pausePopup.Hide();
            if (_resultPopup == null) return;

            int oldBest = PlayerPrefs.GetInt(LAB03_HIGH_SCORE_KEY, 0);
            bool isNewRecord = finalScore > oldBest;
            int bestScore = isNewRecord ? finalScore : oldBest;

            if (isNewRecord)
            {
                PlayerPrefs.SetInt(LAB03_HIGH_SCORE_KEY, bestScore);
                PlayerPrefs.Save();
            }

            _resultPopup.ShowResult(finalScore, bestScore, isNewRecord);
        }

        private void OnPressPauseBtn()
        {
            AudioManager.Instance?.PlayButtonClick();
            _gameManager?.SetPaused(true);
        }

        private void OnPopupResumeCompleted()
        {
            _isResumingFromPopup = true;
            _gameManager?.SetPaused(false);
            _isResumingFromPopup = false;
        }

        private void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void GoToStartScene()
        {
            Time.timeScale = 1f;
            SceneFlowManager.LoadSceneDirect(SceneFlowManager.START_SCENE);
        }
    }
}