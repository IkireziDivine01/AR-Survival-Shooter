using UnityEngine;

/// <summary>
/// Player shooting system. Uses ObjectPool — no Instantiate/Destroy during gameplay.
/// </summary>
public class PlayerShooter : MonoBehaviour
{
    [Header("Shoot Settings")]
    public Transform muzzlePoint;      // empty GameObject at gun barrel
    public float     shootCooldown = 0.3f;
    public int       bulletDamage  = 1; // enemies have health >1 to require multiple hits

    private float lastShootTime;

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        // Tap to shoot (mobile)
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            TryShoot();

        // Mouse click (editor testing)
        if (Input.GetMouseButtonDown(0))
            TryShoot();
    }

    private void TryShoot()
    {
        if (Time.time - lastShootTime < shootCooldown) return;
        lastShootTime = Time.time;

        // Get pooled projectile — NO Instantiate
        GameObject proj = ObjectPool.Instance.GetProjectile();
        if (proj == null) return;

        // Position and orient at muzzle
        proj.transform.position = muzzlePoint.position;
        proj.transform.rotation = muzzlePoint.rotation;

        // Configure damage
        if (proj.TryGetComponent<PooledProjectile>(out var p))
            p.damage = bulletDamage;

        AudioManager.Instance.Play(AudioManager.Instance.playerShootSound);
    }
}
