using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyToSpawn;
    public float timeToSpawn;
    private float spawnCounter;

    [Header("Level Control")]
    public int maxEnemiesForLevel;
    private int enemiesSpawned = 0;
    private int enemiesDefeated = 0;
    private bool isSpawningComplete = false;
    private bool isLevelComplete = false;
    public float levelCompleteDelay = 2f;

    void Start()
    {
        spawnCounter = timeToSpawn;
        SetupLevelSpawns();
        Debug.Log($"[EnemySpawner] Initialized in {SceneManager.GetActiveScene().name} with {maxEnemiesForLevel} enemies");
    }

    void SetupLevelSpawns()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // Configure enemy count based on level
        switch (currentScene)
        {
            case "Level01":
                maxEnemiesForLevel = 25;
                Debug.Log("[EnemySpawner] Level 1 configured: 25 enemies");
                break;
            case "Level02":
                maxEnemiesForLevel = 20;
                Debug.Log("[EnemySpawner] Level 2 configured: 20 enemies");
                break;
            case "Level03":
                maxEnemiesForLevel = 15;
                Debug.Log("[EnemySpawner] Level 3 configured: 15 enemies");
                break;
            default:
                maxEnemiesForLevel = 10;
                Debug.LogWarning($"[EnemySpawner] Unknown level '{currentScene}', defaulting to 10 enemies");
                break;
        }
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.isPaused)
        {
            return;
        }

        HandleEnemySpawning();
        CheckLevelCompletion();
    }

    private void HandleEnemySpawning()
    {
        if (enemiesSpawned < maxEnemiesForLevel)
        {
            spawnCounter -= Time.deltaTime;
            if (spawnCounter <= 0)
            {
                SpawnEnemy();
            }
        }
        else if (!isSpawningComplete)
        {
            isSpawningComplete = true;
            Debug.Log("[EnemySpawner] All enemies spawned for this level");
        }
    }

    private void CheckLevelCompletion()
    {
        if (!isLevelComplete && isSpawningComplete && enemiesDefeated >= maxEnemiesForLevel)
        {
            StartCoroutine(HandleLevelComplete());
        }
    }

    void SpawnEnemy()
    {
        spawnCounter = timeToSpawn;
        GameObject enemy = Instantiate(enemyToSpawn, transform.position, transform.rotation);

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyDeath += HandleEnemyDeath;
            Debug.Log($"[EnemySpawner] Enemy {enemiesSpawned + 1} spawned. Progress: {enemiesSpawned + 1}/{maxEnemiesForLevel}");
        }
        else
        {
            Debug.LogError("[EnemySpawner] Spawned enemy missing EnemyHealth component!");
        }

        enemiesSpawned++;
    }

    private void HandleEnemyDeath()
    {
        enemiesDefeated++;
        float completionPercentage = (enemiesDefeated / (float)maxEnemiesForLevel) * 100;
        Debug.Log($"[EnemySpawner] Enemy defeated! Progress: {enemiesDefeated}/{maxEnemiesForLevel} ({completionPercentage:F1}%)");
    }

    IEnumerator HandleLevelComplete()
    {
        isLevelComplete = true;
        string currentScene = SceneManager.GetActiveScene().name;
        Debug.Log($"[EnemySpawner] Level Complete! Current Scene: {currentScene}");

        string nextSceneName = DetermineNextScene(currentScene);
        Debug.Log($"[EnemySpawner] Preparing transition from {currentScene} to {nextSceneName}");

        yield return new WaitForSeconds(levelCompleteDelay);

        if (SceneTransitionManager.instance != null)
        {
            Debug.Log($"[EnemySpawner] Initiating transition to {nextSceneName}");
            SceneTransitionManager.instance.TransitionToScene(nextSceneName, TransitionType.Level);
        }
        else
        {
            Debug.LogWarning("[EnemySpawner] TransitionManager not found, using direct scene load");
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private string DetermineNextScene(string currentScene)
    {
        switch (currentScene)
        {
            case "Level01":
                return "Level02";
            case "Level02":
                return "Level03";  // Changed to progress to Level03
            case "Level03":
                return "FinalScreen";
            default:
                Debug.LogError($"[EnemySpawner] Unexpected scene name: {currentScene}");
                return "MainMenu";
        }
    }

    private void OnDisable()
    {
        // Clean up any remaining enemy references
        GameObject[] remainingEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in remainingEnemies)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.OnEnemyDeath -= HandleEnemyDeath;
            }
        }
    }
}