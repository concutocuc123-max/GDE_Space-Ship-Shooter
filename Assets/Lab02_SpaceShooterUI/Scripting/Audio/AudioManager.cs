using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab02
{
    public class AudioManager : MonoBehaviour
    {
        private const string LAB03_GAME_SCENE = "Lab03_Game";
        private const string LAB04_LEVEL1_SCENE = "Lab04_Level1";
        private const string LAB04_LEVEL2_SCENE = "Lab04_Level2";

        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource _bgmSource;
        [SerializeField] private AudioSource _sfxSource;

        [Header("BGM Clips")]
        [SerializeField] private AudioClip _bgmClip;
        [SerializeField] private AudioClip _gameplayBgmClip;
        [SerializeField] private AudioClip _lab04Level1BgmClip;
        [SerializeField] private AudioClip _lab04Level2BgmClip;

        [Header("Game Over Music")]
        [SerializeField] private AudioClip _gameOverClip;
        [SerializeField] private AudioClip _newRecordClip;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip _buttonClickClip;

        public event Action<bool> onMusicStateChanged;

        public bool IsMusicOn { get; private set; } = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            SetupAudioSources();
            IsMusicOn = SaveManager.GetIsMusicOn();
            SceneManager.sceneLoaded += OnSceneLoaded;

            PlayBgmForScene(SceneManager.GetActiveScene().name);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                Instance = null;
            }
        }

        private void SetupAudioSources()
        {
            if (_bgmSource == null)
            {
                _bgmSource = gameObject.AddComponent<AudioSource>();
            }

            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
            }

            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlayBgmForScene(scene.name);
        }

        private void PlayBgmForScene(string sceneName)
        {
            if (sceneName == LAB04_LEVEL1_SCENE)
            {
                AudioClip clip = _lab04Level1BgmClip != null
                    ? _lab04Level1BgmClip
                    : (_gameplayBgmClip != null ? _gameplayBgmClip : _bgmClip);
                PlayBgm(clip, loop: true, forceRestart: false);
            }
            else if (sceneName == LAB04_LEVEL2_SCENE)
            {
                AudioClip clip = _lab04Level2BgmClip != null
                    ? _lab04Level2BgmClip
                    : (_gameplayBgmClip != null ? _gameplayBgmClip : _bgmClip);
                PlayBgm(clip, loop: true, forceRestart: false);
            }
            else if (sceneName == SceneFlowManager.GAME_SCENE || sceneName == LAB03_GAME_SCENE)
            {
                PlayGameplayBgm();
            }
            else if (sceneName == SceneFlowManager.START_SCENE)
            {
                PlayMenuBgm();
            }
        }

        public void SetMusicOn(bool isMusicOn)
        {
            IsMusicOn = isMusicOn;
            SaveManager.SaveIsMusicOn(IsMusicOn);
            ApplyMusicState();
            onMusicStateChanged?.Invoke(IsMusicOn);
        }

        private void ApplyMusicState()
        {
            if (_bgmSource == null) return;

            _bgmSource.mute = !IsMusicOn;
            if (IsMusicOn && _bgmSource.clip != null && _bgmSource.loop && !_bgmSource.isPlaying)
            {
                _bgmSource.Play();
            }
        }

        public void PlayMenuBgm()
        {
            PlayBgm(_bgmClip, true);
        }

        public void PlayGameplayBgm()
        {
            AudioClip clip = _gameplayBgmClip != null ? _gameplayBgmClip : _bgmClip;
            PlayBgm(clip, true, forceRestart: true);
        }

        public void PlayGameOver(bool isNewRecord)
        {
            AudioClip clip = (isNewRecord && _newRecordClip != null) ? _newRecordClip : _gameOverClip;

            if (clip == null)
            {
                StopBgm();
                return;
            }

            PlayBgm(clip, loop: true, forceRestart: true);
        }

        public void PlayBgm(AudioClip clip, bool loop = true, bool forceRestart = false)
        {
            if (_bgmSource == null || clip == null) return;

            bool isSameTrack = _bgmSource.clip == clip && _bgmSource.loop == loop;
            if (isSameTrack && !forceRestart)
            {
                _bgmSource.mute = !IsMusicOn;
                if (IsMusicOn && !_bgmSource.isPlaying)
                {
                    _bgmSource.Play();
                }
                return;
            }

            _bgmSource.Stop();
            _bgmSource.clip = clip;
            _bgmSource.loop = loop;
            _bgmSource.mute = !IsMusicOn;

            if (IsMusicOn)
            {
                _bgmSource.Play();
            }
        }

        public void StopBgm()
        {
            if (_bgmSource != null)
            {
                _bgmSource.Stop();
            }
        }

        public void PlayButtonClick()
        {
            PlaySfx(_buttonClickClip, 0.7f);
        }

        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (_sfxSource == null || clip == null) return;
            _sfxSource.PlayOneShot(clip, volume);
        }
    }
}