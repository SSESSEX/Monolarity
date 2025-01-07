using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class FinalScreen : MonoBehaviour
{
    public string mainMenuScene;
    public TextMeshProUGUI killedEnemiesText;
    public static FinalScreen instance;

    private void Awake()
    {
        instance = this;
        EnsureEventSystem();

        // Force unlock cursor state
        StartCoroutine(ForceCursorState());
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current == null)
        {
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Debug.Log("[FinalScreen] Created new EventSystem");
        }
    }

    private IEnumerator ForceCursorState()
    {
        // Wait a few frames to ensure other systems have initialized
        for (int i = 0; i < 3; i++)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 1f;
            yield return null;
        }

        Debug.Log("[FinalScreen] Forced cursor state - Visible: " + Cursor.visible);
    }

    void Start()
    {
        // Make sure UI is ready before trying to update it
        StartCoroutine(InitializeUI());
    }

    IEnumerator InitializeUI()
    {
        // Wait for GameManager to be available
        yield return new WaitUntil(() => GameManager.instance != null);

        if (killedEnemiesText != null)
        {
            killedEnemiesText.text = "KILLED ENEMIES: " + GameManager.instance.killedEnemies;
        }
    }

    void Update()
    {
        if (killedEnemiesText != null && GameManager.instance != null)
        {
            killedEnemiesText.text = "KILLED ENEMIES: " + GameManager.instance.killedEnemies;
        }
    }

    public void MainMenu()
    {
        Debug.Log("[FinalScreen] Main Menu button clicked");
        // Double-check these states before loading
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}