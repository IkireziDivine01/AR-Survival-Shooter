using UnityEngine;

/// <summary>
/// Melee enemy: charges the player and deals damage at close range.
/// Health = 1 (dies in 1 hit). Damage value differs from ShooterEnemy.
/// </summary>
public class MeleeEnemy : EnemyBase
{
    [Header("Melee Settings")]
    public int   meleeDamage   = 20;
    public float attackRange   = 1.5f;
    public float attackCooldown = 1.5f;

    private float lastAttackTime;

    // ── EnemyBase Implementation ───────────────────────────────────────────

    protected override void Start()
    {
        maxHealth  = 1;   // 1 bullet to kill
        scoreValue = 10;
        base.Start();
    }

    protected override void MoveTowardPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > attackRange)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
    }

    protected override void TryAttack()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            Attack();
        }
    }

    private void Attack()
    {
        // Play melee damage sound
        AudioManager.Instance.Play(AudioManager.Instance.enemyMeleeAttackSound);

        // Find the player and deal damage
        var ph = player.GetComponent<PlayerHealth>();
        if (ph != null) ph.TakeDamage(meleeDamage);
    }
}
