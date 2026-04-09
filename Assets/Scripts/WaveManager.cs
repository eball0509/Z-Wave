using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct EnemyWaveDefinition
{
    public GameObject enemyPrefab;
    public int count;
    public float spawnDelay;
    public float speed;
}

public class WaveManager : MonoBehaviour
{
    [Header("Wave Definitions")]
    public List<WaveData> waves;
    public Transform[] spawnPoints;
    public float timeBetweenWaves = 3f;

    [Header("Enemy Attack Settings")]
    public float enemyAttackDelay = 1f;
    public int enemyDamageAmount = 10;

    private int currentWaveIndex = 0;
    private int enemiesRemainingInWave;
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private Dictionary<GameObject, float> lastAttackTime = new Dictionary<GameObject, float>();

    public bool waveActive { get; private set; } = false;

    public event Action onWaveStarted;
    public event Action onWaveEnded;
    public event Action onAllWavesCompleted;
    public event Action<GameObject> onEnemyDefeated;

    // Public getter property for currentWaveIndex
    public int CurrentWaveIndex
    {
        get { return currentWaveIndex; }
    }

    [Header("Player Settings")]
    public GameObject playerGameObject;
    private Transform playerTransform;

    private void Start()
    {
        if (waves != null && waves.Count > 0 && spawnPoints != null && spawnPoints.Length > 0)
        {
            StartNextWave();
        }
        else
        {
            Debug.LogError("No waves or spawn points defined in the WaveManager!");
        }

        if (playerGameObject == null)
        {
            Debug.LogError("Player GameObject not assigned in the Inspector!");
        }
        else
        {
            playerTransform = playerGameObject.transform;
        }
    }

    private void Update()
    {
        HandleEnemyMovement();
        if (waveActive && spawnedEnemies.Count == 0 && enemiesRemainingInWave <= 0)
        {
            EndCurrentWave();
        }
    }

    private void StartNextWave()
    {
        if (waves != null && currentWaveIndex < waves.Count)
        {
            waveActive = true;
            enemiesRemainingInWave = 0;
            spawnedEnemies.Clear();
            lastAttackTime.Clear();
            onWaveStarted?.Invoke();

            WaveData currentWaveData = waves[currentWaveIndex];
            StartCoroutine(SpawnWave(currentWaveData.enemiesInWave));
        }
        else if (waves == null)
        {
            Debug.LogError("The 'waves' list is null. Please initialize it in the Inspector.");
            onAllWavesCompleted?.Invoke();
        }
        else
        {
            onAllWavesCompleted?.Invoke();
            Debug.Log("All waves completed!");
        }
    }

    private IEnumerator SpawnWave(List<EnemyWaveDefinition> waveData)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Spawn Points array is not assigned in the Inspector!");
            yield break;
        }

        List<Coroutine> spawningRoutines = new List<Coroutine>();

        foreach (EnemyWaveDefinition spawnInfo in waveData)
        {
            spawningRoutines.Add(StartCoroutine(SpawnEnemyType(spawnInfo)));
        }

        foreach (Coroutine routine in spawningRoutines)
        {
            yield return routine;
        }

        yield return new WaitForSeconds(0.2f);
    }

    private IEnumerator SpawnEnemyType(EnemyWaveDefinition spawnInfo)
    {
        for (int i = 0; i < spawnInfo.count; i++)
        {
            Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
            GameObject spawnedEnemy = Instantiate(spawnInfo.enemyPrefab, spawnPoint.position, Quaternion.identity);
            spawnedEnemies.Add(spawnedEnemy);
            enemiesRemainingInWave++;

            // Initialize lastAttackTime using the prefab as the key
            if (!lastAttackTime.ContainsKey(spawnInfo.enemyPrefab))
            {
                lastAttackTime.Add(spawnInfo.enemyPrefab, 0f);
            }

            // Add EnemyIdentifier component to the spawned enemy
            EnemyIdentifier identifier = spawnedEnemy.AddComponent<EnemyIdentifier>();
            identifier.enemyPrefab = spawnInfo.enemyPrefab;

            yield return new WaitForSeconds(spawnInfo.spawnDelay);
        }
    }

    private void EndCurrentWave()
    {
        waveActive = false;
        onWaveEnded?.Invoke();

        // Check if there are any enemies remaining before starting the delay
        if (spawnedEnemies.Count > 0)
        {
            Debug.LogWarning("Wave ended, but enemies are still alive. The next wave will not start until all enemies are defeated.");
            return; // Don't start the delay if enemies are still present
        }

        currentWaveIndex++;

        if (currentWaveIndex < waves.Count)
        {
            StartCoroutine(WaitForNextWave(timeBetweenWaves));
        }
        else
        {
            onAllWavesCompleted?.Invoke();
            Debug.Log("All waves completed!");
        }
    }

    private IEnumerator WaitForNextWave(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartNextWave();
    }

    private void HandleEnemyMovement()
    {
        if (playerTransform == null) return;

        for (int i = 0; i < spawnedEnemies.Count; i++)
        {
            GameObject enemy = spawnedEnemies[i];
            if (enemy == null) continue;

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.MoveToPlayer(playerTransform);
            }

            EnemyIdentifier identifier = enemy.GetComponent<EnemyIdentifier>();
            if (identifier != null)
            {
                if (Vector3.Distance(enemy.transform.position, playerTransform.position) < 1f)
                {
                    Damageable playerDamageable = playerGameObject.GetComponent<Damageable>();
                    if (playerDamageable != null)
                    {
                        if (Time.time - lastAttackTime[identifier.enemyPrefab] >= enemyAttackDelay)
                        {
                            playerDamageable.TakeDamage(enemyDamageAmount);
                            lastAttackTime[identifier.enemyPrefab] = Time.time;
                        }
                    }
                    else
                    {
                        Debug.LogError("Player is missing Damageable component!");
                    }
                    break; // Process one enemy at a time for attack
                }
            }
            else
            {
                Debug.LogError("Enemy is missing EnemyIdentifier component!");
            }
        }
    }

    public void EnemyDefeated(GameObject enemy)
    {
        if (spawnedEnemies.Contains(enemy))
        {
            spawnedEnemies.Remove(enemy);
            if (enemy.GetComponent<EnemyIdentifier>() != null)
            {
                GameObject prefabKey = enemy.GetComponent<EnemyIdentifier>().enemyPrefab;
                // We don't necessarily need to remove from lastAttackTime here
                // as the prefab will persist across waves.
            }
            onEnemyDefeated?.Invoke(enemy);
        }
        enemiesRemainingInWave--;
    }
}

