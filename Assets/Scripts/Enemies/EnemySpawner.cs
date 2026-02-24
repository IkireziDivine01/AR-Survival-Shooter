using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns Melee and Shooter enemies on the AR plane at increasing intervals.
/// Pattern: Factory (enemy creation centralized here)
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject meleeEnemyPrefab;
    public GameObject shooterEnemyPrefab;

    [Header("Spawn Settings")]
    public float spawnRadius      = 3f;   // radius around game world origin
    public float spawnInterval    = 3f;   // seconds between spawns
    public float intervalDecrease = 0.1f; // interval gets shorter over time (harder)
    public float minInterval      = 0.8f;
    public int   shooterEveryN    = 3;    // spawn a shooter every Nth enemy

    private int   spawnCount;
    private float currentInterval;
    private List<GameObject> activeEnemies = new List<GameObject>();

    // ══════════════════════════════════════════════════════════════════════

    void OnEnable()
    {
        GameManager.Instance.OnStateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    // ── Event Handler ──────────────────────────────────────────────────────

    private void OnStateChanged(GameState state)
    {
        if (state == GameState.Playing)
        {
            currentInterval = spawnInterval;
            StartCoroutine(SpawnLoop());
        }
        else
        {
            StopAllCoroutines();
            WipeAllEnemies();
        }
    }

    // ── Spawn Loop ─────────────────────────────────────────────────────────

    private IEnumerator SpawnLoop()
    {
        while (GameManager.Instance.CurrentState == GameState.Playing)
        {
            yield return new WaitForSeconds(currentInterval);
            SpawnEnemy();

            // Gradually increase difficulty
            currentInterval = Mathf.Max(currentInterval - intervalDecrease, minInterval);
        }
    }

    private void SpawnEnemy()
    {
        spawnCount++;
        bool isShooter = (spawnCount % shooterEveryN == 0);
        GameObject prefab = isShooter ? shooterEnemyPrefab : meleeEnemyPrefab;

        // Random point on circle around game world
        Vector2 circle  = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 spawnPos = transform.position + new Vector3(circle.x, 0, circle.y);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
        activeEnemies.Add(enemy);

        AudioManager.Instance.Play(AudioManager.Instance.enemySpawnSound);
    }

    private void WipeAllEnemies()
    {
        foreach (var e in activeEnemies)
            if (e != null) Destroy(e);
        activeEnemies.Clear();
        spawnCount = 0;
    }
}
