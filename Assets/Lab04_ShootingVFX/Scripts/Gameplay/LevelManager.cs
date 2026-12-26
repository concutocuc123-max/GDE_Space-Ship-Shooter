using System;
using Lab02;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab04
{
    public class LevelManager : MonoBehaviour
    {
        private const string FIRST_LEVEL_SCENE = "Lab04_Level1";
        private const string BEST_SCORE_KEY = "Lab04_BestScore";

        [Header("Scene Flow")]
        [SerializeField] private string _nextSceneName = "Lab04_Level2";
        [SerializeField] private bool _isLastLevel;

        [Header("References")]
        [SerializeField] private FpsController _fpsController;
        [SerializeField] private WeaponHolder _weaponHolder;
        [SerializeField] private PortalGate _portalGate;
        [SerializeField] private PausePopup _pausePopup;
        [SerializeField] private ResultPopup _resultPopup;

        public event Action<int, int> onTargetsChanged;
        public event Action<bool> onPortalOpened;

        private TargetCrate[] _targets;
        private int _destroyedCount;
        private int _totalTargets;
        private float _elapsedTime;
        private bool _isPaused;
        private bool _isFinished;

        public int DestroyedCount => _destroyedCount;
        public int TotalTargets => _totalTargets;

        private void Awake()
        {
            Time.timeScale = 1f;
            _targets = FindObjectsByType<TargetCrate>(FindObjectsSortMode.None);
            _totalTargets = _targets.Length;

            foreach (TargetCrate crate in _targets)
            {
                crate.onDestroyed += OnTargetDestroyedEvent;
            }

            if (_portalGate != null)
            {
                _portalGate.onPlayerEntered += OnPortalEnteredEvent;
            }

            SetupPopups();
        }

        private void Start()
        {
            SetCursorLocked(true);
            onTargetsChanged?.Invoke(_destroyedCount, _totalTargets);

            if (_totalTargets == 0 && _portalGate != null)
            {
                _portalGate.Open();
                onPortalOpened?.Invoke(true);
            }
        }

        private void OnDestroy()
        {
            if (_targets != null)
            {
                foreach (TargetCrate crate in _targets)
                {
                    if (crate != null) crate.onDestroyed -= OnTargetDestroyedEvent;
                }
            }

            if (_portalGate != null)
            {
                _portalGate.onPlayerEntered -= OnPortalEnteredEvent;
            }

            Time.timeScale = 1f;
            SetCursorLocked(false);
        }

        private void Update()
        {
            if (_isFinished) return;

            if (!_isPaused)
            {
                _elapsedTime += Time.deltaTime;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                SetPaused(!_isPaused);
            }
        }
        private void SetupPopups()
        {
            if (_pausePopup != null)
            {
                _pausePopup.SetCustomActions(
                    onResume: () => SetPaused(false),
                    onReplay: () => SceneManager.LoadScene(SceneManager.GetActiveScene().name),
                    onHome: () => SceneFlowManager.LoadSceneDirect(SceneFlowManager.START_SCENE)
                );
                _pausePopup.gameObject.SetActive(false);
            }

            if (_resultPopup != null)
            {
                _resultPopup.SetCustomActions(
                    onReplay: () => SceneManager.LoadScene(FIRST_LEVEL_SCENE),
                    onHome: () => SceneFlowManager.LoadSceneDirect(SceneFlowManager.START_SCENE)
                );
                _resultPopup.gameObject.SetActive(false);
            }
        }

        public void SetPaused(bool isPaused)
        {
            if (_isFinished) return;

            _isPaused = isPaused;
            Time.timeScale = _isPaused ? 0f : 1f;
            SetPlayerControl(!_isPaused);
            SetCursorLocked(!_isPaused);

            if (_pausePopup != null)
            {
                if (_isPaused) _pausePopup.Show();
                else _pausePopup.Hide();
            }
        }

        private void OnTargetDestroyedEvent(TargetCrate crate)
        {
            crate.onDestroyed -= OnTargetDestroyedEvent;
            _destroyedCount++;
            onTargetsChanged?.Invoke(_destroyedCount, _totalTargets);

            if (_destroyedCount >= _totalTargets && _portalGate != null)
            {
                _portalGate.Open();
                onPortalOpened?.Invoke(true);
            }
        }

        private void OnPortalEnteredEvent()
        {
            if (_isFinished) return;

            if (!_isLastLevel && !string.IsNullOrEmpty(_nextSceneName))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(_nextSceneName);
                return;
            }

            FinishGame();
        }

        private void FinishGame()
        {
            _isFinished = true;
            Time.timeScale = 0f;
            SetPlayerControl(false);
            SetCursorLocked(false);

            int timeBonus = Mathf.Max(0, 500 - Mathf.RoundToInt(_elapsedTime * 5f));
            int finalScore = _destroyedCount * 100 + timeBonus;

            int bestScore = PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
            bool isNewRecord = finalScore > bestScore;
            if (isNewRecord)
            {
                bestScore = finalScore;
                PlayerPrefs.SetInt(BEST_SCORE_KEY, bestScore);
                PlayerPrefs.Save();
            }

            if (_resultPopup != null)
            {
                _resultPopup.ShowResult(finalScore, bestScore, isNewRecord);
            }
        }

        private void SetPlayerControl(bool isEnabled)
        {
            if (_fpsController != null) _fpsController.SetControlEnabled(isEnabled);
            if (_weaponHolder != null) _weaponHolder.SetControlEnabled(isEnabled);
        }

        private void SetCursorLocked(bool isLocked)
        {
            Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isLocked;
        }
    }
}