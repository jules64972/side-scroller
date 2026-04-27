using UnityEngine;

public class Projectilem : MonoBehaviour
{
    // Appelé automatiquement quand le projectile touche un collider NON-Trigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }

}