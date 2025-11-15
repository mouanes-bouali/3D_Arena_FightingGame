using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEditor.Rendering;

public class CombatScript : MonoBehaviour
{
    private EnemyManager enemyManager;
    private EnemyDetection enemyDetection;
    private MovementInput movementInput;
    private Animator animator;
    private CinemachineImpulseSource impulseSource;

    [Header("Target")]
    private EnemyScript lockedTarget;

    [Header("Combat Settings")]
    [SerializeField] public float attackCooldown;

    [Header("States")]
    public bool isAttackingEnemy = false;
    public bool isCountering = false;

    [Header("Public References")]
    
    [SerializeField] private ParticleSystem swordParticle;
      [SerializeField] private ParticleSystem swordParticle1;
    [SerializeField] private ParticleSystem swordParticle2;
    [SerializeField] private ParticleSystem swordParticle3;
    public SwordColorController sword;
    public float movementDuration ;

    private int comboIndex = 0;
    private float comboTimer = 0f;
  
[SerializeField] private float comboResetTime = 1f;

private string[] longAttacks = { "AttackL1"};
    int attack = 1;

int currentCombo = 0;
int currentStep = 0;


    //Coroutines
    private Coroutine counterCoroutine;
    private Coroutine attackCoroutine;
    private Coroutine damageCoroutine;

    [Space]

    //Events
    public UnityEvent<EnemyScript> OnTrajectory;
    public UnityEvent<EnemyScript> OnHit;
    public UnityEvent<EnemyScript> OnCounterAttack;

    int animationCount = 0;
    int animationCount1 = 0;
  
    private float lastAttackTime = 0f;
    private float comboResetDelay = 1.5f; // Time after which the combo

    void Start()
    {
        enemyManager = FindAnyObjectByType<EnemyManager>();    
        animator = GetComponent<Animator>();
        enemyDetection = GetComponentInChildren<EnemyDetection>();
        movementInput = GetComponent<MovementInput>();
        impulseSource = GetComponentInChildren<CinemachineImpulseSource>();
    }
    void Update()
{ 
      if ((currentStep > 0 && Time.time - lastAttackTime > comboResetDelay)|| currentStep>3)
        ResetCombo();
    
    
    if (isAttackingEnemy) return;

    // If enough time passes, reset combo
    if (comboTimer > 0)
    {
        comboTimer -= Time.deltaTime;
        if (comboTimer <= 0)
            currentStep= 0;
    }
}


    //This function gets called whenever the player inputs the punch action
    void AttackCheck()
    {
        if (isAttackingEnemy)
            return;

        //Check to see if the detection behavior has an enemy set
        if (enemyDetection.CurrentTarget() == null)
        {
            if (enemyManager.AliveEnemyCount() == 0)
            {
                Attack(null, 0);
                return;
            }
            else
            {
                lockedTarget = enemyManager.RandomEnemy();
            }
        }

        //If the player is moving the movement input, use the "directional" detection to determine the enemy
        if (enemyDetection.InputMagnitude() > .2f)
            lockedTarget = enemyDetection.CurrentTarget();

       
      

        //AttackTarget
        Attack(lockedTarget, TargetDistance(lockedTarget));
    }

 public void Attack(EnemyScript target, float distance)
{lastAttackTime = Time.time;

    // If starting fresh, pick a new combo variation
    if (currentStep == 0)
        currentCombo = 1;

    string attackTrigger = "Attack2";

    // Null target fallback
    if (target == null || distance >15f)
    {
        AttackType("Attack2", 0.2f, null, 0);
        return;
    }

    // Choose attack depending on range
    
        AttackType(attackTrigger, attackCooldown, target, movementDuration);
   
}

void AttackType(string attackTrigger, float cooldown, EnemyScript target, float movementDuration)
{
    if (attackCoroutine != null)
        StopCoroutine(attackCoroutine);

    attackCoroutine = StartCoroutine(AttackCoroutine(attackTrigger, cooldown, target, movementDuration));
}

    IEnumerator AttackCoroutine(string attackTrigger, float duration, EnemyScript target, float movementDuration)
    {
        isAttackingEnemy = true;

        movementInput.enabled = false;
        movementInput.acceleration = 0;

        animator.SetTrigger(attackTrigger);
        animator.SetFloat("attack", 1);

        if (target != null)
        {
            target.StopMoving();
            MoveTorwardsTarget(target, movementDuration);
        }
       float dur=animator.GetCurrentAnimatorStateInfo(0).length;

        // Wait until animation ends
        yield return new WaitForSeconds(dur);

        isAttackingEnemy = false;
        movementInput.enabled = true;
        LerpCharacterAcceleration();

        // Advance to next step (but don’t auto-play it)
        currentStep++;
        animator.SetFloat("attack", 0);

    }
void ResetCombo()
{
    currentStep = 0;

    // Pick a new combo for the next time
    int newCombo;
    do
    {
            newCombo = 0;
    } while (newCombo == currentCombo);

    currentCombo = newCombo;
}



void MoveTorwardsTarget(EnemyScript target, float duration)
{
    OnTrajectory.Invoke(target);

    // Flatten target position to player height
    Vector3 targetPos = target.transform.position;
    targetPos.y = transform.position.y;

    // Look only horizontally
    transform.DOLookAt(targetPos, 0.2f);

    // Move towards offset but keep same Y
    Vector3 offset = TargetOffset(target.transform);
    offset.y = transform.position.y;

       
    transform.DOMove(offset, duration);
}

    void CounterCheck()
    {
        //Initial check
        if (isCountering || isAttackingEnemy || !enemyManager.AnEnemyIsPreparingAttack())
            return;

        lockedTarget = ClosestCounterEnemy();
        OnCounterAttack.Invoke(lockedTarget);

        if (TargetDistance(lockedTarget) > 2)
        {
            Attack(lockedTarget, TargetDistance(lockedTarget));
            return;
        }

        float duration = .2f;
        animator.SetTrigger("Dodge");
        Debug.Log("Countering " + lockedTarget.name);
        transform.DOLookAt(lockedTarget.transform.position, .2f);
        transform.DOMove(transform.position + lockedTarget.transform.forward, duration);

        if (counterCoroutine != null)
            StopCoroutine(counterCoroutine);
        counterCoroutine = StartCoroutine(CounterCoroutine(duration));

        IEnumerator CounterCoroutine(float duration)
{
    isCountering = true;

    // Save original timescale
    float originalTimeScale = Time.timeScale;
    float originalFixedDelta = Time.fixedDeltaTime;

    // Slow down time (everything feels more dramatic)
    Time.timeScale = 0.3f; // 30% normal speed
    Time.fixedDeltaTime = 0.02f * Time.timeScale; // physics stays consistent

    // Counter duration (in real time, not scaled time)
    yield return new WaitForSecondsRealtime(duration);

    // Perform the counter attack
    Attack(lockedTarget, TargetDistance(lockedTarget));

    // Restore time back to normal
    Time.timeScale = originalTimeScale;
    Time.fixedDeltaTime = originalFixedDelta;

    isCountering = false;
}

    }

    float TargetDistance(EnemyScript target)
    {
        return Vector3.Distance(transform.position, target.transform.position);
    }
       public Vector3 TargetOffset(Transform target)
{
    // Move slightly before target instead of directly into it
    Vector3 targetPos = target.position;
    targetPos.y = transform.position.y;

    Vector3 dir = (transform.position - targetPos).normalized;
    return targetPos + dir * 0.95f; // stay ~1 unit away
}

    public void PlaySlash()
    {swordParticle.Play();
        if (lockedTarget == null || enemyManager.AliveEnemyCount() == 0)
            return;

        OnHit.Invoke(lockedTarget);
      StartCoroutine(CameraShake.Instance.Shake(0.05f, 0.2f));
       


// Freeze frame
           StartCoroutine(CameraShake.Instance.HitStop(0.09f));

        //Polish
        
    }
     public void slashEffectPlay1()
    { swordParticle1.Play();
        if (lockedTarget == null || enemyManager.AliveEnemyCount() == 0)
            return;

        OnHit.Invoke(lockedTarget);
          StartCoroutine(CameraShake.Instance.Shake(0.05f, 0.2f));
           


// Freeze frame
              StartCoroutine(CameraShake.Instance.HitStop(0.05f));
        //Polish
       
    }
     public void slashEffectPlay2()
    { swordParticle2.Play();
        if (lockedTarget == null || enemyManager.AliveEnemyCount() == 0)
            return;

        OnHit.Invoke(lockedTarget);
        

           StartCoroutine(CameraShake.Instance.Shake(0.05f, 0.2f));


// Freeze frame
              StartCoroutine(CameraShake.Instance.HitStop(0.05f));
        //Polish
       
    }

         public void slashEffectPlay3()
    { swordParticle3.Play();
        if (lockedTarget == null || enemyManager.AliveEnemyCount() == 0)
            return;

        OnHit.Invoke(lockedTarget);
        

            StartCoroutine(CameraShake.Instance.Shake(0.05f, 0.2f));

// Freeze frame
              StartCoroutine(CameraShake.Instance.HitStop(0.05f));
        //Polish
       
    }
    
     


    public void DamageEvent()
    {
        animator.SetTrigger("Hit");

        if (damageCoroutine != null)
            StopCoroutine(damageCoroutine);
        damageCoroutine = StartCoroutine(DamageCoroutine());

        IEnumerator DamageCoroutine()
        {
            movementInput.enabled = false;
            yield return new WaitForSeconds(0.8f);
            movementInput.enabled = true;
            LerpCharacterAcceleration();
        }
    }

    EnemyScript ClosestCounterEnemy()
    {
        float minDistance = 100;
        int finalIndex = 0;

        for (int i = 0; i < enemyManager.allEnemies.Length; i++)
        {
            EnemyScript enemy = enemyManager.allEnemies[i].enemyScript;

            if (enemy.IsPreparingAttack())
            {
                if (Vector3.Distance(transform.position, enemy.transform.position) < minDistance)
                {
                    minDistance = Vector3.Distance(transform.position, enemy.transform.position);
                    finalIndex = i;
                }
            }
        }

        return enemyManager.allEnemies[finalIndex].enemyScript;

    }

    void LerpCharacterAcceleration()
    {
        movementInput.acceleration = 0;
        DOVirtual.Float(0, 1, .6f, ((acceleration)=> movementInput.acceleration = acceleration));
    }

    bool isLastHit()
    {
        if (lockedTarget == null)
            return false;

        return enemyManager.AliveEnemyCount() == 1 && lockedTarget.health <= 1;
    }

    #region Input

    private void OnCounter()
    {
        CounterCheck();
    }

    private void OnAttack()
    {
        
    }

    #endregion

}
