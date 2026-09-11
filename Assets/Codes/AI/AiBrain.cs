using UnityEngine;
using System.Collections;
public enum AIMode { Offensive, Defensive }

public class AiBrain : MonoBehaviour
{
    [SerializeField] private GameObject playerGO;
    [SerializeField] private float defensiveHPThreshold = 0.4f;
    [SerializeField] private float offensiveHPThreshold = 0.6f;
    [SerializeField] private float lowSpiritThreshold   = 1f;
    [SerializeField] private float modeSwitchInterval = 10f; // Switch modes every 3 seconds
    [SerializeField] private float modeSwitchChance = 0.3f; // 30% chance to switch modes randomly

    public  CombatStatesFSM   combatFSM;
    public  MovementStatesFSM movementFSM;
    public  BlackBoard        blackBoard;
    private AIInputHandler    aiInput;
    public  AIMode            currentMode { get; private set; } = AIMode.Offensive;
public float decisionTimer;
    private CharacterBase myBase;
    private float modeTimer;
    private float timeToAttack =6f ;
    private float delay=0.04f;

    void Start()
    {
        aiInput    = GetComponent<AIInputHandler>();
        myBase     = GetComponent<CharacterBase>();
        blackBoard = new BlackBoard();
        blackBoard.Init(gameObject, playerGO);
        ActionChecker.EnableAll(gameObject);

        combatFSM   = new CombatStatesFSM(this, blackBoard, aiInput);
        movementFSM = new MovementStatesFSM(this, blackBoard, aiInput);

        combatFSM.Start();
       
        movementFSM.Start();
        
        modeTimer = modeSwitchInterval;
    }

    void OnDestroy()
    {
        blackBoard.Dispose();
    }

void Update()
{
    timeToAttack -= Time.deltaTime;
    blackBoard.Update();
    UpdateMode();

    aiInput.LockOnPressed = blackBoard.playerJustEnteredRange
                         || blackBoard.playerJustLeftRange;

    combatFSM.Tick();
    movementFSM.Tick();

    // only attack when in range, not defending, not stunned
    if (timeToAttack <= 0f
        && blackBoard.playerInAttackRange
        && !blackBoard.myPostureBroken
        && !blackBoard.myIsAttacking
        && !blackBoard.myIsDefending
        && blackBoard.myCanAttack)
    {
        aiInput.AttackPressed = true;
        timeToAttack = currentMode == AIMode.Offensive
                     ? Random.Range(2f, 5f)   // offensive — faster
                     : Random.Range(5f, 8f);     // defensive — slower
        StartCoroutine(Rest(delay));
    }
    //Debug.Log("attacktime"+timeToAttack); // REMOVED: Causes GC alloc every frame
    
    
 
}

    public void ResetAttackTimer(float newTime)
    {
        timeToAttack = newTime;
    }

    private void UpdateMode()
    {
        float hpRatio = myBase.CurrentHP / myBase.MaxHP;

        if (hpRatio < defensiveHPThreshold || blackBoard.myPostureBroken)
        {
            currentMode = AIMode.Defensive;
            modeTimer = modeSwitchInterval;
            return;
        }

        if (hpRatio > offensiveHPThreshold && !blackBoard.myPostureBroken)
        {
            currentMode = AIMode.Offensive;
            modeTimer = modeSwitchInterval;
            return;
        }

        modeTimer -= Time.deltaTime;
        if (modeTimer <= 0f)
        {
            // Only allow random mode switching when player is not in attack range
            // This prevents rapid mode switching during active close combat
            if (!blackBoard.playerInAttackRange && Random.value < modeSwitchChance)
            {
                currentMode = currentMode == AIMode.Offensive
                            ? AIMode.Defensive
                            : AIMode.Offensive;
            }
            modeTimer = modeSwitchInterval;
        }
    }
    private IEnumerator Rest(float rest)
    {
        yield return new WaitForSeconds(rest);
        aiInput.AttackPressed=false;
    }
}