using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HeartHealth : MonoBehaviour
{
    [Header("Vie")]
    public int maxHealth = 5;
    private int currentHealth;

    [Header("UI")]
    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;

        sr = GetComponent<SpriteRenderer>();

        UpdateHearts();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Flash rouge
        sr.color = Color.red;
        Invoke(nameof(ResetColor), 0.1f);

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHearts();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ResetColor()
    {
        sr.color = Color.white;
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHearts();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    void Die()
    {
        SceneManager.LoadScene("GameOver");
    }
}