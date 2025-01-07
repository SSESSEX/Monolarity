using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;

    [Header("References")]
    [SerializeField] private Canvas transitionCanvas;
    [SerializeField] private Image fadeImage;
    [SerializeField] private Animator animator;


    // Adding animation duration constants for clarity
    private const float FADE_ANIMATION_DURATION = 0.75f;
    private const float ANIMATION_START_DELAY = 0.1f;

    private bool isTransitioning = false;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        // Check if we already have an instance that came from Boot
        var existingManagers = FindObjectsOfType<SceneTransitionManager>();

        if (existingManagers.Length > 1)
        {
            // If this is a scene-included copy, destroy it
            if (this != instance)
            {
                Debug.Log("[TransitionManager] Found in scene, removing duplicate");
                Destroy(gameObject);
                return;
            }
        }

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SetupComponents();
            SceneManager.sceneLoaded += OnSceneLoaded;
            Debug.Log("[TransitionManager] Initialized successfully from Boot");
        }
        else
        {
            Debug.Log("[TransitionManager] Instance exists - cleaning up duplicate");
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void SetupComponents()
    {
        if (!transitionCanvas || !fadeImage || !animator)
        {
            Debug.LogError("[TransitionManager] Missing required components!");
            return;
        }

        // Setup canvas group
        canvasGroup = transitionCanvas.gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = transitionCanvas.gameObject.AddComponent<CanvasGroup>();
        }

        // Initialize components with consistent method
        ConfigureTransitionComponents(true);
        SetImageAlpha(0f);  // Start fully transparent

        // Reset animator
        animator.Rebind();
        animator.Update(0f);

        Debug.Log($"[TransitionManager] Components initialized - Image color: {fadeImage.color}, CanvasGroup alpha: {canvasGroup.alpha}");
    }

    private IEnumerator HandleSceneTransition(string sceneName, TransitionType transitionType)
    {
        isTransitioning = true;

        // Configure components for transition
        ConfigureTransitionComponents(true);
        yield return new WaitForEndOfFrame();

        // Start fade to black
        Debug.Log("[TransitionManager] Starting fade in");
        animator.ResetTrigger("TransitionLevelEnd");
        animator.SetTrigger("TransitionLevelStart");
        yield return new WaitForSeconds(0.1f);
        yield return new WaitForSeconds(FADE_ANIMATION_DURATION);

        // Handle scene loading
        AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(sceneName);
        sceneLoad.allowSceneActivation = false;

        while (sceneLoad.progress < 0.9f)
        {
            yield return null;
        }

        SetImageAlpha(1f); // Ensure fully black before activation
        yield return new WaitForSeconds(0.1f);
        sceneLoad.allowSceneActivation = true;

        while (!sceneLoad.isDone)
        {
            yield return null;
        }

        // Short delay before fade-out
        yield return new WaitForSeconds(0.2f);

        // Start fade out
        Debug.Log("[TransitionManager] Starting fade out");
        animator.ResetTrigger("TransitionLevelStart");
        animator.SetTrigger("TransitionLevelEnd");
        yield return new WaitForSeconds(FADE_ANIMATION_DURATION);

        // Cleanup
        ConfigureTransitionComponents(false);
        SetImageAlpha(0f); // Fully transparent after cleanup
        isTransitioning = false;

        Debug.Log("[TransitionManager] Transition complete");
    }


    private void ConfigureTransitionComponents(bool transitionActive)
    {
        // Basic setup remains unchanged
        transitionCanvas.enabled = true;
        fadeImage.gameObject.SetActive(true);

        // Adjust canvas group behavior
        canvasGroup.blocksRaycasts = transitionActive;
        canvasGroup.interactable = false;
        canvasGroup.alpha = 1f; // Keep consistent visibility

        // Maintain render order only during active transitions
        transitionCanvas.sortingOrder = transitionActive ? 9999 : 0;

        Debug.Log($"[TransitionManager] Components configured - Active: {transitionActive}, SortOrder: {transitionCanvas.sortingOrder}");
    }

    // This public method needs to be added to the SceneTransitionManager class
    public void TransitionToScene(string sceneName, TransitionType transitionType)
    {
        if (!isTransitioning && !string.IsNullOrEmpty(sceneName))
        {
            Debug.Log($"[TransitionManager] Starting transition to {sceneName}");
            StartCoroutine(HandleSceneTransition(sceneName, transitionType));
        }
    }

    // Keep the SetImageAlpha method as is - it's well designed
    // Set the alpha for both the image and the CanvasGroup
    private void SetImageAlpha(float alpha)
    {
        // Update the image alpha
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;

        // Update the CanvasGroup alpha if it exists
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha; // Synchronize with the CanvasGroup
            canvasGroup.interactable = alpha > 0; // Disable interactions if fully transparent
            canvasGroup.blocksRaycasts = alpha > 0; // Block raycasts only if visible
        }

        Debug.Log($"[TransitionManager] Set image alpha to: {alpha}");
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[TransitionManager] Scene loaded: {scene.name}");
    }
}