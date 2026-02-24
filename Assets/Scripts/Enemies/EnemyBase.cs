using System.Collections;
using UnityEngine;

/// <summary>
/// Abstract base class for all enemy types.
/// Demonstrates: Abstraction, Inheritance, Polymorphism.
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    // ── Shared Fields ──────────────────────────────────────────────────────
    [Header("Base Stats")]
    public int   maxHealth  = 1;
    public int   scoreValue = 10;
    public float moveSpeed  = 2f;

    [Header("Audio")]
    public AudioClip hitClip;

    protected Transform  player;
    protected int        currentHealth;
    protected bool       isDead;

    // ══════════════════════════════════════════════════════════════════════

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        // Cache player transform
        var ph = FindFirstObjectByType<PlayerHealth>();
        if (ph != null) player = ph.transform;
    }

    protected virtual void Update()
    {
        if (isDead || GameManager.Instance.CurrentState != GameState.Playing) return;
        if (player == null) return;

        MoveTowardPlayer();
        TryAttack();
    }

    // ── Abstract Methods (must override) ───────────────────────────────────

    /// <summary>Enemy-specific movement logic.</summary>
    protected abstract void MoveTowardPlayer();

    /// <summary>Enemy-specific attack logic.</summary>
    protected abstract void TryAttack();

    // ── Virtual Methods (can override) ─────────────────────────────────────

    public virtual void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (hitClip != null)
            AudioManager.Instance.Play(hitClip);

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        isDead = true;
        GameManager.Instance.AddScore(scoreValue);
        GameManager.Instance.RegisterEnemyKill();
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        // Optional: play death animation / particle, then destroy
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
