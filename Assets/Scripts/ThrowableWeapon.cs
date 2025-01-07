using UnityEngine;

public class ThrowableWeapon : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float explosionRadius = 5f;
    public float explosionDelay = 3f;
    public GameObject explosionEffectPrefab;
    public int damageAmount = 10;

    [Header("Audio Settings")]
    public AudioClip explosionSound;
    public AudioClip bounceSound;
    [Range(0f, 1f)]
    public float explosionVolume = 1f;
    [Range(0f, 1f)]
    public float bounceVolume = 0.5f;

    private float countdown;
    private bool hasExploded = false;
    private Rigidbody rb;
    private AudioSource audioSource;

    void Start()
    {
        countdown = explosionDelay;
        rb = GetComponent<Rigidbody>();

        // Setup AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f; // 3D sound
        audioSource.maxDistance = 20f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;

        Debug.Log($"ThrowableWeapon initialized on {gameObject.name}. Countdown: {countdown}");
        Debug.Log($"ExplosionEffect prefab reference: {(explosionEffectPrefab != null ? explosionEffectPrefab.name : "NULL")}");
    }

    void Update()
    {
        if (!hasExploded)
        {
            countdown -= Time.deltaTime;
            if (countdown <= 0f)
            {
                Debug.Log($"Countdown reached zero. Initiating explosion on {gameObject.name}");
                Explode();
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!hasExploded && bounceSound != null)
        {
            audioSource.PlayOneShot(bounceSound, bounceVolume);
            Debug.Log($"Bounce sound played on collision with: {collision.gameObject.name}");
        }
    }

    void Explode()
    {
        hasExploded = true;
        Debug.Log("=== EXPLOSION SEQUENCE START ===");
        Debug.Log($"Position of explosion: {transform.position}");
        Debug.Log($"Explosion Effect Prefab status: {(explosionEffectPrefab != null ? "SET - Name: " + explosionEffectPrefab.name : "NULL")}");

        // Play explosion sound
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position, explosionVolume);
            Debug.Log("Explosion sound played");
        }

        // Create explosion effect
        if (explosionEffectPrefab != null)
        {
            GameObject effectInstance = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            Debug.Log($"Explosion effect instantiated: {effectInstance.name}");

            // Check and play particle systems
            ParticleSystem[] particles = effectInstance.GetComponentsInChildren<ParticleSystem>();
            Debug.Log($"Number of particle systems found: {particles.Length}");

            foreach (ParticleSystem ps in particles)
            {
                Debug.Log($"Particle System '{ps.name}': IsPlaying={ps.isPlaying}, IsAlive={ps.IsAlive()}");
                ps.Clear();
                ps.Play(true);
            }
        }
        else
        {
            Debug.LogError("ExplosionEffectPrefab is null! Check the prefab assignment in the inspector.");
        }

        // Get nearby objects and damage them
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        Debug.Log($"Found {colliders.Length} colliders in explosion radius");

        foreach (Collider nearbyObject in colliders)
        {
            EnemyHealth enemyHealth = nearbyObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                Debug.Log($"Applying {damageAmount} damage to enemy: {nearbyObject.name}");
                enemyHealth.DamageEnemy(damageAmount);
                continue; // Skip force application for enemies
            }

            // Only apply force to non-enemy objects
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null && !nearbyObject.CompareTag("Enemy"))
            {
                rb.AddExplosionForce(1000f, transform.position, explosionRadius, 1f, ForceMode.Impulse);
                Debug.Log($"Applied explosion force to: {nearbyObject.name}");
            }
        }

        // Hide the grenade mesh
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
            Debug.Log("Grenade mesh hidden");
        }

        Debug.Log("=== EXPLOSION SEQUENCE END ===");

        // Destroy after a small delay
        Destroy(gameObject, 0.1f);
    }

    private void OnDestroy()
    {
        Debug.Log($"ThrowableWeapon {gameObject.name} destroyed");
    }
}