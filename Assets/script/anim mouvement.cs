using UnityEngine;

public class DeplacementEtAnimation : MonoBehaviour
{
    public float vitesse = 5f;

    private Rigidbody2D rb;
    private Animator anim;
    private float inputX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>(); // Animator sur l’objet Sprite
    }

    void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");

        anim.SetFloat("vitesse", inputX);


    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(inputX * vitesse, rb.linearVelocity.y);
    }
}