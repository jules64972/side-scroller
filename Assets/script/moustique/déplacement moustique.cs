using UnityEngine;

public class MosquitoMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;

    [Header("Zone Size")]
    public float zoneWidth = 5f;
    public float zoneHeight = 3f;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    void Start()
    {
        startPosition = transform.position;

        ChooseNewTarget();
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
        {
            ChooseNewTarget();
        }
    }

    void ChooseNewTarget()
    {
        float randomX = Random.Range(
            startPosition.x - zoneWidth,
            startPosition.x + zoneWidth
        );

        float randomY = Random.Range(
            startPosition.y - zoneHeight,
            startPosition.y + zoneHeight
        );

        targetPosition = new Vector2(randomX, randomY);
    }
}