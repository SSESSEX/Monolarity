using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Components")]
    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource[] soundEffectSources;

    [Header("Music Tracks")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private AudioClip finalScreenMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip healthPickupSound;
    [SerializeField] private AudioClip ammoPickupSound;
    [SerializeField] private AudioClip playerDamageSound;
    [SerializeField] private AudioClip buttonClickSound;

    // Volume constants
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SOUND_VOLUME_KEY = "SoundsVolume";
    private const float DEFAULT_VOLUME = 0.75f;

    // Fade settings
    private const float FADE_DURATION = 0.75f;
    private const float PAUSE_VOLUME_MULTIPLIER = 0.5f;
    // State tracking
    private float currentMusicVolume;
    private bool isInitialized;
    private bool isMusicTransitioning;
    private string currentScene;

    // Add these pause-related fields
    private const float PAUSE_FADE_DURATION = 0.3f;
    private float unpausedMusicVolume; // Store the pre-pause volume

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAudioManager()
    {
        if (!ValidateComponents()) return;

        // Subscribe to scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Initialize volumes and start playing appropriate music
        StartCoroutine(InitializeAudioSystem());

        isInitialized = true;
    }

    private IEnumerator InitializeAudioSystem()
    {
        // Wait a frame to ensure all components are ready
        yield return null;

        // Load and apply volume settings
        LoadVolumeSettings();

        // Start playing appropriate music for current scene
        string initialScene = SceneManager.GetActiveScene().name;
        AudioClip initialMusic = DetermineSceneMusic(initialScene);

        if (initialMusic != null)
        {
            musicSource.clip = initialMusic;
            musicSource.Play();
            Debug.Log($"[AudioManager] Started playing initial music: {initialMusic.name}");
        }
    }

    private void LoadVolumeSettings()
    {
        // Load saved volumes with defaults
        float masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, DEFAULT_VOLUME);
        float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, DEFAULT_VOLUME);
        float soundVolume = PlayerPrefs.GetFloat(SOUND_VOLUME_KEY, DEFAULT_VOLUME);

        // Apply to mixer
        masterMixer.SetFloat(MASTER_VOLUME_KEY, ConvertToDecibels(masterVolume));
        masterMixer.SetFloat(MUSIC_VOLUME_KEY, ConvertToDecibels(musicVolume));
        masterMixer.SetFloat(SOUND_VOLUME_KEY, ConvertToDecibels(soundVolume));

        // Set initial music volume
        currentMusicVolume = musicVolume;
        musicSource.volume = musicVolume;

        Debug.Log($"[AudioManager] Volumes initialized - Master: {masterVolume:F2}, Music: {musicVolume:F2}, Sound: {soundVolume:F2}");
    }

    public void HandlePause(bool isPaused)
    {
        if (!isInitialized || musicSource == null) return;

        // Store the current volume before pausing
        if (isPaused)
        {
            unpausedMusicVolume = musicSource.volume;
        }

        // Calculate target volume
        float targetVolume = isPaused ?
            unpausedMusicVolume * PAUSE_VOLUME_MULTIPLIER :
            unpausedMusicVolume;

        // Start the volume transition
        StartCoroutine(PauseVolumeTransition(targetVolume));

        Debug.Log($"[AudioManager] Handling pause state: {isPaused}, Target Volume: {targetVolume}");
    }

    private IEnumerator PauseVolumeTransition(float targetVolume)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < PAUSE_FADE_DURATION)
        {
            elapsed += Time.unscaledDeltaTime; // Use unscaledDeltaTime to work even when game is paused
            float t = elapsed / PAUSE_FADE_DURATION;
            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        musicSource.volume = targetVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!isInitialized) return;

        currentScene = scene.name;
        AudioClip targetMusic = DetermineSceneMusic(scene.name);

        if (targetMusic != null && musicSource.clip != targetMusic)
        {
            StartCoroutine(TransitionToNewMusic(targetMusic));
        }
    }

    private AudioClip DetermineSceneMusic(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
                return mainMenuMusic;
            case "Level01":
            case "Level02":
            case "Level03":
                return gameplayMusic;
            case "FinalScreen":
                return finalScreenMusic;
            default:
                Debug.Log($"[AudioManager] Using default music for scene: {sceneName}");
                return mainMenuMusic;
        }
    }

    private IEnumerator TransitionToNewMusic(AudioClip newTrack)
    {
        if (isMusicTransitioning) yield break;
        isMusicTransitioning = true;

        // Fade out current music
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < FADE_DURATION)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / FADE_DURATION);
            yield return null;
        }

        // Change track
        musicSource.clip = newTrack;
        musicSource.Play();

        // Fade in new music
        elapsed = 0f;
        while (elapsed < FADE_DURATION)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, currentMusicVolume, elapsed / FADE_DURATION);
            yield return null;
        }

        isMusicTransitioning = false;
    }

    // Public methods for volume control
    public void UpdateVolume(string volumeKey, float volume)
    {
        volume = Mathf.Clamp01(volume);
        masterMixer.SetFloat(volumeKey, ConvertToDecibels(volume));

        if (volumeKey == MUSIC_VOLUME_KEY)
        {
            currentMusicVolume = volume;
            if (!isMusicTransitioning)
            {
                musicSource.volume = volume;
            }
        }

        PlayerPrefs.SetFloat(volumeKey, volume);
        PlayerPrefs.Save();
    }

    // Sound effect methods
    public void PlayPickupSound(bool isHealth) =>
        PlaySound(isHealth ? healthPickupSound : ammoPickupSound);

    public void PlayPlayerDamageSound() => PlaySound(playerDamageSound);

    public void PlayButtonClickSound() => PlaySound(buttonClickSound);

    private void PlaySound(AudioClip clip)
    {
        if (!isInitialized || clip == null) return;

        AudioSource availableSource = System.Array.Find(soundEffectSources, source => !source.isPlaying);
        if (availableSource != null)
        {
            availableSource.clip = clip;
            availableSource.Play();
        }
    }

    // Utility methods
    private bool ValidateComponents()
    {
        if (!masterMixer || !musicSource || soundEffectSources == null || soundEffectSources.Length == 0)
        {
            Debug.LogError("[AudioManager] Missing required audio components!");
            return false;
        }

        if (!mainMenuMusic || !gameplayMusic || !finalScreenMusic)
        {
            Debug.LogError("[AudioManager] Missing required music tracks!");
            return false;
        }

        return true;
    }

    private float ConvertToDecibels(float volume) =>
        volume > 0f ? 20f * Mathf.Log10(volume) : -80f;

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}