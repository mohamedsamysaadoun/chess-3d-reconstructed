using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Audio Controller — manages music and SFX.
    ///
    /// Decomposed from MainScript's audio-related fields:
    /// - musicsArray, buttonClickSound, promoteSound, kingCheckSound, gameWinSound
    /// - thisAudioSource, musicAudioSource
    /// - GANA_VOL_MUL_MENU = 1, GANA_VOL_MUL_IG = 0.7 (volume multipliers)
    /// </summary>
    public class AudioController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource sfxSource;     // was thisAudioSource
        [SerializeField] private AudioSource musicSource;   // was musicAudioSource

        [Header("Music")]
        [SerializeField] private AudioClip[] musicsArray;   // was musicsArray

        [Header("SFX")]
        [SerializeField] private AudioClip buttonClickSound;  // was buttonClickSound
        [SerializeField] private AudioClip promoteSound;      // was promoteSound
        [SerializeField] private AudioClip kingCheckSound;    // was kingCheckSound
        [SerializeField] private AudioClip gameWinSound;      // was gameWinSound
        [SerializeField] private AudioClip moveSound;
        [SerializeField] private AudioClip captureSound;
        [SerializeField] private AudioClip gameOverSound;

        [Header("Volume Multipliers (from original)")]
        private const float VOL_MUL_MENU = 1f;       // was GANA_VOL_MUL_MENU
        private const float VOL_MUL_IN_GAME = 0.7f;  // was GANA_VOL_MUL_IG

        [Header("State")]
        [SerializeField] private float musicVolume = 0.5f;
        [SerializeField] private float sfxVolume = 1f;
        [SerializeField] private bool soundEnabled = true;

        private int currentMusicIndex = 0;

        private void Start()
        {
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
        }

        /// <summary>
        /// Play a move sound.
        /// </summary>
        public void PlayMove()
        {
            PlaySFX(moveSound);
        }

        /// <summary>
        /// Play a capture sound.
        /// </summary>
        public void PlayCapture()
        {
            PlaySFX(captureSound);
        }

        /// <summary>
        /// Play a check sound.
        /// </summary>
        public void PlayCheck()
        {
            PlaySFX(kingCheckSound);
        }

        /// <summary>
        /// Play a promotion sound.
        /// </summary>
        public void PlayPromote()
        {
            PlaySFX(promoteSound);
        }

        /// <summary>
        /// Play a button click sound.
        /// </summary>
        public void PlayButtonClick()
        {
            PlaySFX(buttonClickSound);
        }

        /// <summary>
        /// Play a game won sound.
        /// </summary>
        public void PlayWin()
        {
            PlaySFX(gameWinSound);
        }

        /// <summary>
        /// Play a game over sound.
        /// </summary>
        public void PlayGameOver()
        {
            PlaySFX(gameOverSound);
        }

        private void PlaySFX(AudioClip clip)
        {
            if (!soundEnabled || clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        /// <summary>
        /// Play background music.
        /// </summary>
        public void PlayMusic(int index = -1)
        {
            if (musicsArray == null || musicsArray.Length == 0 || musicSource == null) return;

            if (index < 0 || index >= musicsArray.Length)
                index = currentMusicIndex;
            else
                currentMusicIndex = index;

            if (musicsArray[index] == null) return;

            musicSource.clip = musicsArray[index];
            musicSource.volume = musicVolume * VOL_MUL_MENU;
            musicSource.Play();
        }

        /// <summary>
        /// Stop background music.
        /// </summary>
        public void StopMusic()
        {
            if (musicSource != null)
                musicSource.Stop();
        }

        /// <summary>
        /// Set music volume (0-1).
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                float multiplier = gameManager != null && gameManager.IsPaused
                    ? VOL_MUL_MENU
                    : VOL_MUL_IN_GAME;
                musicSource.volume = musicVolume * multiplier;
            }
        }

        /// <summary>
        /// Set SFX volume (0-1).
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
        }

        /// <summary>
        /// Enable or disable all sound.
        /// </summary>
        public void SetSoundEnabled(bool enabled)
        {
            soundEnabled = enabled;
            if (!enabled && musicSource != null)
                musicSource.Stop();
        }

        /// <summary>
        /// Switch music volume multiplier based on game state (menu vs in-game).
        /// </summary>
        public void SetInGameMusicMultiplier(bool isInGame)
        {
            if (musicSource != null)
            {
                float multiplier = isInGame ? VOL_MUL_IN_GAME : VOL_MUL_MENU;
                musicSource.volume = musicVolume * multiplier;
            }
        }
    }
}
