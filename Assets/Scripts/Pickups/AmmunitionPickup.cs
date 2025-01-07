using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmunitionPickup : MonoBehaviour
{
    private bool collected;
    private PickupSpawner spawner;

    private void Start()
    {
        spawner = FindObjectOfType<PickupSpawner>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && !collected)
        {
            PlayerMove.instance.activeGun.GetAmmunition();
            if (spawner != null)
            {
                spawner.PickupCollected(gameObject, false);
            }
            collected = true;
            Destroy(gameObject);
        }
    }
}