using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class LeaderboardEntry : System.IComparable<LeaderboardEntry>
{
    public string playerName;
    public int score;
    public float time;
    
    public LeaderboardEntry(string name, int score, float time)
    {
        playerName = name;
        this.score = score;
        this.time = time;
    }

    public int CompareTo(LeaderboardEntry other)
    {
        if (other.score != score)
            return other.score.CompareTo(score); 
        return time.CompareTo(other.time);     
    }
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager instance;

    private GameObject leaderboardPanel;
    private TMP_Text leaderboardText;
    private GameObject closeButton;

    private List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    private const int maxEntries = 10;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadLeaderboard();
    }


    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {

        leaderboardPanel = GameObject.Find("LeaderboardPanel");
        leaderboardText = GameObject.Find("LeaderboardTitle")?.GetComponent<TMP_Text>();
        closeButton = GameObject.Find("CLOSE Button");

        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false); 
    }


    public void AddScore(string playerName, int score, float time)
    {
        entries.Add(new LeaderboardEntry(playerName, score, time));
        entries.Sort();

        if (entries.Count > maxEntries)
            entries.RemoveAt(entries.Count - 1);

        SaveLeaderboard();
    }

    public void ShowLeaderboard()
    {
        if (leaderboardPanel == null)
        {
            Debug.LogError("LeaderboardPanel NOT FOUND in this scene!");
            return;
        }

        leaderboardPanel.SetActive(true);
        UpdateLeaderboardDisplay();
    }

    public void HideLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);
    }

    void UpdateLeaderboardDisplay()
    {
        if (leaderboardText == null) return;

        string display = "══════════════════════════════\n";
        display += "           LEADERBOARD\n";
        display += "══════════════════════════════\n\n";

        if (entries.Count == 0)
        {
            display += "        No scores yet!\n";
            display += "     Be the first to play!";
        }
        else
        {
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string prefix = (i == 0) ? "[1st] " :
                                (i == 1) ? "[2nd] " :
                                (i == 2) ? "[3rd] " :
                                $"[{i + 1}] ";

                display += $"{prefix}{e.playerName}\n";
                display += $"    Score: {e.score} | Time: {e.time:F2}s\n\n";
            }
        }

        leaderboardText.text = display;
    }

    void SaveLeaderboard()
    {
        PlayerPrefs.SetInt("LeaderboardCount", entries.Count);

        for (int i = 0; i < entries.Count; i++)
        {
            PlayerPrefs.SetString($"LB_Name_{i}", entries[i].playerName);
            PlayerPrefs.SetInt($"LB_Score_{i}", entries[i].score);
            PlayerPrefs.SetFloat($"LB_Time_{i}", entries[i].time);
        }

        PlayerPrefs.Save();
    }

    void LoadLeaderboard()
    {
        int count = PlayerPrefs.GetInt("LeaderboardCount", 0);
        entries.Clear();

        for (int i = 0; i < count; i++)
        {
            string name = PlayerPrefs.GetString($"LB_Name_{i}", "Player");
            int score = PlayerPrefs.GetInt($"LB_Score_{i}", 0);
            float time = PlayerPrefs.GetFloat($"LB_Time_{i}", 0f);

            entries.Add(new LeaderboardEntry(name, score, time));
        }
    }

    public void ClearLeaderboard()
    {
        entries.Clear();
        PlayerPrefs.DeleteAll();
    }
}
