using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class VolumeController : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private bool isMainMenu = false;

    [Header("UI Components")]
    // Main Menu Components
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TextMeshProUGUI masterVolumeText;

    // Game Scene Components
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider soundEffectsSlider;
    [SerializeField] private TextMeshProUGUI musicVolumeText;
    [SerializeField] private TextMeshProUGUI soundEffectsText;

    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SOUND_VOLUME_KEY = "SoundsVolume";
    private const float DEFAULT_VOLUME = 0.75f;

    private const float MIN_VOLUME_DB = -80f;
    private const float MAX_VOLUME_DB = 0f;

    private void Awake()
    {
        FindAndInitializeComponents();
    }

    private void FindAndInitializeComponents()
    {
        if (isMainMenu)
        {
            if (masterVolumeSlider == null)
            {
                Transform masterVolume = transform.Find("Master Volume");
                if (masterVolume != null)
                {
                    masterVolumeSlider = masterVolume.GetComponentInChildren<Slider>();
                    masterVolumeText = masterVolume.GetComponentInChildren<TextMeshProUGUI>();
                    Debug.LogError($"Found Master Volume Components - Slider: {masterVolumeSlider != null}, Text: {masterVolumeText != null}");
                }
            }
        }
        else
        {
            if (musicVolumeSlider == null)
            {
                Transform musicVolume = transform.Find("Music Volume");
                if (musicVolume != null)
                {
                    musicVolumeSlider = musicVolume.GetComponentInChildren<Slider>();
                    musicVolumeText = musicVolume.GetComponentInChildren<TextMeshProUGUI>();
                    Debug.LogError($"Found Music Volume Components - Slider: {musicVolumeSlider != null}, Text: {musicVolumeText != null}");
                }
            }

            if (soundEffectsSlider == null)
            {
                Transform soundVolume = transform.Find("Sound Volume");
                if (soundVolume != null)
                {
                    soundEffectsSlider = soundVolume.GetComponentInChildren<Slider>();
                    soundEffectsText = soundVolume.GetComponentInChildren<TextMeshProUGUI>();
                    Debug.LogError($"Found Sound Volume Components - Slider: {soundEffectsSlider != null}, Text: {soundEffectsText != null}");
                }
            }
        }

        ValidateComponents();
    }

    private void ValidateComponents()
    {
        if (masterMixer == null) Debug.LogError("AudioMixer reference missing on VolumeController");

        if (isMainMenu)
        {
            if (masterVolumeSlider == null) Debug.LogError("Master Volume Slider reference missing");
            if (masterVolumeText == null) Debug.LogError("Master Volume Text reference missing");
        }
        else
        {
            if (musicVolumeSlider == null) Debug.LogError("Music Volume Slider reference missing");
            if (soundEffectsSlider == null) Debug.LogError("Sound Effects Slider reference missing");
            if (musicVolumeText == null) Debug.LogError("Music Volume Text reference missing");
            if (soundEffectsText == null) Debug.LogError("Sound Effects Text reference missing");
        }
    }

    private void Start()
    {
        InitializeVolumeControl();
        ApplyInitialVolumes();
    }

    // Rest of your existing methods remain unchanged
    private void InitializeVolumeControl()
    {
        if (isMainMenu)
        {
            InitializeSlider(masterVolumeSlider, masterVolumeText, MASTER_VOLUME_KEY);
        }
        else
        {
            InitializeSlider(musicVolumeSlider, musicVolumeText, MUSIC_VOLUME_KEY);
            InitializeSlider(soundEffectsSlider, soundEffectsText, SOUND_VOLUME_KEY);
        }
    }

    private void ApplyInitialVolumes()
    {
        float masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, DEFAULT_VOLUME);
        masterMixer.SetFloat(MASTER_VOLUME_KEY, ConvertToDecibels(masterVolume));

        if (!isMainMenu)
        {
            float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, DEFAULT_VOLUME);
            float soundVolume = PlayerPrefs.GetFloat(SOUND_VOLUME_KEY, DEFAULT_VOLUME);
            SetVolume(MUSIC_VOLUME_KEY, musicVolume, musicVolumeText);
            SetVolume(SOUND_VOLUME_KEY, soundVolume, soundEffectsText);
        }
    }

    private void InitializeSlider(Slider slider, TextMeshProUGUI text, string key)
    {
        if (slider == null) return;

        // Load the saved volume, but don't trigger events yet
        slider.onValueChanged.RemoveAllListeners();

        float savedVolume = PlayerPrefs.GetFloat(key, DEFAULT_VOLUME);
        slider.value = savedVolume;
        UpdateVolumeText(text, savedVolume);

        // Now add the listener after setting the initial value
        slider.onValueChanged.AddListener((value) =>
        {
            SetVolume(key, value, text);

            // If this is music volume, update the audio source directly
            if (key == MUSIC_VOLUME_KEY && AudioManager.instance != null)
            {
                AudioManager.instance.UpdateVolume(key, value);
            }
        });

        // Apply the volume once
        SetVolume(key, savedVolume, text);
    }


    private void SetVolume(string key, float volume, TextMeshProUGUI text)
    {
        // Ensure volume stays within valid range (0-1)
        volume = Mathf.Clamp01(volume);

        // Handle volume conversion with special care for very low values
        float decibelValue;
        if (volume < 0.0001f)  // If volume is extremely low
        {
            // Use a scaled approach for near-zero volumes instead of complete silence
            decibelValue = Mathf.Lerp(-60f, -40f, volume / 0.0001f);
            Debug.Log($"Near-zero volume handling for {key}: Mapping {volume} to {decibelValue}dB");
        }
        else
        {
            // Normal logarithmic conversion for regular volumes
            decibelValue = 20f * Mathf.Log10(volume);
            Debug.Log($"Normal volume handling for {key}: Converting {volume} to {decibelValue}dB");
        }

        // Apply the volume to the audio mixer
        masterMixer.SetFloat(key, decibelValue);

        // Update the UI text to reflect the current volume
        UpdateVolumeText(text, volume);

        // Save the volume setting for persistence
        PlayerPrefs.SetFloat(key, volume);
        PlayerPrefs.Save();

        // Special handling for master volume to maintain relative volumes
        if (key == MASTER_VOLUME_KEY && !isMainMenu)
        {
            // Get the saved volumes for music and sound effects
            float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, DEFAULT_VOLUME);
            float soundVolume = PlayerPrefs.GetFloat(SOUND_VOLUME_KEY, DEFAULT_VOLUME);

            // Calculate relative volumes while preserving their individual ratios
            float scaledMusicVolume = musicVolume * volume;
            float scaledSoundVolume = soundVolume * volume;

            // Apply the scaled volumes with the same near-zero protection
            float musicDB = (scaledMusicVolume < 0.0001f)
                ? Mathf.Lerp(-60f, -40f, scaledMusicVolume / 0.0001f)
                : 20f * Mathf.Log10(scaledMusicVolume);

            float soundDB = (scaledSoundVolume < 0.0001f)
                ? Mathf.Lerp(-60f, -40f, scaledSoundVolume / 0.0001f)
                : 20f * Mathf.Log10(scaledSoundVolume);

            // Apply the calculated volumes to the mixer
            masterMixer.SetFloat(MUSIC_VOLUME_KEY, musicDB);
            masterMixer.SetFloat(SOUND_VOLUME_KEY, soundDB);

            Debug.Log($"Updated relative volumes - Music: {musicDB}dB, Sound: {soundDB}dB");
        }
    }

    private void UpdateVolumeText(TextMeshProUGUI text, float volume)
    {
        Debug.LogError($"Updating volume text. Text component: {(text != null ? "exists" : "null")}, Volume: {volume}");
        if (text != null)
        {
            string newText = isMainMenu ?
                $"Volume: {Mathf.RoundToInt(volume * 100)}%" :
                $"{Mathf.RoundToInt(volume * 100)}%";
            Debug.LogError($"Setting text to: {newText}");
            text.text = newText;
            Debug.LogError($"Text component text property is now: {text.text}");
        }
    }

    private float ConvertToDecibels(float volume)
    {
        // Add a small minimum value to prevent complete silence
        const float MIN_VOLUME = 0.0001f;

        // If volume is greater than MIN_VOLUME, convert normally
        // Otherwise, use a scaled approach for very quiet but not silent audio
        if (volume > MIN_VOLUME)
        {
            return 20f * Mathf.Log10(volume);
        }
        else
        {
            // Scale very low volumes linearly between -60dB and -40dB
            return Mathf.Lerp(-60f, -40f, volume / MIN_VOLUME);
        }
    }
}