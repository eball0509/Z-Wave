using TMPro;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    public static Scoreboard Instance { get; private set; } // Singleton instance

    public GameObject scoreboardUI; // Assign the parent UI GameObject in the Inspector
    public TMP_Text scoreText;
    public TMP_Text killsText;

    private int currentScore = 0;
    private int totalKills = 0;
    private bool isVisible = false;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            // Optional: DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // Ensure UI elements are assigned
        if (scoreboardUI == null)
        {
            Debug.LogError("Scoreboard UI Group GameObject not assigned in the Inspector!");
        }
        if (scoreText == null)
        {
            Debug.LogError("Score Text (TMP) not assigned in the Inspector!");
        }
        if (killsText == null)
        {
            Debug.LogError("Kills Text (TMP) not assigned in the Inspector!");
        }

        // Initially hide the scoreboard UI group
        if (scoreboardUI != null)
        {
            scoreboardUI.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            isVisible = !isVisible;
            if (scoreboardUI != null)
            {
                scoreboardUI.SetActive(isVisible);
            }
        }
    }

    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();
    }

    public void IncrementKills()
    {
        totalKills++;
        UpdateKillsUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }

    private void UpdateKillsUI()
    {
        if (killsText != null)
        {
            killsText.text = "Kills: " + totalKills.ToString();
        }
    }
}
