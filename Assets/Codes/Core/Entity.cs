using UnityEngine;

/// <summary>
/// Abstract base class for all game entities (player, enemies, NPCs)
/// Provides core functionality that all entities share
/// </summary>
public abstract class Entity : MonoBehaviour
{
    [Header("Entity Settings")]
    [SerializeField] protected string entityName;
    [SerializeField] protected int maxHealth = 100;
    
    // Core components - can be overridden by subclasses
    protected int currentHealth;
    protected bool isAlive = true;
    protected Animator animator;
    protected CharacterController characterController;
    
    // State flags
    public bool IsAlive => isAlive;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public string EntityName => entityName;
    
    protected virtual void Awake()
    {
        InitializeComponents();
        InitializeStats();
    }
    
    protected virtual void InitializeComponents()
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
    }
    
    protected virtual void InitializeStats()
    {
        currentHealth = maxHealth;
        isAlive = true;
    }
    
    // Abstract methods that must be implemented by subclasses
    protected abstract void HandleUpdate();
    protected abstract void HandleFixedUpdate();
    
    // Common methods for all entities
    public virtual void TakeDamage(int damage)
    {
        if (!isAlive) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        OnDamageTaken(damage);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public virtual void Heal(int amount)
    {
        if (!isAlive) return;
        
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        
        OnHealed(amount);
    }
    
    protected virtual void OnDamageTaken(int damage)
    {
        // Override in subclasses for specific damage reactions
        Debug.Log($"{entityName} took {damage} damage!");
    }
    
    protected virtual void OnHealed(int amount)
    {
        // Override in subclasses for specific heal effects
        Debug.Log($"{entityName} healed {amount} HP!");
    }
    
    protected virtual void Die()
    {
        isAlive = false;
        OnDeath();
    }
    
    protected virtual void OnDeath()
    {
        // Override in subclasses for death behavior
        Debug.Log($"{entityName} has died!");
    }
    
    // Unity lifecycle methods
    protected virtual void Update()
    {
        if (!isAlive) return;
        HandleUpdate();
    }
    
    protected virtual void FixedUpdate()
    {
        if (!isAlive) return;
        HandleFixedUpdate();
    }
}
