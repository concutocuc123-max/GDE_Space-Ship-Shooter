using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class ResultPopup : PopupBase
    {
        [SerializeField] private TMP_Text _scoreTxt;
        [SerializeField] private TMP_Text _highScoreTxt;
        [SerializeField] private RectTransform _newRecordPanel;
        [SerializeField] private Button _replayBtn;
        [SerializeField] private Button _homeBtn;

        private Action _onReplayOverride;
        private Action _onHomeOverride;

        private void Awake()
        {
            if (_replayBtn != null) _replayBtn.onClick.AddListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_newRecordPanel != null) _newRecordPanel.DOKill();
            if (_replayBtn != null) _replayBtn.onClick.RemoveListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.RemoveListener(OnPressHomeBtn);
        }

        public void SetCustomActions(Action onReplay, Action onHome = null)
        {
            _onReplayOverride = onReplay;
            _onHomeOverride = onHome;
        }

        public void ShowResult(int finalScore)
        {
            bool isNewRecord = SaveManager.TrySaveHighScore(finalScore);
            int highScore = SaveManager.GetHighScore();
            ShowResult(finalScore, highScore, isNewRecord);
        }

        public void ShowResult(int finalScore, int highScore, bool isNewRecord)
        {
            if (_scoreTxt != null)
            {
                _scoreTxt.text = $"Score: {finalScore}";
            }

            if (_highScoreTxt != null)
            {
                _highScoreTxt.text = $"Best: {highScore}";
            }

            if (_newRecordPanel != null)
            {
                _newRecordPanel.DOKill();
                _newRecordPanel.gameObject.SetActive(isNewRecord);
                if (isNewRecord)
                {
                    _newRecordPanel.localScale = Vector3.one;
                    _newRecordPanel.DOScale(Vector3.one * 1.12f, 0.45f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine)
                        .SetUpdate(true)
                        .SetLink(gameObject);
                }
            }

            AudioManager.Instance?.PlayGameOver(isNewRecord);
            Show();
        }

        private void OnPressReplayBtn()
        {
            AudioManager.Instance?.PlayButtonClick();
            Time.timeScale = 1f;

            if (_onReplayOverride != null)
            {
                _onReplayOverride.Invoke();
                return;
            }

            SceneFlowManager.LoadSceneDirect(SceneFlowManager.GAME_SCENE);
        }

        private void OnPressHomeBtn()
        {
            AudioManager.Instance?.PlayButtonClick();
            Time.timeScale = 1f;

            if (_onHomeOverride != null)
            {
                _onHomeOverride.Invoke();
                return;
            }

            SceneFlowManager.LoadSceneDirect(SceneFlowManager.START_SCENE);
        }
    }
}