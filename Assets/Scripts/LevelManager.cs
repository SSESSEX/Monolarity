using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Scene References")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string level01Scene = "Level01";
    [SerializeField] private string level02Scene = "Level02";
    [SerializeField] private string level03Scene = "Level03";
    [SerializeField] private string finalScreenScene = "FinalScreen";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ProgressToNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        string nextScene = DetermineNextLevel(currentScene);

        if (string.IsNullOrEmpty(nextScene))
        {
            Debug.LogError("[LevelManager] Could not determine next level");
            return;
        }

        TransitionToLevel(nextScene);
    }

    private string DetermineNextLevel(string currentScene)
    {
        switch (currentScene)
        {
            case "Level01":
                Debug.Log("[LevelManager] Progressing from Level01 to Level02");
                return level02Scene;
            case "Level02":
                Debug.Log("[LevelManager] Progressing from Level02 to Level03");
                return level03Scene;
            case "Level03":
                Debug.Log("[LevelManager] Completing final level, moving to end screen");
                return finalScreenScene;
            default:
                Debug.LogWarning("[LevelManager] Unknown level progression state");
                return null;
        }
    }

    private void TransitionToLevel(string sceneName)
    {
        if (SceneTransitionManager.instance != null)
        {
            TransitionType transitionType = DetermineTransitionType(sceneName);
            SceneTransitionManager.instance.TransitionToScene(sceneName, transitionType);
        }
        else
        {
            Debug.LogWarning("[LevelManager] No TransitionManager found - using direct scene load");
            SceneManager.LoadScene(sceneName);
        }
    }

    private TransitionType DetermineTransitionType(string targetScene)
    {
        if (targetScene == finalScreenScene)
            return TransitionType.Menu;
        if (targetScene == mainMenuScene)
            return TransitionType.Menu;
        return TransitionType.Level;
    }

    public void RestartCurrentLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        TransitionToLevel(currentScene);
    }

    public void ReturnToMainMenu()
    {
        TransitionToLevel(mainMenuScene);
    }

    public bool IsPlayableLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        return currentScene == level01Scene ||
               currentScene == level02Scene ||
               currentScene == level03Scene;
    }
}