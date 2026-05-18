using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float detectionRange = 8f;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public int damage = 1;
    public float attackCooldown = 1f;

    [Header("Attack Delay")]
    public float damageDelay = 0.4f;

    [Header("Animation")]
    public Animator animator;

    private bool isWalking;
    private bool isAttacking;

    private float attackTimer;

    void Update()
    {
        if (player == null)
            return;

        attackTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, player.position);

        // Flip
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);

        // Si attaque en cours
        if (isAttacking)
            return;

        // Détection
        if (distance <= detectionRange)
        {
            // Attaque
            if (distance <= attackRange)
            {
                StartAttack();
            }
            else
            {
                MoveToPlayer();
            }
        }
        else
        {
            Idle();
        }

        animator.SetBool("isWalking", isWalking);
    }

    void MoveToPlayer()
    {
        isWalking = true;

        Vector2 target = new Vector2(
            player.position.x,
            transform.position.y
        );

        transform.position = Vector2.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }

    void Idle()
    {
        isWalking = false;
    }

    void StartAttack()
    {
        if (attackTimer > 0)
            return;

        attackTimer = attackCooldown;

        isAttacking = true;

        isWalking = false;

        animator.SetTrigger("Attack");

        // Retarde les dégâts
        Invoke(nameof(DealDamage), damageDelay);

        // Fin attaque
        Invoke(nameof(EndAttack), 0.8f);
    }

    void DealDamage()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            HeartHealth hp = player.GetComponent<HeartHealth>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }
    }

    void EndAttack()
    {
        isAttacking = false;
    }
}