using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed, lifeTime;
    public Rigidbody theRigidbody;
    public int damage;
    public bool damageEnemy, damagePlayer;

    void Update()
    {
        theRigidbody.velocity = transform.forward * bulletSpeed;
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Building"))
        {
            Destroy(gameObject);
            return;
        }

        if (other.gameObject.CompareTag("Enemy") && damageEnemy)
        {
            other.gameObject.GetComponent<EnemyHealth>().DamageEnemy(damage);
        }

        if (other.gameObject.CompareTag("Head") && damageEnemy)
        {
            other.transform.parent.gameObject.GetComponent<EnemyHealth>().DamageEnemy(damage * 2);
        }

        if (other.gameObject.CompareTag("Player") && damagePlayer)
        {
            PlayerHealth.instance.DamagePlayer(damage);
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Building"))
        {
            Debug.Log("Collision with building: " + collision.gameObject.name); // For debugging
            Destroy(gameObject);
        }
    }
}