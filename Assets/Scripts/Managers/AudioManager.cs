using UnityEngine;

namespace SolarSystem.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource narrationSource;

        [Header("Default Audio Clips")]
        public AudioClip bgmMusic;
        public AudioClip clickSFX;
        public AudioClip hoverSFX;
        public AudioClip correctSFX;
        public AudioClip wrongSFX;

        private bool isBgmMusicMuted = false;
        private bool isSfxMuted = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioSources();
        }

        private void Start()
        {
            if (bgmMusic != null && bgmSource != null)
            {
                PlayBGM(bgmMusic);
            }
        }

        private void InitializeAudioSources()
        {
            // If they aren't assigned, create them programmatically
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
            if (narrationSource == null)
            {
                narrationSource = gameObject.AddComponent<AudioSource>();
                narrationSource.loop = false;
                narrationSource.playOnAwake = false;
            }
        }

        public void PlayBGM(AudioClip clip)
        {
            if (bgmSource == null || clip == null) return;
            bgmSource.clip = clip;
            bgmSource.mute = isBgmMusicMuted;
            bgmSource.Play();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (sfxSource == null || clip == null || isSfxMuted) return;
            sfxSource.PlayOneShot(clip);
        }

        public void PlayClickSFX() => PlaySFX(clickSFX);
        public void PlayHoverSFX() => PlaySFX(hoverSFX);
        public void PlayCorrectSFX() => PlaySFX(correctSFX);
        public void PlayWrongSFX() => PlaySFX(wrongSFX);

        public void PlayNarration(AudioClip clip)
        {
            if (narrationSource == null || clip == null) return;
            narrationSource.Stop();
            narrationSource.clip = clip;
            narrationSource.mute = isSfxMuted; // Narration is treated like voice/sfx
            narrationSource.Play();
        }

        public void StopNarration()
        {
            if (narrationSource != null)
            {
                narrationSource.Stop();
            }
        }

        public void ToggleBgmMusic(bool mute)
        {
            isBgmMusicMuted = mute;
            if (bgmSource != null)
            {
                bgmSource.mute = isBgmMusicMuted;
            }
        }

        public void ToggleSFX(bool mute)
        {
            isSfxMuted = mute;
            if (narrationSource != null)
            {
                narrationSource.mute = isSfxMuted;
            }
        }

        public bool IsBgmMusicMuted() => isBgmMusicMuted;
        public bool IsSfxMuted() => isSfxMuted;
    }
}
