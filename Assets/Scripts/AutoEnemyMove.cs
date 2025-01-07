using UnityEngine;
using UnityEngine.AI;

public class AutoEnemyMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed;
    public float distanceToStop;
    // Building avoidance parameters - keeping ranges shorter for more aggressive behavior
    public float buildingDetectionRange = 1.5f;   // Shorter detection range than regular enemies
    public float avoidanceDistance = 2f;          // Shorter avoidance distance for aggressive positioning
    public LayerMask buildingLayer;

    [Header("Weapon Settings")]
    public GameObject bullet;
    public Transform firePoint;
    // Full auto parameters
    public float fireRate = 0.1f;
    public float overheatTime = 3f;
    public float cooldownTime = 1.5f;

    [Header("Components")]
    public NavMeshAgent agent;
    public Animator animator;

    // Weapon state management
    private float fireTimer;
    private float heatLevel;
    private bool isOverheated;
    private bool isFiring;
    private float recoilResetTime = 0.1f;
    private float currentRecoilTime;

    // Movement and targeting
    private Vector3 target;
    private Vector3[] checkDirections;
    private bool isRepositioning = false;
    private float repositionTimer = 0f;
    private const float REPOSITION_TIMEOUT = 1f;

    private void Awake()
    {
        // Initialize building detection directions for efficient checking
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

        for (int i = 0; i < checkDirections.Length; i++)
        {
            checkDirections[i] = checkDirections[i].normalized;
        }
    }

    private void Start()
    {
        // Initialize weapon and agent
        ResetWeaponState();
        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = distanceToStop;
        }
    }

    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.isPaused)
            return;

        if (PlayerMove.instance == null)
            return;

        // Update target position
        target = PlayerMove.instance.transform.position;

        // Handle building avoidance and movement
        if (HandleBuildingAvoidance())
        {
            // If avoiding buildings, continue weapon management but don't change position
            ManageWeaponState(false);
        }
        else
        {
            // Normal pursuit and attack behavior
            float distanceToTarget = Vector3.Distance(transform.position, target);
            bool isInRange = distanceToTarget <= distanceToStop;

            if (!isInRange)
            {
                PursueTarget();
            }
            else
            {
                EngageTarget();
            }

            ManageWeaponState(isInRange);
        }
    }

    private bool HandleBuildingAvoidance()
    {
        // If currently repositioning, check if we should continue
        if (isRepositioning)
        {
            repositionTimer += Time.deltaTime;
            if (repositionTimer >= REPOSITION_TIMEOUT)
            {
                isRepositioning = false;
                repositionTimer = 0f;
            }
            return isRepositioning;
        }

        // Check for buildings in all directions
        foreach (Vector3 direction in checkDirections)
        {
            if (Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit,
                buildingDetectionRange, buildingLayer))
            {
                if (hit.collider.CompareTag("Building"))
                {
                    // Calculate escape route
                    Vector3 escapeDirection = (transform.position - hit.point).normalized;
                    escapeDirection.y = 0;

                    // Try to find position that maintains line of sight to player
                    Vector3 potentialPosition = transform.position + (escapeDirection * avoidanceDistance);
                    if (NavMesh.SamplePosition(potentialPosition, out NavMeshHit navHit,
                        avoidanceDistance, NavMesh.AllAreas))
                    {
                        // Check if we maintain line of sight to player from new position
                        Vector3 directionToPlayer = (PlayerMove.instance.transform.position -
                            navHit.position).normalized;
                        if (!Physics.Raycast(navHit.position, directionToPlayer, buildingDetectionRange,
                            buildingLayer))
                        {
                            agent.SetDestination(navHit.position);
                            animator.SetBool("isMoving", true);
                            isRepositioning = true;
                            repositionTimer = 0f;
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    private void PursueTarget()
    {
        agent.destination = target;
        animator.SetBool("isMoving", true);

        // Cool down weapon while moving
        if (heatLevel > 0)
        {
            heatLevel = Mathf.Max(0, heatLevel - Time.deltaTime * 2);
        }
    }

    private void EngageTarget()
    {
        agent.destination = transform.position;
        animator.SetBool("isMoving", false);

        if (!isOverheated)
        {
            HandleAutoFiring();
        }
    }

    private void HandleAutoFiring()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            FireBullet();
            fireTimer = fireRate;
            heatLevel = Mathf.Min(heatLevel + fireRate, overheatTime);
        }
    }

    private void FireBullet()
    {
        firePoint.LookAt(PlayerMove.instance.transform.position + new Vector3(0f, 1.6f, 0f));
        Vector3 targetDirection = PlayerMove.instance.transform.position - transform.position;
        float angle = Vector3.SignedAngle(targetDirection, transform.forward, Vector3.up);

        if (Mathf.Abs(angle) < 30f)
        {
            // Add spread to full auto fire
            Quaternion spreadRotation = firePoint.rotation * Quaternion.Euler(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                0
            );

            Instantiate(bullet, firePoint.position, spreadRotation);
            animator.SetTrigger("fire");
            isFiring = true;
            currentRecoilTime = 0;
        }
        else
        {
            transform.LookAt(PlayerMove.instance.transform.position);
        }
    }

    private void ManageWeaponState(bool isEngaging)
    {
        // Handle overheating
        if (heatLevel >= overheatTime && !isOverheated)
        {
            isOverheated = true;
        }

        // Cool down when overheated
        if (isOverheated)
        {
            heatLevel -= Time.deltaTime;
            if (heatLevel <= 0)
            {
                ResetWeaponState();
            }
        }

        // Handle recoil animation
        if (isFiring)
        {
            currentRecoilTime += Time.deltaTime;
            if (currentRecoilTime >= recoilResetTime)
            {
                isFiring = false;
                currentRecoilTime = 0;
            }
        }

        // Cool down faster when not engaging
        if (!isEngaging && heatLevel > 0)
        {
            heatLevel = Mathf.Max(0, heatLevel - Time.deltaTime * 2);
        }
    }

    private void ResetWeaponState()
    {
        isOverheated = false;
        heatLevel = 0;
        fireTimer = 0;
    }

    // Visualization for debugging
    private void OnDrawGizmosSelected()
    {
        // Building detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, buildingDetectionRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanceToStop);

        // Show detection rays
        if (checkDirections != null)
        {
            Gizmos.color = Color.cyan;
            foreach (Vector3 direction in checkDirections)
            {
                Gizmos.DrawRay(transform.position + Vector3.up, direction * buildingDetectionRange);
            }
        }
    }
}