using UnityEngine;

public class DeplacementFluide : MonoBehaviour
{
    public float vitesse = 5f;

    private Rigidbody2D rb;
    private float inputX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Entrée horizontale (A/D, Q/D, flèches)
        inputX = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        // Déplacement fluide via la physique
        rb.linearVelocity = new Vector2(inputX * vitesse, rb.linearVelocity.y);
    }
}