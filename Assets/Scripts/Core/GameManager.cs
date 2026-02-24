using System;
using System.Collections;
using UnityEngine;

public enum GameState { Start, Playing, GameOver }

/// <summary>
/// Singleton GameManager. Owns game state, score, timer, and broadcasts events.
/// Pattern: Singleton + Observer (C# events)
/// </summary>
public class GameManager : MonoBehaviour
{
    // ── Singleton ──────────────────────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ── Inspector ──────────────────────────────────────────────────────────
    [Header("Game Settings")]
    public float gameDuration = 60f;

    // ── Events (Observer Pattern) ──────────────────────────────────────────
    public event Action<GameState> OnStateChanged;
    public event Action<int>       OnScoreChanged;
    public event Action<float>     OnTimeChanged;

    // ── Public Read-Only State ─────────────────────────────────────────────
    public GameState CurrentState  { get; private set; }
    public int       Score         { get; private set; }
    public int       EnemiesKilled { get; private set; }
    public float     TimeRemaining { get; private set; }

    // ── Private ────────────────────────────────────────────────────────────
    private bool timerRunning;

    // ══════════════════════════════════════════════════════════════════════
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── Public API ─────────────────────────────────────────────────────────

    /// <summary>Call when the player taps to place the game world.</summary>
    public void StartGame()
    {
        Score         = 0;
        EnemiesKilled = 0;
        TimeRemaining = gameDuration;
        timerRunning  = true;
        SetState(GameState.Playing);
        StartCoroutine(Countdown());
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void RegisterEnemyKill() => EnemiesKilled++;

    public void EndGame()
    {
        timerRunning = false;
        LeaderboardManager.Instance.SaveSession(Score, EnemiesKilled, gameDuration - TimeRemaining);
        SetState(GameState.GameOver);
    }

    public void ReturnToMenu()
    {
        timerRunning = false;
        SetState(GameState.Start);
    }

    // ── Private ────────────────────────────────────────────────────────────

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }

    private IEnumerator Countdown()
    {
        while (timerRunning && TimeRemaining > 0f)
        {
            yield return new WaitForSeconds(1f);
            TimeRemaining -= 1f;
            OnTimeChanged?.Invoke(TimeRemaining);

            if (TimeRemaining <= 0f)
                EndGame();
        }
    }
}
