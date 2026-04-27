using UnityEngine;

public class GunProjectile2D : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;
    public int damage = 20;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Avance TOUJOURS vers l’avant du gun (axe X+)
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name=="projectile moustique(Clone)")
        {
            collision.gameObject.GetComponent<HP>().SetHP(10);
        }

    }
}
    