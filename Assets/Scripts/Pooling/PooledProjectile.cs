using System.Collections;
using UnityEngine;

/// <summary>
/// Behaviour for a pooled projectile.
/// Moves forward, deals damage on hit, then returns itself to the pool.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PooledProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed    = 20f;
    public float lifetime = 3f;
    public int   damage   = 1;  // set by PlayerShooter or ShooterEnemy

    private Rigidbody rb;
    private Coroutine autoReturnCoroutine;

    void Awake() => rb = GetComponent<Rigidbody>();

    // Called by Unity when SetActive(true)
    void OnEnable()
    {
        // Reset velocity
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Launch forward
        rb.linearVelocity = transform.forward * speed;

        // Auto-return after lifetime expires
        autoReturnCoroutine = StartCoroutine(AutoReturn());
    }

    void OnDisable()
    {
        if (autoReturnCoroutine != null)
        {
            StopCoroutine(autoReturnCoroutine);
            autoReturnCoroutine = null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Hit an enemy
        if (other.TryGetComponent<EnemyBase>(out var enemy))
        {
            enemy.TakeDamage(damage);
            Return();
            return;
        }

        // Hit the player (enemy projectile case)
        if (other.TryGetComponent<PlayerHealth>(out var player))
        {
            player.TakeDamage(damage);
            Return();
        }
    }

    private void Return() => ObjectPool.Instance.ReturnProjectile(gameObject);

    private IEnumerator AutoReturn()
    {
        yield return new WaitForSeconds(lifetime);
        Return();
    }
}
