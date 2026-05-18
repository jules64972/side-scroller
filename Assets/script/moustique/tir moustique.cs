using UnityEngine;

public class EnemyShooter2D : MonoBehaviour
{
    public Transform firePoint;
    public GameObject projectilePrefab;
    public Transform target;

    public float fireRate = 1f;
    public float projectileSpeed = 10f;

    public float shootRange = 8f;

    private float fireCooldown = 0f;

    void Update()
    {
        if (target == null)
            return;

        fireCooldown -= Time.deltaTime;

        if (PlayerInFront() && fireCooldown <= 0f)
        {
            Shoot();

            fireCooldown = 1f / fireRate;
        }
    }

    bool PlayerInFront()
    {
        Vector2 directionToPlayer =
            (target.position - transform.position).normalized;

        float distance =
            Vector2.Distance(transform.position, target.position);

        if (distance > shootRange)
            return false;

        // Vérifie devant
        float dot = Vector2.Dot(
            -transform.right,
            directionToPlayer
        );

        return dot > 0.3f;
    }

    void Shoot()
    {
        GameObject proj = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Vector2 direction =
            (target.position - firePoint.position).normalized;

        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            shootRange
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position + (-transform.right * shootRange)
        );
    }
}