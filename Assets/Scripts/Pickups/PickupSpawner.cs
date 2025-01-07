using UnityEngine;
using System.Collections;

public class PickupSpawner : MonoBehaviour
{
    [Header("Pickup Prefabs")]
    [SerializeField] private GameObject healthPickupPrefab;
    [SerializeField] private GameObject ammoPickupPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 20f;
    [SerializeField] private int maxHealthPickups = 5;
    [SerializeField] private int maxAmmoPickups = 5;
    [SerializeField] private float respawnTime = 30f;
    [SerializeField] private float spawnHeight = 0.5f;

    private int currentHealthPickups;
    private int currentAmmoPickups;

    private void Start()
    {
        InitialSpawnPickups();
    }

    private void InitialSpawnPickups()
    {
        for (int i = 0; i < maxHealthPickups; i++)
        {
            SpawnPickup(true);
            currentHealthPickups++;
        }

        for (int i = 0; i < maxAmmoPickups; i++)
        {
            SpawnPickup(false);
            currentAmmoPickups++;
        }
    }

    private void SpawnPickup(bool isHealth)
    {
        Vector3 spawnPosition = GetValidSpawnPosition();
        GameObject pickup = Instantiate(isHealth ? healthPickupPrefab : ammoPickupPrefab,
                                     spawnPosition,
                                     Quaternion.identity);

        // Add the visibility component
        AddPickupVisibility(pickup, isHealth);

        // Track the pickup
        if (isHealth)
            currentHealthPickups++;
        else
            currentAmmoPickups++;
    }

    private Vector3 GetValidSpawnPosition()
    {
        Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = new Vector3(randomPoint.x, 10f, randomPoint.y);

        RaycastHit hit;
        if (Physics.Raycast(spawnPosition, Vector3.down, out hit, 20f))
        {
            return hit.point + (Vector3.up * spawnHeight);
        }

        return new Vector3(spawnPosition.x, spawnHeight, spawnPosition.z);
    }

    public void PickupCollected(GameObject pickup, bool isHealth)
    {
        if (isHealth)
            StartCoroutine(RespawnPickup(true));
        else
            StartCoroutine(RespawnPickup(false));
    }

    private IEnumerator RespawnPickup(bool isHealth)
    {
        yield return new WaitForSeconds(respawnTime);
        SpawnPickup(isHealth);
    }

    private void AddPickupVisibility(GameObject pickup, bool isHealth)
    {
        Light pickupLight = pickup.AddComponent<Light>();
        pickupLight.type = LightType.Point;
        pickupLight.range = 3f;
        pickupLight.intensity = 2f;
        pickupLight.color = isHealth ? Color.green : Color.blue;
    }
}