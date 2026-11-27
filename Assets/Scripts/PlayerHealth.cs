using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings (1.0 = 1 Full Heart, 0.25 = 1/4 Heart)")]
    public float maxHealth = 3f;
    public float currentHealth = 3f;
    public float wrongAnswerDamage = 0.25f;

    public event Action<float, float, float> OnHealthChanged; // (current, max, delta)
    public event Action OnPlayerDied;

    private bool isDead;

    void Awake()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
    }

    void Start()
    {
        NotifyHealthChanged(0f);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        float previous = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        float actualDelta = currentHealth - previous; // Negative when damaged

        NotifyHealthChanged(actualDelta);

        if (actualDelta < -0.0001f)
        {
            CameraController2D camController = CameraController2D.Instance != null
                ? CameraController2D.Instance
                : FindFirstObjectByType<CameraController2D>();

            if (camController != null)
            {
                camController.ShakeWrongAnswer();
            }
        }

        if (currentHealth <= 0.0001f)
        {
            currentHealth = 0f;
            isDead = true;
            OnPlayerDied?.Invoke();
        }
    }

    public void TakeWrongAnswerDamage()
    {
        TakeDamage(wrongAnswerDamage);
    }

    public void RestoreFullHealth()
    {
        isDead = false;
        float previous = currentHealth;
        currentHealth = maxHealth;
        NotifyHealthChanged(currentHealth - previous);
    }

    public bool IsDead()
    {
        return isDead || currentHealth <= 0.0001f;
    }

    private void NotifyHealthChanged(float delta)
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth, delta);
    }
}