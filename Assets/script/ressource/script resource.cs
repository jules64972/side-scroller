using UnityEngine;

public class ResourcePickup2D : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ResourceCounter.Add(value);
            Destroy(gameObject);
        }
    }
}