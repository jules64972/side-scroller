using UnityEngine;

public class MosquitoMovement : MonoBehaviour
{
    [Header("Zone interne du moustique")]
    public Vector3 zoneSize = new Vector3(6f, 4f, 6f);

    [Header("Mouvement")]
    public float speed = 2f;
    public float changeTargetTime = 2f;

    private Vector3 zoneCenter;
    private Vector3 targetPosition;
    private float timer;

    public Transform target;

    void Start()
    {
        // La zone est centrée là où le moustique apparaît
        zoneCenter = target.position;
        SetNewTarget();
    }

    void Update()
    {
        timer += Time.deltaTime;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            speed * Time.deltaTime
        );
            


        

        if (timer >= changeTargetTime || Vector3.Distance(transform.position, targetPosition) < 0.3f)
        {
            SetNewTarget();
        }
    }

    void SetNewTarget()
    {
        timer = 0f;

        Vector3 randomOffset = new Vector3(
            Random.Range(-zoneSize.x / 2, zoneSize.x / 2),
            Random.Range(-zoneSize.y / 2, zoneSize.y / 2),
            Random.Range(-zoneSize.z / 2, zoneSize.z / 2)
        );

        targetPosition = zoneCenter + randomOffset;
    }

    // Visualisation de la zone (éditeur uniquement)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(zoneCenter == Vector3.zero ? transform.localPosition : zoneCenter, zoneSize);
    }
}