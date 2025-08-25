using UnityEngine;

public class SimpleUI : MonoBehaviour
{
    void OnGUI()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        PlayerController player = FindObjectOfType<PlayerController>();
        Weapon weapon = FindObjectOfType<Weapon>();
        ZombieSpawner zombieSpawner = FindObjectOfType<ZombieSpawner>();
        
        int zombieCount = CountActiveZombies();
        
        if (gameManager != null)
        {
            GUI.Box(new Rect(10, 10, 200, 100), $"Wave: {gameManager.currentWave}\nScore: {gameManager.score}\nZombies: {zombieCount}");
        }
        
        if (player != null)
        {
            GUI.Box(new Rect(10, 120, 200, 50), $"Health: {player.currentHealth}/{player.maxHealth}");
        }
        
        if (weapon != null)
        {
            GUI.Box(new Rect(10, 180, 200, 50), "Ammo: Unlimited");
        }
        
        if (GUI.Button(new Rect(10, 250, 100, 30), "Restart"))
        {
            if (gameManager != null)
            {
                gameManager.RestartGame();
            }
        }
    }
    
    int CountActiveZombies()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Zombie");
        return zombies.Length;
    }
}