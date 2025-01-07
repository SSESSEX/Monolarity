using UnityEngine;
using System.Collections;

public class LevelCameraIntro : MonoBehaviour
{
    [Header("Intro Settings")]
    [SerializeField] private Vector3 introOffset = new Vector3(0, 10, -5);
    [SerializeField] private float transitionDuration = 4f;
    [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Camera cameraScript;
    private bool transitionComplete = false;

    void Start()
    {
        // Get your existing camera script
        cameraScript = GetComponent<Camera>();
        if (cameraScript == null || cameraScript.cameraTarget == null)
        {
            Debug.LogError("Camera script or target not found!");
            return;
        }

        // Temporarily disable your camera script during the intro
        cameraScript.enabled = false;

        // Set initial position relative to the target
        transform.position = cameraScript.cameraTarget.position + introOffset;

        // Start the transition
        StartCoroutine(TransitionCamera());
    }

    private IEnumerator TransitionCamera()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = cameraScript.cameraTarget.position;

        while (elapsed < transitionDuration)
        {
            // Calculate smooth progress
            float progress = transitionCurve.Evaluate(elapsed / transitionDuration);

            // Smoothly move camera
            Vector3 currentOffset = Vector3.Lerp(introOffset, Vector3.zero, progress);
            transform.position = cameraScript.cameraTarget.position + currentOffset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Enable your original camera script to resume normal following
        cameraScript.enabled = true;

        // Clean up by destroying this intro script
        Destroy(this);
    }

    void Update()
    {
        // Allow skipping the intro with spacebar
        if (!transitionComplete && Input.GetKeyDown(KeyCode.Space))
        {
            StopAllCoroutines();
            cameraScript.enabled = true;
            Destroy(this);
        }
    }
}