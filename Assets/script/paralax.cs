using UnityEngine;

public class InfiniteParallax : MonoBehaviour
{
    public float parallaxSpeed = 0.5f;

    private Transform cam;
    private float length;
    private float startPos;

    void Start()
    {
        cam = Camera.main.transform;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        length = sr.bounds.size.x;

        startPos = transform.position.x;
    }

    void Update()
    {
        float temp = cam.position.x * (1 - parallaxSpeed);
        float dist = cam.position.x * parallaxSpeed;

        transform.position = new Vector3(startPos + dist, transform.position.y, transform.position.z);

        if (temp > startPos + length)
            startPos += length;
        else if (temp < startPos - length)
            startPos -= length;
    }
}