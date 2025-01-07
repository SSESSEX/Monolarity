using UnityEngine;
using UnityEngine.AI;

public class FriendlyAI : MonoBehaviour
{
    [Header("Character Reference")]
    public GameObject characterModel;

    [Header("Weapon Settings")]
    public GameObject weaponObject;
    private bool isInCombatStance = false;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float engageDistance = 10f;
    public float buildingDetectionRange = 2f;   // How far to check for buildings
    public float avoidanceDistance = 3f;        // How far to move when avoiding buildings
    public LayerMask buildingLayer;            // Layer for building detection

    [Header("Combat Components")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;

    // Private state variables
    private NavMeshAgent agent;
    private Animator animator;
    private Transform currentTarget;
    private float fireCount;
    private bool isFiring;
    private float recoilResetTime = 0.2f;
    private float currentRecoilTime;
    private Vector3[] checkDirections;

    private void Awake()
    {
        // Initialize our building detection rays in 8 directions
        checkDirections = new Vector3[]
        {
            Vector3.forward,
            Vector3.forward + Vector3.right,
            Vector3.right,
            Vector3.back + Vector3.right,
            Vector3.back,
            Vector3.back + Vector3.left,
            Vector3.left,
            Vector3.forward + Vector3.left
        };

        // Normalize our diagonal directions
        for (int i = 0; i < checkDirections.Length; i++)
        {
            checkDirections[i] = checkDirections[i].normalized;
        }
    }

    private void Start()
    {
        InitializeComponents();
    }

    private void InitializeComponents()
    {
        // Get and configure NavMeshAgent
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = engageDistance;
            agent.acceleration = 12f;
            agent.angularSpeed = 180f;
        }
        else
        {
            Debug.LogError($"[FriendlyAI] Missing NavMeshAgent on {gameObject.name}");
            enabled = false;
            return;
        }

        // Get animator component
        animator = characterModel != null ? characterModel.GetComponent<Animator>()
                                       : GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogWarning($"[FriendlyAI] No animator found on {gameObject.name}");
        }

        // Initialize weapon state
        if (weaponObject != null)
        {
            weaponObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.isPaused)
            return;

        if (HandleBuildingAvoidance())
        {
            // Skip combat behavior while avoiding buildings
            return;
        }

        HandleCombatBehavior();
        UpdateTimers();
    }

    private bool HandleBuildingAvoidance()
    {
        foreach (Vector3 direction in checkDirections)
        {
            if (Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit, buildingDetectionRange, buildingLayer))
            {
                if (hit.collider.CompareTag("Building"))
                {
                    // Calculate escape direction (away from building)
                    Vector3 escapeDirection = (transform.position - hit.point).normalized;
                    escapeDirection.y = 0; // Keep movement horizontal

                    // Find escape position
                    Vector3 escapePosition = transform.position + (escapeDirection * avoidanceDistance);

                    // Validate escape position on NavMesh
                    if (NavMesh.SamplePosition(escapePosition, out NavMeshHit navHit, avoidanceDistance, NavMesh.AllAreas))
                    {
                        agent.SetDestination(navHit.position);
                        animator?.SetBool("isMoving", true);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void HandleCombatBehavior()
    {
        Transform target = FindNearestEnemy();
        if (target != null)
        {
            float distance = Vector3.Distance(transform.position, target.position);
            HandleTargetEngagement(target, distance);
        }
        else
        {
            ResetCombatState();
        }
    }

    private Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = float.MaxValue;
        Transform nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null && !enemyHealth.IsDying())
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance < closestDistance && IsTargetReachable(enemy.transform.position))
                {
                    closestDistance = distance;
                    nearestEnemy = enemy.transform;
                }
            }
        }

        return nearestEnemy;
    }

    private bool IsTargetReachable(Vector3 targetPosition)
    {
        NavMeshPath path = new NavMeshPath();
        return agent.CalculatePath(targetPosition, path) &&
               path.status == NavMeshPathStatus.PathComplete;
    }

    private void HandleTargetEngagement(Transform target, float distance)
    {
        currentTarget = target;

        if (distance > engageDistance)
        {
            // Move to target
            agent.SetDestination(target.position);
            animator?.SetBool("isMoving", true);
            SetCombatStance(false);
        }
        else
        {
            // Attack position
            agent.SetDestination(transform.position);
            animator?.SetBool("isMoving", false);
            SetCombatStance(true);

            if (fireCount <= 0 && !isFiring)
            {
                HandleFiring();
            }
        }
    }

    private void ResetCombatState()
    {
        currentTarget = null;
        agent.SetDestination(transform.position);
        animator?.SetBool("isMoving", false);
        SetCombatStance(false);
    }

    private void SetCombatStance(bool inCombat)
    {
        if (isInCombatStance == inCombat) return;

        isInCombatStance = inCombat;
        if (weaponObject != null)
        {
            weaponObject.SetActive(inCombat);
        }
    }

    private void HandleFiring()
    {
        if (currentTarget == null) return;

        firePoint.LookAt(currentTarget.position + Vector3.up * 1.6f);
        Vector3 targetDirection = currentTarget.position - transform.position;
        float angle = Vector3.SignedAngle(targetDirection, transform.forward, Vector3.up);

        if (Mathf.Abs(angle) < 30f)
        {
            FireWeapon();
        }
        else
        {
            transform.LookAt(currentTarget.position);
        }
    }

    private void FireWeapon()
    {
        GameObject newBullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        if (newBullet.TryGetComponent<Bullet>(out Bullet bullet))
        {
            bullet.damageEnemy = true;
            bullet.damagePlayer = false;
        }

        animator?.SetTrigger("fire");
        isFiring = true;
        currentRecoilTime = 0;
        fireCount = fireRate;
    }

    private void UpdateTimers()
    {
        if (fireCount > 0)
        {
            fireCount -= Time.deltaTime;
        }

        if (isFiring)
        {
            currentRecoilTime += Time.deltaTime;
            if (currentRecoilTime >= recoilResetTime)
            {
                isFiring = false;
                currentRecoilTime = 0;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, buildingDetectionRange);

        // Visualize avoidance distance
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, avoidanceDistance);

        // Show detection rays
        if (checkDirections != null)
        {
            Gizmos.color = Color.red;
            foreach (Vector3 direction in checkDirections)
            {
                Gizmos.DrawRay(transform.position + Vector3.up, direction * buildingDetectionRange);
            }
        }
    }
}