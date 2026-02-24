using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class SessionData
{
    public int   score;
    public int   enemiesKilled;
    public float timeSurvived;
    public string date;
}

[Serializable]
class LeaderboardWrapper
{
    public List<SessionData> sessions = new List<SessionData>();
}

/// <summary>
/// Persists top-5 session scores using PlayerPrefs + JSON.
/// Pattern: Singleton
/// </summary>
public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    private const string PrefsKey  = "ARShooter_Leaderboard";
    private const int    MaxEntries = 5;

    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── Public API ─────────────────────────────────────────────────────────

    public void SaveSession(int score, int enemies, float timeSurvived)
    {
        var sessions = GetAll();
        sessions.Add(new SessionData
        {
            score         = score,
            enemiesKilled = enemies,
            timeSurvived  = timeSurvived,
            date          = DateTime.Now.ToString("MM/dd HH:mm")
        });

        // Keep only the top MaxEntries by score
        sessions = sessions
            .OrderByDescending(s => s.score)
            .Take(MaxEntries)
            .ToList();

        var wrapper = new LeaderboardWrapper { sessions = sessions };
        PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(wrapper));
        PlayerPrefs.Save();
    }

    public List<SessionData> GetAll()
    {
        string json = PlayerPrefs.GetString(PrefsKey, "");
        if (string.IsNullOrEmpty(json)) return new List<SessionData>();
        return JsonUtility.FromJson<LeaderboardWrapper>(json).sessions;
    }

    public void ClearAll()
    {
        PlayerPrefs.DeleteKey(PrefsKey);
        PlayerPrefs.Save();
    }
}
