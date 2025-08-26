using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    
    [Header("Key Bindings")]
    public KeyCode moveUpKey = KeyCode.W;
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveDownKey = KeyCode.S;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode shootKey = KeyCode.Space;
    
    [Header("Combat")]
    public int maxHealth = 100;
    public int currentHealth;
    
    private Rigidbody rb;
    private Camera playerCamera;
    private Vector3 movement;
    private Animator animator;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.freezeRotation = true;
        currentHealth = maxHealth;
        
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            playerCamera = FindObjectOfType<Camera>();
        }
        
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }
    
    void Update()
    {
        HandleMovementAndRotation();
        HandleShooting();
    }
    
    void HandleShooting()
    {
        if (Input.GetKeyDown(shootKey))
        {
            if (animator != null)
            {
                animator.SetBool("isShooting", true);
            }
        }
        else if (Input.GetKeyUp(shootKey))
        {
            if (animator != null)
            {
                animator.SetBool("isShooting", false);
            }
        }
    }
    
    void HandleMovementAndRotation()
    {
        Vector3 moveDirection = Vector3.zero;
        bool isMoving = false;
        
        if (Input.GetKey(moveUpKey))
        {
            moveDirection += Vector3.forward;
            isMoving = true;
        }
        if (Input.GetKey(moveDownKey))
        {
            moveDirection += Vector3.back;
            isMoving = true;
        }
        if (Input.GetKey(moveLeftKey))
        {
            moveDirection += Vector3.left;
            isMoving = true;
        }
        if (Input.GetKey(moveRightKey))
        {
            moveDirection += Vector3.right;
            isMoving = true;
        }
        
        if (isMoving)
        {
            moveDirection.Normalize();
            
            transform.rotation = Quaternion.LookRotation(moveDirection);
            
            float currentSpeed = moveSpeed;
            if (Input.GetKey(shootKey))
            {
                currentSpeed *= 0.5f;
            }
            
            rb.velocity = new Vector3(moveDirection.x * currentSpeed, rb.velocity.y, moveDirection.z * currentSpeed);
            
            if (animator != null)
            {
                animator.SetBool("isRuning", true);
            }
        }
        else
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
            if (animator != null)
            {
                animator.SetBool("isRuning", false);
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
        Debug.Log("Player died!");
        gameObject.SetActive(false);
    }
    
    public void RestoreHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
    }
}