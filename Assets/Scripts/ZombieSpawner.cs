using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public GameObject zombiePrefab;
    public Transform player;
    public float spawnRadius = 15f;
    public float minSpawnDistance = 8f;
    public float spawnRate = 2f;
    public int maxZombies = 20;
    public bool continuousSpawning = true;
    
    [Header("Difficulty Scaling")]
    public float spawnRateIncrease = 0.1f;
    public float minSpawnRate = 0.5f;
    public int zombiesPerWave = 5;
    public float waveInterval = 30f;
    
    private List<GameObject> activeZombies = new List<GameObject>();
    private float nextSpawnTime = 0f;
    private float nextWaveTime = 0f;
    private int currentWave = 1;
    private int zombiesSpawnedThisWave = 0;
    
    void Start()
    {
        nextSpawnTime = Time.time + 3f; // Initial delay
        nextWaveTime = Time.time + waveInterval;
    }
    
    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
        
        if (continuousSpawning)
        {
            HandleContinuousSpawning();
        }
        else
        {
            HandleWaveSpawning();
        }
    }
    
    void HandleContinuousSpawning()
    {
        if (Time.time >= nextSpawnTime && activeZombies.Count < maxZombies)
        {
            SpawnZombie();
            nextSpawnTime = Time.time + spawnRate;
        }
        
        // Increase difficulty over time
        spawnRate = Mathf.Max(minSpawnRate, spawnRate - (spawnRateIncrease * Time.deltaTime / 60f));
    }
    
    void HandleWaveSpawning()
    {
        if (Time.time >= nextWaveTime)
        {
            StartCoroutine(SpawnWave());
            nextWaveTime = Time.time + waveInterval;
            currentWave++;
        }
    }
    
    IEnumerator SpawnWave()
    {
        int zombiesToSpawn = zombiesPerWave * currentWave;
        
        for (int i = 0; i < zombiesToSpawn; i++)
        {
            if (activeZombies.Count < maxZombies)
            {
                SpawnZombie();
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }
        }
    }
    
    void SpawnZombie()
    {
        if (zombiePrefab != null && player != null)
        {
            Vector3 spawnPos = GetRandomSpawnPosition();
            GameObject zombie = Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
            
            // Enhance zombie stats based on difficulty
            ZombieAI zombieAI = zombie.GetComponent<ZombieAI>();
            if (zombieAI != null)
            {
                zombieAI.maxHealth += (currentWave - 1) * 10;
                zombieAI.currentHealth = zombieAI.maxHealth;
                zombieAI.moveSpeed += (currentWave - 1) * 0.2f;
            }
            
            activeZombies.Add(zombie);
        }
    }
    
    Vector3 GetRandomSpawnPosition()
    {
        Vector3 randomDirection = Random.insideUnitSphere;
        randomDirection.y = 0;
        randomDirection = randomDirection.normalized;
        
        float distance = Random.Range(minSpawnDistance, spawnRadius);
        Vector3 spawnPos = player.position + randomDirection * distance;
        spawnPos.y = 1f; // Ensure zombies spawn at correct height
        
        return new Vector3(spawnPos.x, 1f, spawnPos.z);
    }
    
    public void OnZombieDied(GameObject zombie)
    {
        if (activeZombies.Contains(zombie))
        {
            activeZombies.Remove(zombie);
        }
    }
    
    public void SetSpawningActive(bool active)
    {
        continuousSpawning = active;
    }
    
    public void IncreaseDifficulty()
    {
        currentWave++;
        spawnRate = Mathf.Max(minSpawnRate, spawnRate - spawnRateIncrease);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minSpawnDistance);
    }
}