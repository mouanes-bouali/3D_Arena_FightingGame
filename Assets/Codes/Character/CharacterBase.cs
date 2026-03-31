using UnityEngine;
using System;
using System.Collections;

/// <summary>
/// Abstract base for every character in the game (players and enemies).
/// Holds shared systems: health, posture, spirit, and combat contracts.
/// Subclasses MUST implement: HandleInput(), ActivateLimitBreakBehaviour()
/// </summary>
public abstract class CharacterBase : MonoBehaviour
{
    // =====================================================================
    // STATIC EVENTS — UI, VFX, SFX, MatchManager listen here (no direct refs)
    // =====================================================================
    public static event Action<CharacterBase, GameObject> OnCharacterDied;
    public static event Action<CharacterBase, GameObject> OnPostureBroken;
    public static event Action<CharacterBase, float> OnHealthChanged;
    public static event Action<CharacterBase, float> OnSpiritChanged;
    public static event Action<CharacterBase, float> OnPostureChanged;
    public static event Action<CharacterBase> OnLimitBreakActivated;
    public static event Action<CharacterBase, AttackType> OnAttackLanded;

    // =====================================================================
    // SERIALIZED STATS — overridden at runtime by CharacterProfile
    // =====================================================================
    protected float maxHP;
    protected float maxPosture;
    protected float postureRecoveryRate;
    protected float deflectWindow;
    public float maxEnergy;

    protected int spiritMaxBars;

    // =====================================================================
    // SPIRIT COSTS — set by CharacterProfile
    // =====================================================================
    protected float chargerate = 1f;
    protected float dashConsume = 1f;
    protected float blockConsume = 0.1f;
    protected float projectileConsume = 0.5f;
    protected float reverseAttackConsume = 0.5f;

    // =====================================================================
    // RUNTIME STATE
    // =====================================================================
    protected float currentHP;
    protected float currentPosture;
    protected float spiritFill;
    protected int currentSpiritBars;

    private float postureRecoveryDelay = 0f;
    private float postureBreakStunTime = 1.8f;
    private float attackStunTime = 0.27f;
    private const float POSTURE_PAUSE_SEC = 1.5f;
    
    // SINGLE SOURCE OF TRUTH for stun/death
    private StunManager stunManager = new StunManager();

    // =====================================================================
    // REFERENCES
    // =====================================================================
    protected AnimationController animController;
    private CombatSystem combatSystem;
    protected IInputHandler inputHandler;
    private ComponentsManager componentsManager;

    // =====================================================================
    // EVENT DELEGATES - stored to allow proper unsubscription
    // =====================================================================
    private Action<GameObject> onHitDelegate;

    // =====================================================================
    // PUBLIC PROPERTIES - Single source of truth
    // =====================================================================
    public float CurrentHP => currentHP;
    public float MaxHP => maxHP;
    public float MaxSpiritBars => spiritMaxBars;
    public bool IsStunned => stunManager.IsStunned;  // SINGLE SOURCE
    public bool IsDead => stunManager.IsDead;        // SINGLE SOURCE
    public float PostureGauge => currentPosture;
    public float MaxPostureGauge => maxPosture;
    public float SpiritGauge => spiritFill;

    // =====================================================================
    // HEALTH METHODS
    // =====================================================================
    public void TakeDamage(float damage)
    {
        if (stunManager.IsDead) return;  // Use stunManager

        currentHP = Mathf.Max(0f, currentHP - damage);
        OnHealthChanged?.Invoke(this, currentHP);
        postureRecoveryDelay = POSTURE_PAUSE_SEC;

        if (currentHP <= 0f) Die();
    }

    public void TakePostureDamage(float amount)
    {
        if (stunManager.IsDead) return;  // Use stunManager
        currentPosture = Mathf.Max(0f, currentPosture + amount);
    }

    public void Heal(float amount)
    {
        if (stunManager.IsDead) return;  // Use stunManager
        currentHP = Mathf.Min(maxHP, currentHP + amount);
        OnHealthChanged?.Invoke(this, currentHP);
    }

    public void Die()
    {
        if (stunManager.IsDead) return;  // Use stunManager
        stunManager.ApplyDeath();
        OnCharacterDied?.Invoke(this, gameObject);
        ActionChecker.DisableAll(gameObject);
    }

    // =====================================================================
    // POSTURE METHODS
    // =====================================================================
    public void ReceivePostureDamage(float amount)
    {
        if (stunManager.IsDead || stunManager.IsStunned) return;  // Use stunManager

        currentPosture += amount;
        postureRecoveryDelay = POSTURE_PAUSE_SEC;
        OnPostureChanged?.Invoke(this, currentPosture);

        if (currentPosture >= maxPosture)
            TriggerPostureBreak();
    }

    private void TriggerPostureBreak()
    {
        // Don't set isStunned here - let StunManager handle it
        currentPosture = maxPosture;
        OnPostureBroken?.Invoke(this, gameObject);
        Invoke(nameof(ResetPosture), 2f);
        stunManager.ApplyPostureStun(postureBreakStunTime);  // This sets IsStunned
    }

    public void ResetPosture()
    {
        currentPosture = 0f;
        // Don't set isStunned here - StunManager manages it
        OnPostureChanged?.Invoke(this, currentPosture);
    }

    // =====================================================================
    // LIMIT BREAK
    // =====================================================================
    public bool ActivateLimitBreak()
    {
        if (stunManager.IsDead || currentSpiritBars < spiritMaxBars) return false;  // Use stunManager

        spiritFill = 0f;
        currentSpiritBars = 0;

        OnLimitBreakActivated?.Invoke(this);
        ActivateLimitBreakBehaviour();
        return true;
    }

    // =====================================================================
    // SPIRIT METHODS
    // =====================================================================
    public void AddSpirit(float amount)
    {    if(spiritFill==maxEnergy) return;
        if (stunManager.IsDead) return;  // Use stunManager
        spiritFill = Mathf.Min(spiritMaxBars, spiritFill + amount);
        currentSpiritBars = Mathf.FloorToInt(spiritFill);
        OnSpiritChanged?.Invoke(this, spiritFill);
    }

    public void ConsumeSpirit(GameObject owner, float amount)
    {   if(owner != gameObject) return;
        spiritFill = Mathf.Max(0f, spiritFill - amount);
        currentSpiritBars = Mathf.FloorToInt(spiritFill);
        OnSpiritChanged?.Invoke(this, spiritFill);
    }

    public float GetSpirit() => spiritFill;
    public bool CanUseSpecial() => currentSpiritBars >= 1;
    public bool CanLimitBreak() => currentSpiritBars >= spiritMaxBars;
    public float GetDashconsume() => dashConsume;

    // =====================================================================
    // RESET METHODS
    // =====================================================================
    public void ResetForNewRound()
    {
        currentHP = maxHP;
        currentPosture = 0f;
        spiritFill = 0f;
        currentSpiritBars = 0;
        postureRecoveryDelay = 0f;
        
        // Reset stunManager through its own methods
        // Note: You might need to add a Reset method to StunManager
    }

    

    // =====================================================================
    // UNITY LIFECYCLE
    // =====================================================================
    protected virtual void Awake()
    {
        animController = GetComponent<AnimationController>();
        componentsManager = GetComponent<ComponentsManager>();
        if (componentsManager == null)
            componentsManager = gameObject.AddComponent<ComponentsManager>();
            
        stunManager.Init(this, animController, componentsManager, this);
        animController.SubscribeToEvents();
        ActionChecker.Register(gameObject);
        ActionChecker.EnableAll(gameObject);
        CharacterEvents.OnConsumeEnergy += ConsumeSpirit;
        CharacterEvents.OnDash += OnDashHandler;
        
        currentHP = maxHP;
        currentPosture = 0f;
   
        currentSpiritBars = 0;
    }

    protected virtual void Start()
    {
        combatSystem = GetComponent<CombatSystem>();

        CharacterBootstrap bootstrap = GetComponent<CharacterBootstrap>();
        if (bootstrap != null && combatSystem != null)
            combatSystem.characterProfile = bootstrap.GetProfile();

        // Create and store the OnHit delegate for proper unsubscription
        onHitDelegate = (target) =>
        {
            if (target != gameObject) return;
            stunManager.ApplyHitStun(attackStunTime);
        };
        
        CharacterEvents.OnHit += onHitDelegate;

        OnHealthChanged?.Invoke(this, currentHP);
        OnSpiritChanged?.Invoke(this, spiritFill);
        OnPostureChanged?.Invoke(this, currentPosture);
    }

    protected virtual void OnDestroy()
    {
        CharacterEvents.OnDash -= OnDashHandler;
        CharacterEvents.OnConsumeEnergy -= ConsumeSpirit;
        
        // Unsubscribe from OnHit event using the stored delegate
        if (onHitDelegate != null)
            CharacterEvents.OnHit -= onHitDelegate;
    }

    protected virtual void Update()
    {
        // Don't check isDead or isStunned here - let ActionChecker handle actions
        // This allows Update to always run for spirit regen, etc.

        // Gate actions based on spirit
        if (dashConsume > spiritFill)
            ActionChecker.DisableDash(gameObject);
        else
            ActionChecker.EnableDash(gameObject);

        if (blockConsume > spiritFill)
            ActionChecker.DisableBlock(gameObject);
        else
            ActionChecker.EnableBlock(gameObject);

        // HandleInput is called every frame - input handler should check stunManager.IsStunned internally
        HandleInput();
        TickPostureRecovery();

        if (currentHP <= 0)
        {
            Die();
        }
    }

    // =====================================================================
    // POSTURE RECOVERY
    // =====================================================================
    private void TickPostureRecovery()
    {
        if (stunManager.IsStunned) return;  // Use stunManager

        if (postureRecoveryDelay > 0f)
        {
            postureRecoveryDelay -= Time.deltaTime;
            return;
        }

        if (currentPosture > 0f)
        {
            float hpRatio = currentHP / maxHP;
            float rate = postureRecoveryRate * Mathf.Lerp(0.3f, 1f, hpRatio);
            currentPosture = Mathf.Max(0f, currentPosture - rate * Time.deltaTime);
            OnPostureChanged?.Invoke(this, currentPosture);
        }
    }

    // =====================================================================
    // DASH HANDLER
    // =====================================================================
    private void OnDashHandler(GameObject owner)
    {
        if (owner != gameObject) return;
        ConsumeSpirit(owner, dashConsume);
    }

    // =====================================================================
    // APPLY PROFILE
    // =====================================================================
    public virtual void ApplyProfile(CharacterProfile profile)
    {
        maxHP = profile.maxHP;
        maxPosture = profile.maxPosture;
        maxEnergy = profile.maxEnergy;
        postureRecoveryRate = profile.postureRecoveryRate;
        deflectWindow = profile.deflectWindow;
        spiritMaxBars = profile.spiritMaxBars;
        chargerate = profile.chargeRate;
        dashConsume = profile.dashconsume;
        blockConsume = profile.blockConsume;
        projectileConsume = profile.projectileConsume;
        reverseAttackConsume = profile.reverseAttackconsume;
        inputHandler = profile.inputHandler;

        currentHP = maxHP;
        currentPosture = 0f;
        spiritFill = 1f;
        currentSpiritBars = 1;
    }

    // =====================================================================
    // ABSTRACT METHODS
    // =====================================================================
    protected abstract void HandleInput();
    protected abstract void ActivateLimitBreakBehaviour();
}

public enum AttackType
{
    Light,
    Heavy,
    Special,
    LimitBreak
}