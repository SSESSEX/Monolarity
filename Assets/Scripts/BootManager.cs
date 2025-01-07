using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootManager : MonoBehaviour
{
    [Header("Boot Settings")]
    [SerializeField] private string firstScene = "MainMenu";
    [SerializeField] private float initDelay = 0.1f;
    [SerializeField] private bool debugMode = true;

    [Header("Camera Setup")]
    [SerializeField] private Vector3 introPosition = new Vector3(50, 0, -5);
    [SerializeField] private Vector3 introRotation = new Vector3(0, 0, 0);
    

    private void Start()
    {
        if (debugMode) Debug.Log("[BootManager] Starting game initialization");
        StartCoroutine(InitializeGame());
    }

    private IEnumerator InitializeGame()
    {
        yield return new WaitForSeconds(initDelay);

        // Setup camera animation
        UnityEngine.Camera mainCam = UnityEngine.Camera.main;
        if (mainCam != null)
        {
            // Ensure camera is orthographic
            mainCam.orthographic = true;

            // Get or add animator component
            Animator animator = mainCam.gameObject.GetComponent<Animator>();
            if (animator == null)
            {
                animator = mainCam.gameObject.AddComponent<Animator>();
            }

            // Store camera's final position for the animation to target
            Vector3 finalPosition = mainCam.transform.position;
            Quaternion finalRotation = mainCam.transform.rotation;

            // Set initial position
            mainCam.transform.position = introPosition;
            mainCam.transform.rotation = Quaternion.Euler(introRotation);

            // Trigger the animation
            animator.Play("IntroCamera", 0, 0f);
        }

        // Load first scene
        if (Application.CanStreamedLevelBeLoaded(firstScene))
        {
            if (SceneTransitionManager.instance != null)
            {
                if (debugMode) Debug.Log("[BootManager] Starting transition to " + firstScene);
                SceneTransitionManager.instance.TransitionToScene(firstScene, TransitionType.GameStart);
            }
            else
            {
                SceneManager.LoadScene(firstScene);
            }
        }
        else
        {
            Debug.LogError($"[BootManager] Scene '{firstScene}' not found in build settings!");
        }
    }
}