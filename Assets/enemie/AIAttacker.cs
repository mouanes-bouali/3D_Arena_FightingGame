using UnityEngine;
using System.Collections;

public class AIAttacker : MonoBehaviour
{
    [Header("Combat Range")]
    public float maxAttackDistance = 4f;
    public float minAttackDistance = 1f;

    [Header("Attack Settings")]
    public float attackCooldown = 1.5f;
    public float attackChance = 0.3f;
    public float windUpTime = 0.3f;

    [Header("Attack Patterns")]
    public string[] attackDirections = { "Up", "Down", "Left", "Right" };

    [Header("Debug Info")]
    public string lastAttackDirection = "";
    public bool isAttacking = false;
    public float nextAttackTime = 0f;

    private Combat playerCombat;
    private enemieIA enemyLook;
    public ParticleSystem up;
    public ParticleSystem down;
    public ParticleSystem left;
    public ParticleSystem right;
    private float timer = 0f;
    private float moveDuration = 0.5f;
    private float moveDistance = 1f;
    public bool touch = false;

    void Start()
    {
        playerCombat = GameObject.FindObjectOfType<Combat>();
        enemyLook = GetComponent<enemieIA>();
        ScheduleNextAttack();
    }

    void Update()
    {
        // Only try to attack when it's POSSIBLE to attack
        if (CanAttack())
        {
            TryAttack();
        }
    }

    private bool CanAttack()
    {
        // Check all conditions for when attack is POSSIBLE
        return !isAttacking &&
               Time.time >= nextAttackTime &&
               IsPlayerInRange() &&
               playerCombat != null;
    }

    private bool IsPlayerInRange()
    {
        if (playerCombat == null) return false;
        float distance = Vector3.Distance(transform.position, playerCombat.transform.position);
        return distance <= maxAttackDistance && distance >= minAttackDistance;
    }

   public void TryAttack()
    {
        // Random chance to attack (makes AI less predictable)
        if (Random.Range(0f, 1f) < attackChance)
        {
            StartCoroutine(ExecuteAttack());
        }
        else
        {
            // Didn't attack this time, schedule next attempt
            ScheduleNextAttack();
        }
    }

    private IEnumerator ExecuteAttack()
{
    enemieIA ia = GetComponent<enemieIA>();
    if (ia != null)
        ia.canmove = false;
        
    isAttacking = true;

    // Choose attack direction
    string attackDirection = ChooseAttackDirection();
    lastAttackDirection = attackDirection;
    PlayAttackParticles(attackDirection);
    Debug.Log($"🗡️ AI attacking player with: {attackDirection}");
    Animator anim = GetComponent<Animator>();
    if (anim != null)
    {
        anim.SetTrigger("Attack");
    }

    // Wind-up time (telegraph the attack)
        yield return new WaitForSeconds(windUpTime);

    // Execute the attack
    Debug.Log($"💥 AI executes {attackDirection} attack against player!");

    // Movement during attack
    Vector3 startPosition = transform.position;
    Vector3 targetPosition = startPosition + transform.forward * moveDistance; // Fixed: use transform.forward instead of PlayerBody.forward
    float timer = 0f; // Initialize timer

    while (timer < moveDuration)
    { 
        if(!touch){
                timer += Time.deltaTime;
                transform.position = Vector3.Lerp(startPosition, targetPosition, timer / moveDuration);
                yield return null; }
    }

    // Schedule next possible attack
    ScheduleNextAttack();
    
    // Stop all particle effects
    up?.Stop(); 
    down?.Stop(); 
    left?.Stop(); 
    right?.Stop();
    
    // Re-enable movement
    if (ia != null)
        ia.canmove = true;
        
    isAttacking = false;
}

    private string ChooseAttackDirection()
    {
        // Simple random direction for now
        return attackDirections[Random.Range(0, attackDirections.Length)];
    }

    private void ScheduleNextAttack()
    {
        nextAttackTime = Time.time + attackCooldown;
    }
    private void PlayAttackParticles(string direction)
    {
        // Stop all particles
        up?.Stop(); down?.Stop(); left?.Stop(); right?.Stop();

        // Play the correct one
        switch (direction)
        {
            case "Up": up?.Play(); break;
            case "Down": down?.Play(); break;
            case "Left": left?.Play(); break;
            case "Right": right?.Play(); break;
        }

        Debug.Log($"🎆 Playing {direction} attack particles");
    }
void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            touch = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            touch = false;
        }
    }
}