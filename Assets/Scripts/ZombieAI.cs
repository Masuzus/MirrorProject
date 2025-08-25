using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    [Header("Zombie Stats")]
    public int maxHealth = 50;
    public int currentHealth;
    public float moveSpeed = 3f;
    public int damage = 10;
    public float attackRange = 2f;
    public float attackRate = 1f;
    
    [Header("AI Settings")]
    public float detectionRange = 15f;
    public float wanderRadius = 10f;
    
    private NavMeshAgent agent;
    private Transform player;
    private float nextAttackTime = 0f;
    private bool isDead = false;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }
        
        agent.speed = moveSpeed;
        agent.stoppingDistance = attackRange - 0.5f;
        
        currentHealth = maxHealth;
        
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        if (player == null)
        {
            Debug.LogWarning("Player not found! Zombie will wander.");
            Wander();
        }
    }
    
    void Update()
    {
        if (isDead) return;
        
        if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            
            if (distanceToPlayer <= detectionRange)
            {
                ChasePlayer();
                
                if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
                {
                    AttackPlayer();
                    nextAttackTime = Time.time + attackRate;
                }
            }
            else
            {
                Wander();
            }
        }
        else
        {
            Wander();
        }
    }
    
    void ChasePlayer()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
    
    void Wander()
    {
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
            randomDirection += transform.position;
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1);
            agent.SetDestination(hit.position);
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
        agent.enabled = false;
        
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}