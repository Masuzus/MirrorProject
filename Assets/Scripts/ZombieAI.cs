using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    [Header("Zombie Stats")]
    public int maxHealth = 50;
    public int currentHealth;
    public float moveSpeed = 3f;
    public int damage = 10;
    public float attackRange = 2f;
    public float attackRate = 1f;
    public float turnSpeed = 2f;
    
    private Transform player;
    private float nextAttackTime = 0f;
    private bool isDead;
    
    void Start()
    {
        currentHealth = maxHealth;
        
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    
    void Update()
    {
        if (isDead) return;
        
        if (player != null)
        {
            MoveTowardsPlayer();
            
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackRate;
            }
        }
    }
    
    void MoveTowardsPlayer()
    {
        if (player != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0; // Keep movement horizontal
            transform.position += direction * moveSpeed * Time.deltaTime;
            
            // Rotate towards player with smooth turning
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }
    }
    
    void AttackPlayer()
    {
        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.TakeDamage(damage);
            }
        }
    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isDead = true;
        
        GetComponent<Collider>().enabled = false;
        
        // Notify GameManager
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.OnZombieKilled();
        }
        
        ZombieSpawner spawner = FindObjectOfType<ZombieSpawner>();
        if (spawner != null)
        {
            spawner.OnZombieDied(gameObject);
        }
        
        Debug.Log("Zombie died!");
        Destroy(gameObject, 3f);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}