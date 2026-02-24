using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages all UI panels. Subscribes to GameManager events (Observer pattern).
/// Handles: Start menu, HUD, End-game summary, Leaderboard panel.
/// </summary>
public class UIManager : MonoBehaviour
{
    // ── Singleton ──────────────────────────────────────────────────────────
    public static UIManager Instance { get; private set; }

    // ── Panel References ───────────────────────────────────────────────────
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject hudPanel;
    public GameObject endPanel;
    public GameObject leaderboardPanel;

    // ── Start Panel ────────────────────────────────────────────────────────
    [Header("Start Panel")]
    public TMP_Text scanPromptText;        // "Scan floor & tap to place"

    // ── HUD ────────────────────────────────────────────────────────────────
    [Header("HUD")]
    public Slider      healthBar;
    public TMP_Text    scoreText;
    public TMP_Text    timerText;

    // ── End Panel ──────────────────────────────────────────────────────────
    [Header("End Panel")]
    public TMP_Text finalScoreText;
    public TMP_Text enemiesKilledText;
    public TMP_Text timeSurvivedText;

    // ── Leaderboard ────────────────────────────────────────────────────────
    [Header("Leaderboard")]
    public Transform    leaderboardContent;  // parent for rows
    public GameObject   leaderboardRowPrefab; // prefab with 4 TMP_Text fields

    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnEnable()
    {
        GameManager.Instance.OnStateChanged += OnStateChanged;
        GameManager.Instance.OnScoreChanged += UpdateScore;
        GameManager.Instance.OnTimeChanged  += UpdateTimer;
    }

    void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnStateChanged -= OnStateChanged;
        GameManager.Instance.OnScoreChanged -= UpdateScore;
        GameManager.Instance.OnTimeChanged  -= UpdateTimer;
    }

    // ── State Switching ────────────────────────────────────────────────────

    private void OnStateChanged(GameState state)
    {
        startPanel.SetActive(state == GameState.Start);
        hudPanel.SetActive(state == GameState.Playing);
        endPanel.SetActive(state == GameState.GameOver);
        leaderboardPanel.SetActive(false);

        if (state == GameState.GameOver)
            PopulateEndScreen();
    }

    // ── HUD Updates ────────────────────────────────────────────────────────

    public void UpdateHealth(int current, int max)
    {
        if (healthBar != null)
            healthBar.value = (float)current / max;
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    private void UpdateTimer(float time)
    {
        if (timerText != null)
            timerText.text = $"{Mathf.CeilToInt(time)}s";
    }

    // ── End Screen ─────────────────────────────────────────────────────────

    private void PopulateEndScreen()
    {
        if (finalScoreText    != null) finalScoreText.text    = $"Score: {GameManager.Instance.Score}";
        if (enemiesKilledText != null) enemiesKilledText.text = $"Enemies: {GameManager.Instance.EnemiesKilled}";

        float survived = GameManager.Instance.gameDuration - GameManager.Instance.TimeRemaining;
        if (timeSurvivedText != null)  timeSurvivedText.text  = $"Time: {survived:F1}s";

        AudioManager.Instance.Play(AudioManager.Instance.gameOverSound);
    }

    // ── Button Handlers (wire to UI buttons in Inspector) ─────────────────

    public void OnStartButton()
    {
        AudioManager.Instance.PlayButtonClick();
        // ARPlacementManager handles actual game start on tap
        scanPromptText?.gameObject.SetActive(true);
    }

    public void OnRestartButton()
    {
        AudioManager.Instance.PlayButtonClick();
        FindFirstObjectByType<ARPlacementManager>()?.Reset();
        GameManager.Instance.ReturnToMenu();
    }

    public void OnMainMenuButton()
    {
        AudioManager.Instance.PlayButtonClick();
        FindFirstObjectByType<ARPlacementManager>()?.Reset();
        GameManager.Instance.ReturnToMenu();
    }

    public void OnLeaderboardButton()
    {
        AudioManager.Instance.PlayButtonClick();
        leaderboardPanel.SetActive(true);
        PopulateLeaderboard();
    }

    public void OnCloseLeaderboardButton()
    {
        AudioManager.Instance.PlayButtonClick();
        leaderboardPanel.SetActive(false);
    }

    // ── Leaderboard ────────────────────────────────────────────────────────

    private void PopulateLeaderboard()
    {
        // Clear old rows
        foreach (Transform child in leaderboardContent)
            Destroy(child.gameObject);

        var sessions = LeaderboardManager.Instance.GetAll();

        for (int i = 0; i < sessions.Count; i++)
        {
            var row = Instantiate(leaderboardRowPrefab, leaderboardContent);
            var texts = row.GetComponentsInChildren<TMP_Text>();
            // Expects prefab with 4 TMP_Text children: rank, score, enemies, time
            if (texts.Length >= 4)
            {
                texts[0].text = $"#{i + 1}";
                texts[1].text = sessions[i].score.ToString();
                texts[2].text = sessions[i].enemiesKilled.ToString();
                texts[3].text = $"{sessions[i].timeSurvived:F0}s";
            }
        }
    }
}
