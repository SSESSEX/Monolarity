using UnityEngine;
using UnityEngine.AI;

public class BurstEnemyMove : MonoBehaviour
{
    public float moveSpeed, distanceToStop;
    private Vector3 target;
    public NavMeshAgent agent;
    public GameObject bullet;
    public Transform firePoint;

    // Burst fire parameters
    public int burstCount = 3;         // Number of bullets in each burst
    public float burstFireRate = 0.1f;  // Time between shots in a burst
    public float burstCooldown = 2f;    // Time between bursts

    private float burstFireTimer;       // Timer for shots within burst
    private float burstCooldownTimer;   // Timer between bursts
    private int currentBurstShots;      // Counter for shots fired in current burst
    private bool isBursting;            // Are we currently in a burst?

    // Animation handling
    public Animator animator;
    private bool isFiring = false;
    private float recoilResetTime = 0.2f;
    private float currentRecoilTime = 0;

    void Start()
    {
        ResetBurstTimers();
    }

    void Update()
    {
        target = PlayerMove.instance.transform.position;
        agent.destination = target;

        float distanceToTarget = Vector3.Distance(transform.position, target);
        bool isInRange = distanceToTarget <= distanceToStop;

        // Handle movement and animation states
        if (!isInRange)
        {
            agent.destination = target;
            animator.SetBool("isMoving", true);
            ResetBurstTimers();  // Reset burst state when moving
        }
        else
        {
            agent.destination = transform.position;
            animator.SetBool("isMoving", false);
            HandleBurstFiring();
        }

        // Handle recoil animation timing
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

    private void HandleBurstFiring()
    {
        // If we're in cooldown, update timer
        if (burstCooldownTimer > 0)
        {
            burstCooldownTimer -= Time.deltaTime;
            return;
        }

        // If we're not currently in a burst, start one
        if (!isBursting)
        {
            isBursting = true;
            currentBurstShots = 0;
            burstFireTimer = 0;
        }

        // Handle firing within the burst
        if (isBursting)
        {
            burstFireTimer -= Time.deltaTime;
            if (burstFireTimer <= 0 && currentBurstShots < burstCount)
            {
                FireBullet();
                currentBurstShots++;
                burstFireTimer = burstFireRate;

                // If we've fired all shots in the burst
                if (currentBurstShots >= burstCount)
                {
                    isBursting = false;
                    burstCooldownTimer = burstCooldown;
                }
            }
        }
    }

    private void FireBullet()
    {
        firePoint.LookAt(PlayerMove.instance.transform.position + new Vector3(0f, 1.6f, 0f));
        Vector3 targetDirection = PlayerMove.instance.transform.position - transform.position;
        float angle = Vector3.SignedAngle(targetDirection, transform.forward, Vector3.up);

        if (Mathf.Abs(angle) < 30f)
        {
            Instantiate(bullet, firePoint.position, firePoint.rotation);
            animator.SetTrigger("fire");
            isFiring = true;
            currentRecoilTime = 0;
        }
        else
        {
            transform.LookAt(PlayerMove.instance.transform.position);
            ResetBurstTimers();
        }
    }

    private void ResetBurstTimers()
    {
        isBursting = false;
        currentBurstShots = 0;
        burstFireTimer = 0;
        burstCooldownTimer = 0;
    }
}