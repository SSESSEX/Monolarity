using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool isPaused { get; private set; }

    [Header("Game State")]
    public float waitAfterDeath = 3f;
    public int killedEnemies;

    [Header("Pause Components")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject volumeControlsParent;
    [SerializeField] private AudioManager audioManager;

    // State tracking
    private bool uiInitialized = false;
    private string lastSceneName;  // Track scene transitions
    private int sceneLoadCount = 0;  // Track total scene loads
    private const float UI_SEARCH_DELAY = 0.5f;  // Delay before searching for UI

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            lastSceneName = SceneManager.GetActiveScene().name;
            Debug.Log($"[GameManager] Instance created and set to persist. Starting in scene: {lastSceneName}");
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Debug.Log("[GameManager] Duplicate instance destroyed");
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {

        Debug.Log("[GameManager] Starting initialization");
        StartCoroutine(InitialSetup());
    }

    private IEnumerator InitialSetup()
    {
        yield return new WaitForSeconds(UI_SEARCH_DELAY);
        FindUIReferences();
        InitializeMenuStates(false);
        UpdateCursorState();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        sceneLoadCount++;
        Debug.Log($"[GameManager] Scene changed from {lastSceneName} to {scene.name} (Load count: {sceneLoadCount})");
        lastSceneName = scene.name;

        // Reset state for new scene
        isPaused = false;
        Time.timeScale = 1f;
        uiInitialized = false;

        // Special handling for later levels
        if ((scene.name == "Level02" || scene.name == "Level03") && sceneLoadCount > 1)
        {
            Debug.Log($"[GameManager] Using extended UI search for {scene.name}");
            StartCoroutine(ExtendedUISearch());
        }
        else
        {
            StartCoroutine(FindUIReferencesDelayed());
        }

        UpdateCursorState();
    }

    private IEnumerator ExtendedUISearch()
    {
        Debug.Log("[GameManager] Starting extended UI search...");

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            Debug.Log($"[GameManager] UI Search attempt {attempt}/3");
            yield return new WaitForSeconds(UI_SEARCH_DELAY);

            FindUIReferences();
            if (pauseMenuUI != null && volumeControlsParent != null)
            {
                Debug.Log("[GameManager] UI components found successfully");
                break;
            }
        }

        InitializeMenuStates(false);
        uiInitialized = true;
        LogUIState();
    }

    private IEnumerator FindUIReferencesDelayed()
    {
        yield return new WaitForSeconds(UI_SEARCH_DELAY);
        FindUIReferences();
        InitializeMenuStates(false);
        uiInitialized = true;
        LogUIState();
    }

    private void FindUIReferences()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log($"[GameManager] === Starting UI Search in {currentScene.name} ===");

        // First try to find by direct reference if we already have it
        if (pauseMenuUI != null && pauseMenuUI.scene.IsValid())
        {
            Debug.Log($"[GameManager] Using existing PauseMenu reference at: {GetGameObjectPath(pauseMenuUI)}");
            Debug.Log($"[GameManager] PauseMenu active state: {pauseMenuUI.activeSelf}");
            return;  // Keep existing reference if it's still valid
        }

        // Search for pause menu by tag
        GameObject foundPauseMenu = GameObject.FindGameObjectWithTag("PauseMenu");
        if (foundPauseMenu != null)
        {
            pauseMenuUI = foundPauseMenu;
            Debug.Log($"[GameManager] Found PauseMenu UI at: {GetGameObjectPath(foundPauseMenu)}");
            Debug.Log($"[GameManager] PauseMenu active state: {foundPauseMenu.activeSelf}");
            Debug.Log($"[GameManager] PauseMenu has Canvas: {foundPauseMenu.GetComponentInParent<Canvas>() != null}");
        }
        else
        {
            // Try finding by hierarchy path if tag search failed
            GameObject uiCanvas = GameObject.Find("UI Canvas");
            if (uiCanvas != null)
            {
                Transform pauseMenu = uiCanvas.transform.Find("Pause Menu");
                if (pauseMenu != null)
                {
                    pauseMenuUI = pauseMenu.gameObject;
                    Debug.Log($"[GameManager] Found PauseMenu by hierarchy search");
                    // Add the tag if it's missing
                    if (pauseMenuUI.tag == "Untagged")
                    {
                        pauseMenuUI.tag = "PauseMenu";
                        Debug.Log($"[GameManager] Added missing PauseMenu tag");
                    }
                }
            }

            if (pauseMenuUI == null)
            {
                Debug.LogError($"[GameManager] No PauseMenu found in scene: {currentScene.name}");
                ListAllUIObjects();
            }
        }

        // Search for volume controls
        GameObject foundVolumeControls = GameObject.FindGameObjectWithTag("VolumeControls");
        if (foundVolumeControls != null)
        {
            volumeControlsParent = foundVolumeControls;
            Debug.Log($"[GameManager] Found VolumeControls at: {GetGameObjectPath(foundVolumeControls)}");
            Debug.Log($"[GameManager] VolumeControls active state: {foundVolumeControls.activeSelf}");
        }
        else
        {
            // Try finding by hierarchy path
            GameObject uiCanvas = GameObject.Find("UI Canvas");
            if (uiCanvas != null)
            {
                Transform volumeControls = uiCanvas.transform.Find("VolumeControlsParent");
                if (volumeControls != null)
                {
                    volumeControlsParent = volumeControls.gameObject;
                    if (volumeControlsParent.tag == "Untagged")
                    {
                        volumeControlsParent.tag = "VolumeControls";
                        Debug.Log($"[GameManager] Added missing VolumeControls tag");
                    }
                }
            }

            if (volumeControlsParent == null)
            {
                Debug.LogError($"[GameManager] No VolumeControls found in scene: {currentScene.name}");
            }
        }

        // Find audio manager if needed
        if (audioManager == null)
        {
            audioManager = FindObjectOfType<AudioManager>();
            Debug.Log($"[GameManager] AudioManager {(audioManager != null ? "found" : "not found")}");
        }

        // Final validation
        Debug.Log($"[GameManager] === UI Search Results ===");
        Debug.Log($"PauseMenu: {(pauseMenuUI != null ? "Found" : "Missing")}");
        Debug.Log($"VolumeControls: {(volumeControlsParent != null ? "Found" : "Missing")}");
        Debug.Log($"AudioManager: {(audioManager != null ? "Found" : "Missing")}");
    }

    private void ListAllUIObjects()
    {
        Debug.Log("[GameManager] === Detailed UI Hierarchy Scan ===");
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        Debug.Log($"Found {canvases.Length} Canvas objects in scene");

        foreach (Canvas canvas in canvases)
        {
            Debug.Log($"Canvas: {GetGameObjectPath(canvas.gameObject)}");
            Debug.Log($"Canvas Properties: Active={canvas.gameObject.activeSelf}, Enabled={canvas.enabled}");

            foreach (Transform child in canvas.GetComponentsInChildren<Transform>(true)) // true to include inactive
            {
                string status = child.gameObject.activeSelf ? "Active" : "Inactive";
                Debug.Log($"- {GetGameObjectPath(child.gameObject)}");
                Debug.Log($"  Status: {status}, Tag: {child.tag}");
            }
        }
    }

    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform parent = obj.transform.parent;
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        return path;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log($"[GameManager] Escape key pressed. UI Initialized: {uiInitialized}, Current scene: {SceneManager.GetActiveScene().name}");
            if (uiInitialized)
            {
                PauseUnpause();
            }
            else
            {
                Debug.LogWarning("[GameManager] Ignoring Escape key - UI not initialized");
                LogUIState();
            }
        }
    }

    private void InitializeMenuStates(bool state)
    {
        Debug.Log($"[GameManager] Initializing menu states to: {state}");
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(state);
            Debug.Log($"[GameManager] Set PauseMenu state: {state}, Actual state: {pauseMenuUI.activeSelf}");
        }

        if (volumeControlsParent != null)
        {
            volumeControlsParent.SetActive(state);
            Debug.Log($"[GameManager] Set VolumeControls state: {state}, Actual state: {volumeControlsParent.activeSelf}");
        }
    }

    public void PauseUnpause()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        isPaused = !isPaused;
        Debug.Log($"[GameManager] === Pause State Change Requested ===");
        Debug.Log($"Scene: {currentScene.name}, Attempting to: {(isPaused ? "Pause" : "Unpause")}");

        // Validate and potentially repair UI references
        if (pauseMenuUI == null || !pauseMenuUI.scene.IsValid())
        {
            Debug.Log("[GameManager] PauseMenu reference invalid - attempting to repair");
            FindUIReferences();

            if (pauseMenuUI == null)
            {
                Debug.LogError("[GameManager] Critical: Could not restore PauseMenu reference");
                isPaused = !isPaused; // Revert pause state
                return;
            }
        }

        // Apply pause state
        pauseMenuUI.SetActive(isPaused);
        Debug.Log($"[GameManager] PauseMenu visibility set to: {isPaused}");
        Debug.Log($"[GameManager] PauseMenu actual state: {pauseMenuUI.activeSelf}");
        Debug.Log($"[GameManager] PauseMenu location: {GetGameObjectPath(pauseMenuUI)}");

        // Update game state
        Time.timeScale = isPaused ? 0f : 1f;
        UpdateCursorState();

        // Handle additional UI elements
        if (volumeControlsParent != null)
        {
            volumeControlsParent.SetActive(isPaused);
            Debug.Log($"[GameManager] VolumeControls visibility set to: {isPaused}");
        }

        // Handle audio
        if (audioManager != null)
        {
            audioManager.HandlePause(isPaused);
            Debug.Log("[GameManager] Audio pause state updated");
        }

        Debug.Log($"[GameManager] === Pause State Change Complete ===");
        Debug.Log($"TimeScale: {Time.timeScale}, Cursor Visible: {Cursor.visible}");
    }

    private void UpdateCursorState()
    {
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
        Debug.Log($"[GameManager] Updated cursor - Visible: {Cursor.visible}, Locked: {Cursor.lockState == CursorLockMode.Locked}");
    }

    private void LogUIState()
    {
        Debug.Log("=== GameManager UI State ===");
        Debug.Log($"Scene: {SceneManager.GetActiveScene().name}");
        Debug.Log($"UI Initialized: {uiInitialized}");
        Debug.Log($"PauseMenu exists: {pauseMenuUI != null}");
        Debug.Log($"VolumeControls exists: {volumeControlsParent != null}");
        Debug.Log($"Is Paused: {isPaused}");
        Debug.Log($"TimeScale: {Time.timeScale}");
        if (pauseMenuUI != null) Debug.Log($"PauseMenu Active: {pauseMenuUI.activeSelf}");
        if (volumeControlsParent != null) Debug.Log($"VolumeControls Active: {volumeControlsParent.activeSelf}");
    }

    public void Resume()
    {
        if (isPaused)
        {
            Debug.Log("[GameManager] Resume requested");
            PauseUnpause();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Debug.Log("[GameManager] Cleaned up scene loaded listener");
        }
    }


}