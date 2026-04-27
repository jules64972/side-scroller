using UnityEngine;

public class SpawnOnTrigger : MonoBehaviour
{
    public GameObject unitPrefab;   // unité à spawn
    public Transform spawnPoint;    // position de spawn
    public bool spawnOnlyOnce = true;

    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!spawnOnlyOnce || !hasSpawned)
            {
                SpawnUnit();
                hasSpawned = true;
            }
        }
    }

    void SpawnUnit()
    {
        if (unitPrefab != null)
        {
            Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
            Instantiate(unitPrefab, pos, Quaternion.identity);
        }
    }
}