using UnityEngine;

public class SimpleMagnet2D : MonoBehaviour
{
    public float speed = 8f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("resource"))
        {
            other.transform.position = Vector2.MoveTowards(
                other.transform.position,
                transform.root.position, // le tank
                speed * Time.deltaTime
            );
        }
    }
}