using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    public Text scoreText;
    public Text waveText;
    public Text zombiesRemainingText;
    public Text ammoText;
    public Text healthText;
    
    [Header("Player UI")]
    public PlayerController playerController;
    
    [Header("Game Over Screen")]
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Button restartButton;
    
    void Start()
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<PlayerController>();
        }
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
        
        UpdateUI();
        UpdateAmmoText();
    }
    
    void Update()
    {
        UpdateUI();
        UpdateAmmoText();
    }
    
    void UpdateUI()
    {
        if (playerController != null)
        {
            UpdateHealthText(playerController.currentHealth, playerController.maxHealth);
        }
        
    }
    
    public void UpdateScoreText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
    
    public void UpdateWaveText(int wave)
    {
        if (waveText != null)
        {
            waveText.text = "Wave: " + wave.ToString();
        }
    }
    
    public void UpdateZombiesRemainingText(int remaining)
    {
        if (zombiesRemainingText != null)
        {
            zombiesRemainingText.text = "Zombies: " + remaining.ToString();
        }
    }
    
    public void UpdateHealthText(int current, int max)
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + current.ToString() + "/" + max.ToString();
        }
    }
    
    public void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = "Ammo: Unlimited";
        }
    }
    
    public void ShowGameOverScreen(int finalScore)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + finalScore.ToString();
        }
    }
    
    public void HideGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    void OnRestartClicked()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
}