using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    public int currentHealth;
    public event Action OnEnemyDeath;

    // Animation components
    private Animator animator;
    private bool isDying = false;
    public float deathAnimationDuration = 1.5f;

    // References to components we need to disable on death
    private NavMeshAgent navAgent;
    private Collider enemyCollider;
    private EnemyMove moveComponent;

    // New physics components for death handling
    private Rigidbody rb;
    private bool hasStartedDeath = false;

    private void Awake()
    {
        // Get the animator from children (for hierarchical models)
        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogWarning($"[EnemyHealth] No Animator component found in {gameObject.name} or its children");
        }
        else
        {
            Debug.Log($"[EnemyHealth] Found animator on {animator.gameObject.name}");
        }

        // Cache all component references
        navAgent = GetComponent<NavMeshAgent>();
        enemyCollider = GetComponent<Collider>();
        moveComponent = GetComponent<EnemyMove>();
        rb = GetComponent<Rigidbody>();

        // Initialize physics state
        if (rb != null)
        {
            rb.isKinematic = true;  // Start kinematic until death
            rb.useGravity = true;   // Ensure gravity is enabled
        }
    }

    public void DamageEnemy(int damage)
    {
        if (isDying) return;

        currentHealth -= damage;

        if (currentHealth <= 0 && !isDying)
        {
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        if (hasStartedDeath) yield break;  // Prevent multiple death sequences

        hasStartedDeath = true;
        isDying = true;

        // Configure physics for death
        SetupDeathPhysics();

        // Disable AI and movement components
        DisableEnemyComponents();

        if (animator != null)
        {
            // Reset any existing animation states
            animator.ResetTrigger("fire");
            animator.SetBool("isMoving", false);

            Debug.Log($"[EnemyHealth] Triggering death animation on {gameObject.name}");
            animator.SetTrigger("die");

            Debug.Log($"[EnemyHealth] Die trigger parameter value: {animator.GetBool("die")}");

            // Wait for animation
            yield return new WaitForSeconds(deathAnimationDuration);
            Debug.Log($"[EnemyHealth] Death animation complete on {gameObject.name}");
        }
        else
        {
            Debug.LogError($"[EnemyHealth] No animator found on {gameObject.name}");
        }

        // Notify subscribers and update game state
        OnEnemyDeath?.Invoke();
        if (GameManager.instance != null)
        {
            GameManager.instance.killedEnemies++;
        }

        // Wait for physics to settle before destroying
        yield return new WaitForSeconds(0.5f);

        Debug.Log($"[EnemyHealth] Destroying {gameObject.name}");
        Destroy(gameObject);
    }

    private void SetupDeathPhysics()
    {
        if (rb != null)
        {
            rb.isKinematic = false;  // Enable physics
            rb.useGravity = true;    // Ensure gravity is active

            // Add a small upward force for more natural fall
            rb.AddForce(Vector3.up * 0.5f, ForceMode.Impulse);

            // Optional: Add slight random rotation
            rb.AddTorque(new Vector3(
                UnityEngine.Random.Range(-1f, 1f),
                0f,  // No rotation around Y to prevent spinning
                UnityEngine.Random.Range(-1f, 1f)
            ) * 0.1f, ForceMode.Impulse);
        }

        // Keep collider active but adjust its properties
        if (enemyCollider != null)
        {
            enemyCollider.isTrigger = false;  // Ensure physical collision
        }
    }

    private void DisableEnemyComponents()
    {
        // Disable navigation
        if (navAgent != null)
        {
            navAgent.isStopped = true;
            navAgent.enabled = false;
            Debug.Log($"[EnemyHealth] Disabled NavMeshAgent on {gameObject.name}");
        }

        // Disable movement script
        if (moveComponent != null)
        {
            moveComponent.enabled = false;
            Debug.Log($"[EnemyHealth] Disabled EnemyMove on {gameObject.name}");
        }
    }

    public bool IsDying()
    {
        return isDying;
    }
}