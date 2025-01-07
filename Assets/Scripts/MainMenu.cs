using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string firstLevel = "Level01";

    [Header("UI References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        // Find buttons if not assigned
        if (playButton == null)
        {
            playButton = transform.Find("Play Button")?.GetComponent<Button>();
        }

        if (quitButton == null)
        {
            quitButton = transform.Find("Quit Button")?.GetComponent<Button>();
        }

        SetupButtons();
    }

    private void SetupButtons()
    {
        if (playButton != null)
        {
            // Remove all existing listeners to prevent duplicates
            playButton.onClick.RemoveAllListeners();
            // Add our PlayGame method
            playButton.onClick.AddListener(PlayGame);
            Debug.Log("[MainMenu] Play button initialized");
        }
        else
        {
            Debug.LogError("[MainMenu] Play button not found!");
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    public void PlayGame()
    {
        Debug.Log("[MainMenu] Play button clicked");

        // Disable the button immediately to prevent double-clicks
        if (playButton != null)
        {
            playButton.interactable = false;
        }

        if (SceneTransitionManager.instance != null)
        {
            Debug.Log("[MainMenu] Starting transition to: " + firstLevel);
            SceneTransitionManager.instance.TransitionToScene(firstLevel, TransitionType.GameStart);
        }
        else
        {
            Debug.LogWarning("[MainMenu] No TransitionManager found - direct scene load");
            SceneManager.LoadScene(firstLevel);
        }
    }

    public void QuitGame()
    {
        Debug.Log("[MainMenu] Quit button clicked");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnEnable()
    {
        // Ensure buttons are properly set up when the script is enabled
        SetupButtons();
    }
}