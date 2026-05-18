using UnityEngine;

public class DeplacementFluide : MonoBehaviour
{
    public float vitesse = 5f;

    [Header("Son")]
    public AudioClip sonMarche;

    private Rigidbody2D rb;
    private float inputX;

    private AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        audioSource = GetComponent<AudioSource>();

        audioSource.clip = sonMarche;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // Entrée horizontale
        inputX = Input.GetAxisRaw("Horizontal");

        // Son de marche
        if (inputX != 0)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            audioSource.Stop();
        }
    }

    void FixedUpdate()
    {
        // Déplacement fluide
        rb.linearVelocity = new Vector2(
            inputX * vitesse,
            rb.linearVelocity.y
        );
    }
}