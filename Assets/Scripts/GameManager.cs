using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public ZombieSpawner zombieSpawner;
    public PlayerController player;
    
    [Header("Game Stats")]
    public int score = 0;
    public int zombiesKilled = 0;
    public int currentWave = 1;
    
    [Header("UI")]
    public SimpleUI simpleUI;
    
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (zombieSpawner == null)
        {
            zombieSpawner = FindObjectOfType<ZombieSpawner>();
        }
        
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
        }
        
        if (simpleUI == null)
        {
            simpleUI = FindObjectOfType<SimpleUI>();
        }
        
        StartGame();
    }
    
    public void StartGame()
    {
        Debug.Log("Game Started! Zombies will begin spawning...");
        
        if (zombieSpawner != null)
        {
            zombieSpawner.SetSpawningActive(true);
        }
    }
    
    public void OnZombieKilled(int points = 10)
    {
        zombiesKilled++;
        score += points * currentWave;
        
        Debug.Log($"Zombie killed! Score: {score}");
        
        // Increase difficulty every 10 kills
        if (zombiesKilled % 10 == 0)
        {
            currentWave++;
            if (zombieSpawner != null)
            {
                zombieSpawner.IncreaseDifficulty();
            }
            Debug.Log($"Wave {currentWave} starting!");
        }
    }
    
    public void OnPlayerDeath()
    {
        Debug.Log($"Game Over! Final Score: {score}");
        if (zombieSpawner != null)
        {
            zombieSpawner.SetSpawningActive(false);
        }
    }
    
    public void RestartGame()
    {
        score = 0;
        zombiesKilled = 0;
        currentWave = 1;
        
        if (zombieSpawner != null)
        {
            zombieSpawner.SetSpawningActive(true);
        }
        
        if (player != null)
        {
            player.RestoreHealth(player.maxHealth);
            player.gameObject.SetActive(true);
        }
    }
}