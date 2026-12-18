using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public RockSpawner rockThrow;
    public GameObject gameOverPanel;
    public GameObject leaderboardButton; 
    public TMP_Text scoreText;
    public TMP_Text timeText;

    int bottlesBroken = 0;
    int totalBottles = 14;

    float timer = 0f;
    bool gameRunning = true;

    void Awake()
    {
        instance = this;
        gameOverPanel.SetActive(false);

        
    }

    void Update()
    {
        if (gameRunning)
        {
            timer += Time.deltaTime;
        }
    }

    public void BottleBroken()
    {
        bottlesBroken++;
    }

    public void GameOver()
    {
        if (!gameRunning) return; 
        
        gameRunning = false;
        
    
        rockThrow.canThrow = false;

        gameOverPanel.SetActive(true);
        scoreText.text = "Score: " + bottlesBroken + " / " + (totalBottles-3);
        timeText.text = "Time: " + timer.ToString("F2") + "s";
        
        

        string playerName = StartScreenManager.playerName;
     
        LeaderboardManager.instance.AddScore(playerName, bottlesBroken, timer);
    }

    public void RestartGame()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    public void QuitGame()
    {
        
        Application.Quit();

    }
}