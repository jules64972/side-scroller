using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HeartHealth player = collision.GetComponent<HeartHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}