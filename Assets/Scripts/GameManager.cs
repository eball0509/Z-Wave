using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public WaveManager waveManager;
    public GameObject playerGameObject;
    public TMP_Text healthTextUI;
    public TMP_Text roundTextUI;

    private Damageable playerDamageable;
    private bool gameLost = false;
    private bool gameWon = false;
    private int currentRound = 0;

    void Start()
    {
        // Get a reference to the Player's Damageable component
        CachePlayerDamageable();

        // Subscribe to events from WaveManager and leave a LIKE, FUCK IT IN THE ASS
        if (waveManager != null)
        {
            waveManager.onAllWavesCompleted += HandleWinCondition;
            waveManager.onEnemyDefeated += HandleEnemyDefeatedForScore;
            waveManager.onWaveStarted += HandleWaveStarted;
        }
        else
        {
            Debug.LogError("WaveManager not assigned to GameManager!");
        }

        // Ensure UI elements are assigned
        if (healthTextUI == null)
        {
            Debug.LogError("Health Text UI (TMP) not assigned in the Inspector!");
        }

        if (roundTextUI == null)
        {
            Debug.LogError("Round Text UI (TMP) not assigned in the Inspector!");
        }

        UpdateHealthUI();
        UpdateRoundUI();
    }

    void Update()
    {
        CheckLoseCondition();
        UpdateHealthUI();
    }

    // Helper method to cache the Damageable component
    void CachePlayerDamageable()
    {
        if (playerGameObject != null)
        {
            playerDamageable = playerGameObject.GetComponent<Damageable>();
            if (playerDamageable == null)
            {
                Debug.LogError("Player GameObject is missing Damageable component!");
            }
        }
        else
        {
            playerDamageable = null;
        }
    }

    void HandleWaveStarted()
    {
        if (waveManager != null)
        {
            currentRound = waveManager.CurrentWaveIndex + 1;
            UpdateRoundUI();
        }
    }

    void HandleWinCondition()
    {
        if (!gameWon)
        {
            Debug.Log("All waves completed! You Win (from GameManager)!");
            gameWon = true;
            SceneManager.LoadScene("Win");

        }
    }

    void CheckLoseCondition()
    {
        if (playerDamageable.health <= 0)
        {
            Debug.Log("Game Over! You Lost (from GameManager)!");
            gameLost = true;
            SceneManager.LoadScene("Lose");
           
            playerGameObject = null;
            playerDamageable = null;
        }
    }

    public void HandleEnemyDefeatedForScore(GameObject enemy)
    {
        if (Scoreboard.Instance != null)
        {
            Scoreboard.Instance.AddScore(10);
            Scoreboard.Instance.IncrementKills();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthTextUI != null && playerGameObject != null && playerDamageable != null)
        {
            healthTextUI.text = "Health: " + playerDamageable.health.ToString();
        }
        else if (healthTextUI != null && playerGameObject == null)
        {
            healthTextUI.text = "Health: DEAD"; 
        }
        else if (healthTextUI == null)
        {
            Debug.LogError("Health Text UI (TMP) not assigned in the Inspector!");
        }
        else if (playerGameObject == null)
        {
            Debug.LogWarning("Player GameObject is null, cannot update health UI.");
            healthTextUI.text = "Health: N/A";
        }
    }

    private void UpdateRoundUI()
    {
        if (roundTextUI != null)
        {
            roundTextUI.text = "Round: " + currentRound.ToString();
        }
        else
        {
            Debug.LogError("Round Text UI (TMP) not assigned in the Inspector!");
        }
    }
}
