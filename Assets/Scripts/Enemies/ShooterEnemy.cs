using UnityEngine;

/// <summary>
/// Shooter enemy: approaches to shoot range, then fires pooled projectiles.
/// Health = 3 (needs 3 bullets to kill). Demonstrates Polymorphism via EnemyBase.
/// </summary>
public class ShooterEnemy : EnemyBase
{
    [Header("Shooter Settings")]
    public float shootRange    = 8f;
    public float stopRange     = 6f;     // stops moving once within this range
    public float shootCooldown = 2f;
    public int   projectileDamage = 15;
    public Transform muzzlePoint;        // assign in prefab

    private float lastShootTime;

    // ── EnemyBase Implementation ───────────────────────────────────────────

    protected override void Start()
    {
        maxHealth  = 3;   // 3 bullets to kill — different from MeleeEnemy
        scoreValue = 25;
        base.Start();
    }

    protected override void MoveTowardPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        // Always face player
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        // Only move if outside stop range
        if (dist > stopRange)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
        }
    }

    protected override void TryAttack()
    {
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= shootRange && Time.time - lastShootTime >= shootCooldown)
        {
            lastShootTime = Time.time;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (muzzlePoint == null) return;

        // Get pooled projectile
        GameObject proj = ObjectPool.Instance.GetProjectile();
        proj.transform.position = muzzlePoint.position;
        proj.transform.rotation = muzzlePoint.rotation;

        if (proj.TryGetComponent<PooledProjectile>(out var p))
            p.damage = projectileDamage;

        AudioManager.Instance.Play(AudioManager.Instance.enemyShootSound);
    }
}
