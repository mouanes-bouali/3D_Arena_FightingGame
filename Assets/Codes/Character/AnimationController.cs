using UnityEngine;
using System;

// =====================================================================
// ABSTRACT BASE — shared by every character's animation controller
// Only touches Animator, only reacts to its OWN events via owner check
// =====================================================================
[RequireComponent(typeof(Animator))]
public abstract class AnimationController : MonoBehaviour
{
    protected Animator animator;
    protected bool cancelWindowOpen = false;
    

    // =====================================================================
    // INSTANCE EVENTS — belong to THIS character only
    // CombatSystem subscribes to these on the same GameObject
    // No crosstalk possible — each character has their own copy
    // =====================================================================
    public event Action OnHitboxActivate;
    public event Action OnHitboxDeactivate;
    public event Action OnAttackActiveFrame;
    public event Action OnAttackRecoveryStart;
    public event Action OnFootstep;
    public event Action OnSpecialMoveStart;

    // =====================================================================
    // INIT
    // =====================================================================
    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public virtual void OnEnable()
    {
        SubscribeToEvents();
    }

    public  virtual void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    protected virtual void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    // =====================================================================
    // ABSTRACT — each character defines which events they care about
    // =====================================================================
    public abstract void SubscribeToEvents();
    public abstract void UnsubscribeFromEvents();

    // =====================================================================
    // IAnimatable — clean API, same for every character
    // =====================================================================
    public void PlayAnimation(string triggerName) => animator.SetTrigger(triggerName);
    
    public void SetAnimFloat(string param, float value, float damp = 0.1f) 
        => animator.SetFloat(param, value, damp, Time.deltaTime);
    
    public void SetAnimBool(string param, bool value) => animator.SetBool(param, value);
    
    public void SetAnimInt(string param, int value) => animator.SetInteger(param, value);
    
    public void ApplyOverride(AnimatorOverrideController ovr)
    {
        if (ovr == null) return;
        ovr.runtimeAnimatorController = animator.runtimeAnimatorController;
        animator.runtimeAnimatorController = ovr;
    }

    // =====================================================================
    // UNITY ANIMATION EVENTS — called by Unity from animation clips
    // These fire the INSTANCE events above, not static ones
    // So only THIS character's CombatSystem reacts
    //
    // To set up: select clip in Animator → add Event at the frame → 
    // set Function name to match below
    // =====================================================================
    public void AE_HitboxOn() => OnHitboxActivate?.Invoke();
    public void AE_HitboxOff() => OnHitboxDeactivate?.Invoke();
    public void AE_AttackActiveFrame() => OnAttackActiveFrame?.Invoke();
    public void AE_AttackRecoveryStart() => OnAttackRecoveryStart?.Invoke();
    public void AE_Footstep() => OnFootstep?.Invoke();
    public void AE_SpecialMoveStart() => OnSpecialMoveStart?.Invoke();

    // =====================================================================
    // COMMON EVENT HANDLERS — these can be overridden by derived classes
    // =====================================================================
    
    // Cancel Window Handlers
    protected virtual void OnCancelOff(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetBool("canCancel", false);
    }

    protected virtual void OnCancelOn(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetBool("canCancel", true);
    }

    // Movement Handlers
    protected virtual void HandleJump(GameObject owner)
    {
        
        Debug.Log("Received Jump event from " + owner.name);
        Debug.Log("This GameObject is " + gameObject.name);
        if (owner != gameObject) return;
        animator.SetTrigger("Jump");
    }

    protected virtual void HandleDash(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetTrigger("Dash");
    }

    protected virtual void HandleGrounded(GameObject owner, bool grounded)
    {
        if (owner != gameObject) return;
        animator.SetBool("isGrounded", grounded);
    }

    protected virtual void HandleMoveBlend(GameObject owner, float magnitude)
    {
        if (owner != gameObject) return;
        animator.SetFloat("InputMagnitude", magnitude, 0.1f, Time.deltaTime);
    }

    protected virtual void HandleStrafeBlend(GameObject owner, float dir)
    {
        if (owner != gameObject) return;
        animator.SetFloat("StrafeDirection", dir);
    }

    protected virtual void HandleMoveStopped(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetFloat("InputMagnitude", 0f, 0.1f, Time.deltaTime);
    }

    // Combat Handlers
    protected virtual void HandleAttack(GameObject owner, string attackName, AttackDirection direction)
    {
        if (owner != gameObject) return;
        
        switch (attackName)
        {
            case "LightAttack1":
                animator.SetTrigger("LightAttack1");
                break;
            case "LightAttack2":
                animator.SetTrigger("LightAttack2");
                break;
            case "LightAttack3":
                animator.SetTrigger("LightAttack3");
                break;
            default:
                Debug.LogWarning("Unknown attack: " + attackName);
                break;
        }
    }

    protected virtual void HandleDefend(GameObject owner, bool isBlocking)
    {
        if (owner != gameObject) return;
        animator.SetBool("Block", isBlocking);
    }

    protected virtual void HandleDefendEffect(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetTrigger("BlockedAttack");
    }

    protected virtual void HandleHit(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetTrigger("Hit");
    }

    // Camera/Lock-on Handlers
    protected virtual void HandleLockonON(GameObject owner, bool lockOn)
    {
        // Debug.Log("HandleLockonON received: " + lockOn + " owner: " + owner.name); // REMOVED: Causes GC alloc
        if (owner != gameObject) return;
        animator.SetBool("LockOn", lockOn);
    }

    // Energy/Charging Handlers
    protected virtual void HandleChargingEnergy(GameObject owner, bool isCharging)
    {
        if (owner != gameObject) return;
        animator.SetBool("Chargin", isCharging);
    }

    // Posture Handlers
    protected virtual void HandlePostureBroken(CharacterBase characterBase, GameObject owner)
    {
        if (owner != gameObject) return;
        Debug.Log("posture animations");
        animator.SetTrigger("Broken");
    }

    protected virtual void HandleRecoverPostureBroken(GameObject owner)
    {
        if (owner != gameObject) return;
        animator.SetTrigger("Recover");
        
    }

    // Death Handler
    protected virtual void HandleCharacterDied(CharacterBase characterBase, GameObject owner)
    {
        if (owner != gameObject) return;
        this.enabled=false;
        animator.SetTrigger("Death");
        
    }

    // =====================================================================
    // ANIMATION EVENT METHODS — can be overridden by derived classes
    // =====================================================================
    public virtual void AE_ShadowStepFlash()
    {
        // Override in derived classes for character-specific effects
    }
}