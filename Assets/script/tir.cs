using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TankShoot : MonoBehaviour
{
    [Header("Projectile")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 10f;
    public float projectileDamage = 20f;
    public float projectileRange = 10f;

    [Header("Fire Control")]
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    [Header("Reload System")]
    public float reloadTime = 1.5f;
    private bool isReloading = false;

    [Header("Sound")]
    public AudioClip shootSound;

    private AudioSource audioSource;

    // Animation
    public Animator myAnimator;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isReloading)
            return;

        Vector2 direction = firePoint.right;
        Vector2 velocity = direction * projectileSpeed;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();

            nextFireTime = Time.time + fireRate;

            StartCoroutine(Reload());
        }
    }

    void Shoot()
    {
        GameObject proj = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        Debug.Log(proj);

        // Son de tir
        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }

        // Animation
        myAnimator.SetFloat("shoot", 0.5f);

        StartCoroutine(EndAnim());

        Projectile p = proj.GetComponent<Projectile>();

        p.speed = projectileSpeed;
        p.damage = projectileDamage;
        p.range = projectileRange;

        Vector2 direction = firePoint.right;

        p.Launch(direction);
    }

    IEnumerator EndAnim()
    {
        yield return new WaitForSeconds(0.08f);

        myAnimator.SetFloat("shoot", 0f);
    }

    IEnumerator Reload()
    {
        isReloading = true;

        float timer = 0f;

        while (timer < reloadTime)
        {
            timer += Time.deltaTime;

            yield return null;
        }

        isReloading = false;
    }
}