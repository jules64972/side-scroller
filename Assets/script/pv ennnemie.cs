using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public GameObject dropPrefab;

    // Sprite mort
    public GameObject deadSpritePrefab;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Spawn des ressources
        if (dropPrefab != null)
        {
            Instantiate(dropPrefab, transform.position, Quaternion.identity);
        }

        // Spawn du sprite mort
        if (deadSpritePrefab != null)
        {
            Instantiate(
                deadSpritePrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // Détruit l'ennemi
        Destroy(gameObject);
    }
}