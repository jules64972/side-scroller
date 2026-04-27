using UnityEngine;

public class AutoGun2D : MonoBehaviour
{
    [Header("Détection")]
    public float detectionRadius = 8f;

    [Header("Rotation")]
    public float rotationSpeed = 720f;

    [Header("Tir")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.05f; // cadence élevée (20 tirs/sec)

    private Transform target;
    private float fireTimer;

    void Update()
    {
        FindTarget();

        if (target != null)
        {
            AimAtTarget();
            Shoot();
        }
    }

    void FindTarget()
    {
        target = null;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRadius
        );

        float closestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("projectilemoustique"))
            {
                float dist = Vector2.Distance(
                    transform.position,
                    hit.transform.position
                );

                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    target = hit.transform;
                }
            }
        }
    }

    void AimAtTarget()
    {
        Vector2 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Si ton sprite regarde vers le haut, enlève 90f
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    void Shoot()
    {
        if (firePoint == null || projectilePrefab == null) return;

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;

            Instantiate(
                projectilePrefab,
                firePoint.position,
                firePoint.rotation
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}