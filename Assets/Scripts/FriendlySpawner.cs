using UnityEngine;
using System.Collections.Generic;

public class FriendlySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject friendlyPrefab;            // Your friendly AI prefab
    public Transform[] spawnPoints;              // Array of spawn points
    public float initialSpawnDelay = 1f;        // Delay before first spawn
    public int maxFriendlies = 3;               // Maximum number of friendly AIs

    [Header("Spawn Control")]
    private int friendliesSpawned = 0;          // Track how many we've spawned
    private List<GameObject> activeFriendlies = new List<GameObject>();  // Track active friendlies
    private float spawnTimer;

    void Start()
    {
        // Validate setup
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[FriendlySpawner] No spawn points assigned!");
            return;
        }

        if (friendlyPrefab == null)
        {
            Debug.LogError("[FriendlySpawner] No friendly prefab assigned!");
            return;
        }

        // Initialize spawn timer
        spawnTimer = initialSpawnDelay;
        Debug.Log($"[FriendlySpawner] Initialized with {spawnPoints.Length} spawn points");
    }

    void Update()
    {
        // Don't spawn if game is paused
        if (GameManager.instance != null && GameManager.instance.isPaused)
            return;

        // Remove any destroyed friendlies from our tracking list
        activeFriendlies.RemoveAll(f => f == null);

        // Only spawn if we haven't reached the maximum
        if (friendliesSpawned < maxFriendlies)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnFriendly();
                // Reset timer for next spawn
                spawnTimer = initialSpawnDelay;
            }
        }
    }

    void SpawnFriendly()
    {
        // Get a random spawn point
        int spawnIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[spawnIndex];

        // Create the friendly AI
        GameObject friendly = Instantiate(friendlyPrefab,
                                       spawnPoint.position,
                                       spawnPoint.rotation);

        // Add to our tracking list
        activeFriendlies.Add(friendly);
        friendliesSpawned++;

        Debug.Log($"[FriendlySpawner] Spawned friendly {friendliesSpawned} at point {spawnIndex}");
    }

    // Optional: Method to check if all friendlies are dead
    public bool AllFriendliesLost()
    {
        // Remove any null references
        activeFriendlies.RemoveAll(f => f == null);
        return friendliesSpawned >= maxFriendlies && activeFriendlies.Count == 0;
    }

    private void OnDrawGizmos()
    {
        // Visualize spawn points in editor
        if (spawnPoints != null)
        {
            Gizmos.color = Color.blue;
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, 0.5f);
                    Gizmos.DrawLine(point.position, point.position + point.forward * 2);
                }
            }
        }
    }
}