using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton object pool for projectiles.
/// Pattern: Object Pool
/// Pre-initializes a fixed pool of projectiles at startup.
/// No Instantiate or Destroy calls occur during active gameplay.
/// </summary>
public class ObjectPool : MonoBehaviour
{
    // ── Singleton ──────────────────────────────────────────────────────────
    public static ObjectPool Instance { get; private set; }

    // ── Inspector ──────────────────────────────────────────────────────────
    [Header("Pool Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int        poolSize = 30;

    // ── Internal Queue ─────────────────────────────────────────────────────
    private Queue<GameObject> pool = new Queue<GameObject>();

    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        PrewarmPool();
    }

    // ── Public API ─────────────────────────────────────────────────────────

    /// <summary>
    /// Retrieve a projectile from the pool, activating it.
    /// Caller is responsible for positioning before use.
    /// </summary>
    public GameObject GetProjectile()
    {
        if (pool.Count > 0)
        {
            var obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }

        // Fallback: grow pool if exhausted (avoids gameplay hiccup)
        Debug.LogWarning("[ObjectPool] Pool exhausted — growing. Consider increasing pool size.");
        return CreateProjectile();
    }

    /// <summary>
    /// Return a projectile to the pool, deactivating it.
    /// Called by PooledProjectile itself after use.
    /// </summary>
    public void ReturnProjectile(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    // ── Private ────────────────────────────────────────────────────────────

    private void PrewarmPool()
    {
        for (int i = 0; i < poolSize; i++)
            pool.Enqueue(CreateProjectile());
    }

    private GameObject CreateProjectile()
    {
        var obj = Instantiate(projectilePrefab);
        obj.SetActive(false);
        obj.transform.SetParent(transform); // keep hierarchy clean
        return obj;
    }
}
