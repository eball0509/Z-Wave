using UnityEngine;

public class Damageable : MonoBehaviour
{
    public int health;

    private WaveManager waveManager;
    void Awake() // Or Start()
    {
        Debug.Log(gameObject.name + " Damageable Awake.  Initial health: " + health);
        // Find and store the WaveManager reference only once
        GameObject waveManagerObject = GameObject.FindGameObjectWithTag("GameManager"); // Find by tag
        if (waveManagerObject != null)
        {
            waveManager = waveManagerObject.GetComponent<WaveManager>();
            if (waveManager == null)
                Debug.LogError("Tagged GameObject GameManager does not have WaveManager Component");
        }
        else
        {
            Debug.LogError("WaveManager not found in the scene!  Make sure there is one and it is tagged with GameManager."); // Improved error
        }
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(gameObject.name + " took " + damage + " damage. Health: " + health);
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " Damageable Die() called."); // ADD THIS LINE
                                                                  
        if (waveManager != null)
        {
            waveManager.EnemyDefeated(gameObject);
        }
        else
        {
            Debug.LogError("WaveManager not found!  Can't call EnemyDefeated.");
        }
        Destroy(gameObject);
    }
}
