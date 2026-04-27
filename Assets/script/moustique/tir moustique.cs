using UnityEngine;

public class EnemyShooter2D : MonoBehaviour
{
    [Header("Références")]
    public Transform firePoint;          // Position d'où partent les projectiles
    public GameObject projectilePrefab;  // Le prefab du projectile (avec Rigidbody2D)
    public Transform target;             // Le joueur

    [Header("Paramètres de tir")]
    public float fireRate = 1f;          // Tirs par seconde
    public float projectileSpeed = 10f;  // Vitesse du projectile

    private float fireCooldown = 0f;

    void Update()
    {
        if (target == null) return;

        fireCooldown -= Time.deltaTime;

        if (fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    void Shoot()
    {
        // Instancie le projectile
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // Direction vers le joueur
        Vector2 direction = (target.position - firePoint.position).normalized;

        // Récupère le Rigidbody2D
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }
        else
        {
            Debug.LogError("Le projectile n'a PAS de Rigidbody2D !");
        }
    }
}