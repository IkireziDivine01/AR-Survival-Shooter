using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Manages the player's health. Triggers game over when HP hits zero.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;

    [Header("Feedback")]
    public UnityEvent OnDamaged;  // hook up screen flash in inspector
    public UnityEvent OnDeath;

    public int CurrentHealth { get; private set; }

    void Awake() => CurrentHealth = maxHealth;

    // ── Public API ─────────────────────────────────────────────────────────

    public void TakeDamage(int amount)
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;
        if (CurrentHealth <= 0) return;

        CurrentHealth -= amount;
        CurrentHealth  = Mathf.Max(CurrentHealth, 0);

        OnDamaged?.Invoke();
        AudioManager.Instance.Play(AudioManager.Instance.playerHitSound);

        // Update health UI via event
        UIManager.Instance.UpdateHealth(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
        UIManager.Instance.UpdateHealth(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        AudioManager.Instance.Play(AudioManager.Instance.playerDeathSound);
        OnDeath?.Invoke();
        GameManager.Instance.EndGame();
    }
}
