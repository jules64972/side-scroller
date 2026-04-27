using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Paramètres du projectile")]
    public float speed = 10f;
    public float damage = 20f;
    public float range = 10f;

    


    private GameObject smokeTrailInstance;
    private Rigidbody2D rb;
    private Vector3 startPosition;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        startPosition = transform.position;

        rb.AddForce(direction * speed, ForceMode2D.Impulse);

        
    }

    void Update()
    {
        if (Vector3.Distance(startPosition, transform.position) >= range)
            Destroy(gameObject);

        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        

        Health target = collision.GetComponent<Health>();
        if (target != null) target.TakeDamage(damage);

        if (collision.tag != "Player")Destroy(gameObject);
    }

    
    
}