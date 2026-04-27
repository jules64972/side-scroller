using UnityEngine;

public class CanonRotation : MonoBehaviour
{
    public float angleMin = -45f;   // Limite basse
    public float angleMax = 45f;    // Limite haute

    void Update()
    {
        // Position de la souris dans le monde
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Direction du canon vers la souris
        Vector2 direction = mousePos - transform.position;

        // Calcul de l’angle en degrés
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Limitation de l’angle
        angle = Mathf.Clamp(angle, angleMin, angleMax);

        // Application de la rotation
        transform.localRotation = Quaternion.Euler(0, 0, angle);
    }
}