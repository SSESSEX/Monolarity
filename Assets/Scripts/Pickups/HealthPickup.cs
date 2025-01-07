using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int heal;
    private PickupSpawner spawner;

    private void Start()
    {
        spawner = FindObjectOfType<PickupSpawner>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            PlayerHealth.instance.HealPlayer(heal);
            if (spawner != null)
            {
                spawner.PickupCollected(gameObject, true);
            }
            Destroy(gameObject);
        }
    }
}