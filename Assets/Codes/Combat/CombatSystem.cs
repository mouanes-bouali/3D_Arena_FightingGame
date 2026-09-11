using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CombatSystem : MonoBehaviour
{
    // =====================================================================
    // REFERENCES
    // =====================================================================
    private CombatLogics    combatLogic;
    private DefenceHandler   defendHandler;
    private DirectionReader directionReader;

    private float deflectWindow;
    private bool canDashAttack= true;
private float blockConsume;
private float projectileConsume;
private float reverseAttackConsume;
private float  lightAttackDamage;
private float  lightPostureDamage;
 [SerializeField]  private GameObject hurtBoxGameObject;
private CharacterVFX characterVFX;

    [SerializeField] private Collider         hurtbox;
   
    [SerializeField] private Transform spawnPointArrow;

    public CharacterProfile characterProfile;

    // =====================================================================
    // RUNTIME STATE
    // =====================================================================
    
    private PlayerInputData input;

    private AttackDirection attackDir        = AttackDirection.None;
    private AttackDirection defendDir        = AttackDirection.None;
    private ICameraManager cameraManager;

    private bool            wasBlockPressed  = false;
    public  bool            BlockJustPressed { get; private set; }

    private bool            isParryWindowOpen   = false;      // opened by attacker when hitbox is active
    private bool            isReadingDefend     = false;      // prevents overlapping coroutines
    private float           defendReadTimer     = 0f;
    private AICombatDecider aiDecider;
   
    private float parryPressTimer = 0f;
private const float PARRY_PRESS_WINDOW = 0.25f;


     [SerializeField]     private  float moveDistance = 1.9f; // How far to move
     [SerializeField]     private   float moveDuration = 0.2f; // How long the movement takes
     
    private CharacterBase characterBase;// ~0.333s – limits coroutine spam

    private IInputHandler inputHandler;
    private Animator animator;
    private Coroutine restoreSpeedCoroutine;
    private Coroutine attackSpeedCoroutine;

    private bool canClear= false;
    public bool isAttacking=false;
    private AttackDirection lastEnemyAttackDir = AttackDirection.None;

    
    [SerializeField]  private Transform playerTransform;
    // =====================================================================
    // INIT
    // =====================================================================
    void Awake()
    {
        // FIXED: create HurtBox instance directly – no GetComponent risk
        

        

        directionReader = new DirectionReader(Mouse.current, Camera.main);
        combatLogic     = new CombatLogics();
        defendHandler   = new DefenceHandler();

        // Reset combat logic state for scene reload
        combatLogic.Reset();

        CharacterEvents.OnHitColider += OnHitReceived;

        // instantiate arrows as children
        GameObject up    = Instantiate(characterProfile.directionArrowUp,    spawnPointArrow);
        GameObject down  = Instantiate(characterProfile.directionArrowDown,  spawnPointArrow);
        GameObject left  = Instantiate(characterProfile.directionArrowLeft,  spawnPointArrow);
        GameObject right = Instantiate(characterProfile.directionArrowRight, spawnPointArrow);

        // position them at the spawn point
        up.transform.localPosition    = Vector3.zero;
        up.transform.localRotation    = Quaternion.identity;
        down.transform.localPosition  = Vector3.zero;
        down.transform.localRotation  = Quaternion.identity;
        left.transform.localPosition  = Vector3.zero;
        left.transform.localRotation  = Quaternion.identity;
        right.transform.localPosition = Vector3.zero;
        right.transform.localRotation = Quaternion.identity;

        // start hidden
        up.SetActive(false);
        down.SetActive(false);
        left.SetActive(false);
        right.SetActive(false);

        directionReader.SetUp(up);
        directionReader.SetDown(down);
        directionReader.SetLeft(left);
        directionReader.SetRight(right);

        // Subscribe to OnAttack event in Awake for proper restart behavior
        CharacterEvents.OnAttack += OnAttackHandler;
    }
    
    void Start()
    { 
        cameraManager = GetComponent<ICameraManager>();
        animator = GetComponent<Animator>();
        hurtbox.enabled = false;
        characterBase = GetComponent<CharacterBase>();
        hurtBoxGameObject.GetComponent<HurtBox>().SetSelf(gameObject);
    }
    public void SetInput(IInputHandler input)
    {
        inputHandler=input;
        // in CombatSystem.SetInput()


    Debug.Log("CombatSystem input set: " + input.GetType().Name);

    if (inputHandler is AIInputHandler)
        aiDecider = new AICombatDecider(); // ← create here when input is set


    }

    void OnDestroy()
    {
        CharacterEvents.OnHitColider -= OnHitReceived;
        CharacterEvents.OnAttack -= OnAttackHandler;
    }

    /// <summary>
    /// Handle OnAttack events to track enemy attack direction for AI defense
    /// </summary>
    private void OnAttackHandler(GameObject attacker, string attackName, AttackDirection dir)
    {
        if (attacker != gameObject) // not my attack
            lastEnemyAttackDir = dir;
    }

    // =====================================================================
    // UPDATE
    // =====================================================================
    void Update()
    {
        

  
   







        input = inputHandler.PeekInput();
        combatLogic.Tick(Time.deltaTime);
                Debug.Log("can attack"+ActionChecker.CheckCanAttack(gameObject));

       if (input.blockPressed && !wasBlockPressed)
    parryPressTimer = PARRY_PRESS_WINDOW; // start window on press

if (parryPressTimer > 0f)
    parryPressTimer -= Time.deltaTime;

 BlockJustPressed = parryPressTimer > 0f;
 
       if (input.attackPressed && ActionChecker.CheckCanAttack(gameObject))
        {Debug.Log("can attack"+ActionChecker.CheckCanAttack(gameObject));
             isAttacking = true;
             // Cancel any leftover coroutines from previous attack
             if (restoreSpeedCoroutine != null) StopCoroutine(restoreSpeedCoroutine);
             if (attackSpeedCoroutine != null) StopCoroutine(attackSpeedCoroutine);
             animator.speed = 1f; // clean slate before new windup
             attackSpeedCoroutine = StartCoroutine(AttackSpeedSequence());
            ActionChecker.OnAttack(gameObject);
                ActionChecker.DisableAttack(gameObject);
                Debug.Log($"Attack check - inputHandler type: {inputHandler?.GetType().Name}, is AI: {inputHandler is AIInputHandler}");
             if (inputHandler is AIInputHandler)
{
                     if (aiDecider == null)
{
    Debug.Log("aiDecider is null - check initialization");
    return;
}
                     attackDir = aiDecider.DecideAttack();
                   
                 directionReader.RenderArrow(attackDir);
                 StartCoroutine(DashForward(moveDistance));
                 combatLogic.Attack(gameObject, attackDir);
                
            }  else{
            StartCoroutine(directionReader.Read(0.45f, (direction) =>
            {
                attackDir = direction;
                // FIXED: render arrow immediately so player sees the chosen direction
                directionReader.RenderArrow(direction);
                StartCoroutine(DashForward(moveDistance));
                combatLogic.Attack(gameObject, direction);
            }));
                     }
        
        }

        // === DEFEND ===
        // Update defend state (holding block)
        defendHandler.SetDefend(input.blockPressed);
          
        if (input.blockPressed && ActionChecker.CheckCanBlock(gameObject) && characterBase.SpiritGauge>blockConsume)
        {  Debug.Log("blockiiing");
            defendReadTimer -= Time.deltaTime;
            CharacterEvents.RaiseDefend(gameObject,true);
              canClear= true;
                isReadingDefend = true;
                 
                 ActionChecker.DisableRun(gameObject);
                  CharacterEvents.RaiseConsumeEnergy(gameObject,blockConsume);
                if (inputHandler is AIInputHandler)
                {
                    AttackDirection newDir = aiDecider.DecideDefend(lastEnemyAttackDir);
                    if (newDir != defendDir)
                    {
                        defendDir = newDir;
                        directionReader.HideAllArrows();
                        directionReader.RenderArrow(defendDir);
                    }
                }
                            else
{
    StartCoroutine(directionReader.Read(0.1f, (direction) =>
    {
        isReadingDefend = false;
        if (defendDir != direction)
        {
            directionReader.HideAllArrows();
            directionReader.RenderArrow(direction);
        }
        defendDir = direction;
    }));
}
        }
        else // block not pressed
        {

            
                  ActionChecker.EnableRun(gameObject);
            defendReadTimer = 0f;
            isReadingDefend = false;
                        CharacterEvents.RaiseDefend(gameObject,false);
                        if(canClear) StartCoroutine(DisableArrows(0.4f));

                        canClear= false;
              
                        

          
        }

        wasBlockPressed = input.blockPressed;
    }

    // =====================================================================
    // PUBLIC ACCESSORS
    // =====================================================================
    public bool            IsDefending()   => defendHandler.GetDefendState();
    public bool            IsParryOpen()   => isParryWindowOpen;
    public AttackDirection DefendDirection => defendDir;

    // =====================================================================
    // ANIMATION EVENTS
    // =====================================================================
    public void AE_HitboxOn()
    {
        Debug.Log("HitboxOn fired - speed: " + animator.speed);
        animator.speed = 1f;          // snap to normal on strike
        hurtbox.enabled=true;
  
        // Show the direction of this attack
        
        StartCoroutine(ParryWindowRoutine());
        CharacterEvents.RaiseCancelWindowClose(gameObject);
    }

  

    public void AE_HitboxOff()
    {
        animator.speed = 0.85f;       // slightly slow recovery
        hurtbox.enabled=false;
      
         ActionChecker.EnableAttack(gameObject);
        ActionChecker.OnAttackEnd(gameObject);
        CharacterEvents.RaiseCancelWindowOpen(gameObject);
        isParryWindowOpen = false;
         StartCoroutine(DisableArrows(0.86f));
         isAttacking=false;
         
         // clear after attack ends
        if (restoreSpeedCoroutine != null) StopCoroutine(restoreSpeedCoroutine);
        restoreSpeedCoroutine = StartCoroutine(RestoreAnimatorSpeed(0.3f));
       
    }
    public void SetCharacterBase(CharacterBase character)
    {
        characterBase=character;
    }

    // =====================================================================
    // PARRY WINDOW
    // =====================================================================
    private IEnumerator ParryWindowRoutine()
    {   Debug.Log("parry is open");

        isParryWindowOpen = true;
        yield return new WaitForSeconds(deflectWindow);
        isParryWindowOpen = false;
        Debug.Log("parry is close");
    }

    // =====================================================================
    // HIT RESOLUTION
    // =====================================================================
    private void OnHitReceived(GameObject attacker, GameObject defender)
{
    if (defender != gameObject) return; // only hits on ME

    CombatSystem defenderCombat = defender.GetComponent<CombatSystem>();
    CharacterBase defenderBase  = defender.GetComponent<CharacterBase>();
    if (defenderCombat == null) return;

    bool dirMatches   = attackDir == defenderCombat.DefendDirection;
    bool perfectParry = defenderCombat.BlockJustPressed
                     && this.IsParryOpen()
                   ;
                   Debug.Log("parry is ()"+perfectParry);
                   Debug.Log("parry is dfender  ()"+defenderCombat.BlockJustPressed);

    if (defenderCombat.IsDefending())
    {
        if (perfectParry)
        {  Debug.Log("parried");
            characterBase.ReceivePostureDamage(lightPostureDamage ); // attacker punished
            CharacterEvents.RaiseParry(defender);
        }
        else if (dirMatches)
        {
            defenderBase.ReceivePostureDamage(5f);
            CharacterEvents.RaiseDefendEffect(defender);
           
           StartCoroutine(DashBackward(1.5f));
        }
        else
        {
            defenderBase.TakeDamage(lightAttackDamage);
            defenderBase.ReceivePostureDamage(lightPostureDamage);
            CharacterEvents.RaiseHit(defender);
        }
    }
    else
    {
        defenderBase.TakeDamage(10f);
        defenderBase.ReceivePostureDamage(15f);
        CharacterEvents.RaiseHit(defender);
    }
}
    private IEnumerator DisableArrows(float time)
    {
       yield return new  WaitForSeconds(time);
       directionReader.HideAllArrows();
    }
    public void ApplyProfile(CharacterProfile profile)
{
    deflectWindow        = profile.deflectWindow;
    blockConsume         = profile.blockConsume;
    projectileConsume    = profile.projectileConsume;
    reverseAttackConsume = profile.reverseAttackconsume;
    inputHandler=profile.inputHandler;
    lightAttackDamage=profile.lightDamage;
    lightPostureDamage=profile.lightPostureDamage;
}

private IEnumerator DashForward(float moveDistance)
{
    float timer = 0f;
    Vector3 startPosition = transform.position;

    Transform enemy = cameraManager.GetEnemy();
    bool isLockedOn = enemy != null && cameraManager.ActiveMode is LockOnCameraMode;

    while (timer < moveDuration)
    {
        if (!canDashAttack) yield break;
        
        timer += Time.deltaTime;
        float t = timer / moveDuration;
        
        if (isLockedOn && enemy != null)
        {
            // Track enemy position during dash - attack follows the player
            Vector3 currentEnemyPos = enemy.position;
            currentEnemyPos.y = startPosition.y; // Keep same Y level
            Vector3 dirToEnemy = (currentEnemyPos - startPosition).normalized;
            Vector3 currentTargetPos = startPosition + dirToEnemy * moveDistance;
            transform.position = Vector3.Lerp(startPosition, currentTargetPos, t);
        }
        else
        {
            // Free look — dash in original forward direction
            Vector3 targetPosition = startPosition + transform.forward * moveDistance;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
        }
        
        yield return null;
    }
}
private IEnumerator DashBackward(float distance)
{
    float timer = 0f;
    Vector3 startPosition = transform.position;
    Vector3 targetPosition;
    
    Transform enemy = cameraManager.GetEnemy();
    
    if (enemy != null && cameraManager.ActiveMode is LockOnCameraMode)
    {
        // Locked on - dash AWAY from enemy
        Vector3 dirAwayFromEnemy = (transform.position - enemy.position).normalized;
        targetPosition = startPosition + dirAwayFromEnemy * distance;
    }
    else
    {
        // Free look - dash backward (opposite of forward)
        targetPosition = startPosition - transform.forward * distance;
    }
    
    while (timer < moveDuration)
    {
        timer += Time.deltaTime;
        transform.position = Vector3.Lerp(startPosition, targetPosition, timer / moveDuration);
        yield return null;
    }
}
private IEnumerator AttackSpeedSequence()
{
    // Windup — slow, gives player time to read the attack
    animator.speed = 0.50f; // slower for more noticeable windup
    // Debug.Log("Windup started - speed: " + animator.speed); // REMOVED: Causes GC alloc
    yield return new WaitForSeconds(0.35f); // longer window

    // If AE_HitboxOn hasn't fired yet, partially restore
    // so we're never stuck waiting indefinitely
    
}

private IEnumerator RestoreAnimatorSpeed(float delay)
{
    yield return new WaitForSeconds(delay);
    animator.speed = 1f;
}

private IEnumerator DelayedAttack(AttackDirection dir)
{
    yield return null; // ← wait one frame
    combatLogic.Attack(gameObject, dir);
}
public void ForceResetAttack()
{
    animator.speed = 1f;          // always restore on force reset
    hurtbox.enabled  = false;
    isAttacking      = false;
    isParryWindowOpen = false;
    StopAllCoroutines(); // kills any direction reader coroutine mid-read
}
    void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player") && other.gameObject != gameObject)
        canDashAttack = false;
}
void OnTriggerExit(Collider other)
{
    if (other.CompareTag("Player") && other.gameObject != gameObject)
        canDashAttack = true;
}

}
