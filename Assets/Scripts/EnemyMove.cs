using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    public float moveSpeed, distanceToStop;
    private Vector3 target;
    public NavMeshAgent agent;
    public GameObject bullet;
    public Transform firePoint;

    public float fireRate = 0.5f;  // Time between shots
    private float fireCount;

    // Recoil handling
    private bool isFiring = false;
    private float recoilResetTime = 0.2f;
    private float currentRecoilTime = 0;

    public Animator animator;

    void Start()
    {
        if (PlayerMove.instance == null)
        {
            Debug.LogError("PlayerMove instance is missing!");
        }

        fireCount = 0;
    }

    void Update()
    {
        // First check if game is paused
        if (GameManager.instance != null && GameManager.instance.isPaused)
        {
            return;
        }

        // Then check if player instance exists
        if (PlayerMove.instance == null)
        {
            return;
        }


        target = PlayerMove.instance.transform.position;
        agent.destination = target;

        float distanceToTarget = Vector3.Distance(transform.position, target);
        bool isInRange = distanceToTarget <= distanceToStop;

        // Handle movement and animations
        if (!isInRange)
        {
            agent.destination = target;
            animator.SetBool("isMoving", true);
        }
        else
        {
            agent.destination = transform.position;
            animator.SetBool("isMoving", false);

            // Handle shooting
            if (fireCount <= 0 && !isFiring)
            {
                HandleFiring();
            }
        }

        // Update firing cooldown
        if (fireCount > 0)
        {
            fireCount -= Time.deltaTime;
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

    private void HandleFiring()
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
            fireCount = fireRate;  // Reset the fire cooldown
        }
        else
        {
            transform.LookAt(PlayerMove.instance.transform.position);
        }
    }
}