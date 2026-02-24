using UnityEngine;

/// <summary>
/// Singleton AudioManager. All game systems call Play() here.
/// Single AudioSource avoids duplicate component sprawl.
/// Pattern: Singleton
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    // ── Singleton ──────────────────────────────────────────────────────────
    public static AudioManager Instance { get; private set; }

    // ── Sound Clips (assign in Inspector) ─────────────────────────────────
    [Header("Player Sounds")]
    public AudioClip playerShootSound;
    public AudioClip playerHitSound;
    public AudioClip playerDeathSound;

    [Header("Enemy Sounds")]
    public AudioClip enemySpawnSound;
    public AudioClip enemyShootSound;
    public AudioClip enemyMeleeAttackSound;

    [Header("UI Sounds")]
    public AudioClip buttonClickSound;
    public AudioClip gameOverSound;

    // ── Internal ───────────────────────────────────────────────────────────
    private AudioSource audioSource;

    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
    }

    // ── Public API ─────────────────────────────────────────────────────────

    /// <summary>Play a one-shot sound effect.</summary>
    public void Play(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    /// <summary>Play a UI button click sound.</summary>
    public void PlayButtonClick() => Play(buttonClickSound);
}
