using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WeaponThrowSystem : MonoBehaviour
{
    [Header("Weapon Throw Settings")]
    public GameObject weaponPrefab; // Reference your SM_SciFi_Weapons_05 prefab
    public Transform throwPoint;
    public float throwForce = 700f;
    public float throwUpwardForce = 0.5f;
    public float rotationalForce = 10f;
    public float explosionRadius = 5f;
    public float explosionDelay = 3f;
    public int maxThrowables = 3;
    private int currentThrowables;

    [Header("Controls")]
    public KeyCode throwKey = KeyCode.G;

    void Start()
    {
        currentThrowables = maxThrowables;
    }

    void Update()
    {
        if (Input.GetKeyDown(throwKey) && currentThrowables > 0)
        {
            ThrowWeapon();
        }
    }

    void ThrowWeapon()
    {
        currentThrowables--;

        // Spawn the weapon slightly in front of the throw point
        GameObject throwableWeapon = Instantiate(weaponPrefab,
            throwPoint.position + throwPoint.forward * 0.5f,
            throwPoint.rotation);

        // Make sure the weapon has a rigidbody for physics
        Rigidbody rb = throwableWeapon.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = throwableWeapon.AddComponent<Rigidbody>();
        }

        // Configure the Rigidbody
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.mass = 1f;
        rb.drag = 0.2f;
        rb.angularDrag = 0.2f;

        // Calculate throw direction
        Vector3 throwDirection = throwPoint.forward + (Vector3.up * throwUpwardForce);

        // Add forces
        rb.AddForce(throwDirection.normalized * throwForce);
        rb.AddTorque(Random.insideUnitSphere * rotationalForce, ForceMode.Impulse);

        // Get the ThrowableWeapon component
        ThrowableWeapon throwableBehavior = throwableWeapon.GetComponent<ThrowableWeapon>();
        if (throwableBehavior == null)
        {
            throwableBehavior = throwableWeapon.AddComponent<ThrowableWeapon>();
        }
        throwableBehavior.explosionRadius = explosionRadius;
        throwableBehavior.explosionDelay = explosionDelay;
        throwableBehavior.explosionEffectPrefab = throwableWeapon.GetComponent<ThrowableWeapon>().explosionEffectPrefab;
    }

    public void AddThrowables(int amount)
    {
        currentThrowables = Mathf.Min(currentThrowables + amount, maxThrowables);
    }
}