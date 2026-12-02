
using UnityEngine;
using System.Collections;
using TMPro;

public class CastleHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 1000;

    [Header("UI")]
    [SerializeField] private TMP_Text healthText;

    [Header("Hit Animation")]
    [SerializeField] private float shakeAngle = 3f;
    [SerializeField] private float shakeDuration = 0.15f;

    private int currentHealth;
    private Quaternion startRotation;
    private Coroutine shakeCoroutine;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        startRotation = transform.localRotation;
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        transform.localRotation = startRotation;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
            return;

        if (GameManager.IsGameOver)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        UpdateHealthUI();

        Debug.Log(
            "Замок получил урон! HP: " +
            currentHealth + "/" + maxHealth
        );

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeCastle());

        if (currentHealth <= 0 && GameManager.Instance != null)
        {
            GameManager.Instance.LoseGame();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text =
                "Здоровье замка: " +
                currentHealth + "/" + maxHealth;
        }
    }

    private IEnumerator ShakeCastle()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            float angle = Mathf.Sin(elapsed * 60f) * shakeAngle;

            transform.localRotation =
                startRotation * Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        transform.localRotation = startRotation;
        shakeCoroutine = null;
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        shakeAngle = Mathf.Max(0f, shakeAngle);
        shakeDuration = Mathf.Max(0.01f, shakeDuration);
    }
}
