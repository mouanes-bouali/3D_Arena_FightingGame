using UnityEngine;

/// <summary>
/// Sanzuko - The main playable character
/// Inherits from Entity and implements combat and movement interfaces
/// </summary>
public class SanzukoCharacter : Entity, IMovable, ICombatant, IHealth
{
    [Header("Sanzuko Settings")]
    [SerializeField] private SanzukoStats stats;
    
    // Logic components
    private PlayerMovementLogic movementLogic;
    private PlayerCombatLogic combatLogic;
    
    // State
    private MoveState moveState = MoveState.Idle;
    private combatState currentCombatState = combatState.Idle;
    
    // Combat properties
    private float postureGauge = 0f;
    private float maxPostureGauge = 100f;
    private float spiritGauge = 0f;
    private bool isStunned = false;
    
    // Properties for interfaces
    public MoveState MoveState => moveState;
    public combatState CurrentCombatState => currentCombatState;
    
    // ICombatant interface implementation
    float ICombatant.PostureGauge => postureGauge;
    float ICombatant.MaxPostureGauge => maxPostureGauge;
    float ICombatant.SpiritGauge => spiritGauge;
    bool ICombatant.IsStunned => isStunned;
    
    // IHealth interface implementation
    float IHealth.CurrentHP => currentHealth;
    float IHealth.MaxHP => maxHealth;
    bool IHealth.IsAlive => isAlive;
    
    protected override void Awake()
    {
        base.Awake();
        InitializeSanzuko();
    }
    
    private void InitializeSanzuko()
    {
        // Initialize movement logic
        movementLogic = new PlayerMovementLogic();
        if (stats != null)
        {
            movementLogic.moveSpeed = stats.moveSpeed;
            movementLogic.runSpeedMultiplier = stats.runSpeedMultiplier;
            movementLogic.dashSpeed = stats.dashSpeed;
            movementLogic.dashDuration = stats.dashDuration;
            movementLogic.dashCooldown = stats.dashCooldown;
            movementLogic.jumpForce = stats.jumpForce;
            movementLogic.fallSpeed = stats.fallSpeed;
            movementLogic.rotationSpeed = stats.rotationSpeed;
        }
        
        // Initialize combat logic (to be implemented)
        // combatLogic = new PlayerCombatLogic();
    }
    
    protected override void HandleUpdate()
    {
        // Update logic components
        if (movementLogic != null)
        {
            movementLogic.Update(Time.deltaTime);
            movementLogic.position = transform.position;
            movementLogic.rotation = transform.rotation;
        }
    }
    
    protected override void HandleFixedUpdate()
    {
        // Physics updates if needed
    }
    
    // IMovable implementation
    public bool TryMove(Vector3 direction, bool isRunning, out Vector3 movementDelta)
    {
        return movementLogic.TryMove(direction, isRunning, out movementDelta);
    }
    
    public bool TryJump()
    {
        return movementLogic.TryJump();
    }
    
    public bool TryDash(Vector3 direction, out Vector3 dashVelocity)
    {
        return movementLogic.TryDash(direction, out dashVelocity);
    }
    
    public void StopMovement()
    {
        movementLogic.StopMovement();
        moveState = MoveState.Idle;
    }
    
    public void ResumeMovement()
    {
        movementLogic.ResumeMovement();
    }
    
    // ICombatant implementation
    public void attack()
    {
        if (combatLogic != null)
        {
            // combatLogic.ExecuteAttack();
            currentCombatState = combatState.Attacking;
        }
    }
    
    public void Dash()
    {
        currentCombatState = combatState.Dashing;
    }
    
    public void dodge()
    {
        currentCombatState = combatState.Dodging;
    }
    
    public void defend()
    {
        currentCombatState = combatState.Defending;
    }
    
    public void Idle()
    {
        currentCombatState = combatState.Idle;
    }
    
    public void stopActions()
    {
        StopMovement();
        currentCombatState = combatState.Idle;
    }
    
    // ICombatant methods
    void ICombatant.ReceivePostureDamage(float amount)
    {
        postureGauge += amount;
        if (postureGauge >= maxPostureGauge)
        {
            postureGauge = maxPostureGauge;
            isStunned = true;
        }
    }
    
    bool ICombatant.TryDeflect()
    {
        // TODO: Implement deflect logic
        return false;
    }
    
    bool ICombatant.TryAttack(AttackType type)
    {
        // TODO: Implement attack logic
        return false;
    }
    
    bool ICombatant.ActivateLimitBreak()
    {
        // TODO: Implement limit break logic
        return false;
    }
    
    // IHealth implementation
    void IHealth.TakeDamage(float damage)
    {
        TakeDamage((int)damage);
    }
    
    void IHealth.Heal(float amount)
    {
        Heal((int)amount);
    }
    
    void IHealth.Die()
    {
        if (!isAlive) return;
        isAlive = false;
        OnDeath();
    }
    
    // Expose movement logic for controller
    public PlayerMovementLogic GetMovementLogic() => movementLogic;
    
    // Expose combat logic for controller
    // public PlayerCombatLogic GetCombatLogic() => combatLogic;
}
