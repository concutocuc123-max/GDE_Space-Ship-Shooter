using System;
using Lab01;
using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    public class PausePopup : PopupBase
    {
        [SerializeField] private Button _resumeBtn;
        [SerializeField] private Button _replayBtn;
        [SerializeField] private Button _homeBtn;

        private Action _onResumeOverride;
        private Action _onReplayOverride;
        private Action _onHomeOverride;

        private void Awake()
        {
            if (_resumeBtn != null) _resumeBtn.onClick.AddListener(OnPressResumeBtn);
            if (_replayBtn != null) _replayBtn.onClick.AddListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.AddListener(OnPressHomeBtn);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_resumeBtn != null) _resumeBtn.onClick.RemoveListener(OnPressResumeBtn);
            if (_replayBtn != null) _replayBtn.onClick.RemoveListener(OnPressReplayBtn);
            if (_homeBtn != null) _homeBtn.onClick.RemoveListener(OnPressHomeBtn);
        }

        public void SetCustomActions(Action onResume, Action onReplay, Action onHome = null)
        {
            _onResumeOverride = onResume;
            _onReplayOverride = onReplay;
            _onHomeOverride = onHome;
        }

        private void OnPressResumeBtn()
        {
            AudioManager.Instance?.PlayButtonClick();
            Hide(() =>
            {
                if (_onResumeOverride != null)
                {
                    _onResumeOverride.Invoke();
                    return;
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetPaused(false);
                }
            });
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