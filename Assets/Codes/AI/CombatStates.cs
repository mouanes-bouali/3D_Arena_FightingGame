using System.Collections.Generic;
using UnityEngine;

public enum AiCombatstateNames
{
    Idle,
    Engaging,
    Attacking,
    Defending,
    TryingToParry,
    Stunned,
    Charging        // ← new
}

public class CombatStatesFSM
{
    private Dictionary<AiCombatstateNames, States> states;
    public  States activeState;
    
    public CombatStatesFSM(AiBrain aB, BlackBoard bB, AIInputHandler input)
    {
        states = new Dictionary<AiCombatstateNames, States>
        {
            { AiCombatstateNames.Idle,          new IdleC(aB, bB, input)          },
            { AiCombatstateNames.Engaging,      new EngagingC(aB, bB, input)      },
            { AiCombatstateNames.Attacking,     new AttackingC(aB, bB, input)     },
            { AiCombatstateNames.Defending,     new DefendingC(aB, bB, input)     },
            { AiCombatstateNames.TryingToParry, new TryingToParryC(aB, bB, input) },
            { AiCombatstateNames.Stunned,       new StunnedC(aB, bB, input)       },
            { AiCombatstateNames.Charging,      new ChargingC(aB, bB, input)      }, // ← new
        };
    }

    public void Start() => TransitionTo(AiCombatstateNames.Idle);
    public void Tick()  => activeState?.Tick();

    public void TransitionTo(AiCombatstateNames type)
    {
        activeState?.Exit();
        activeState = states[type];
        activeState.Start();
    }
}

// =====================================================================
// IDLE C — unchanged
// =====================================================================
public class IdleC : States
{
    public IdleC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.AttackPressed = false;
        aiInput.BlockPressed  = false;
    }

    public override void Tick()
    {
        if (blackBoard.playerInRange)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
    }

    public override void Exit() { }
}

// =====================================================================
// ENGAGING C — reads mode for decision weights
public class EngagingC : States
{
    private float decisionTimer;

    public EngagingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        decisionTimer = aiBrain.currentMode == AIMode.Offensive
                      ? Random.Range(0.3f, 0.8f)
                      : Random.Range(1f, 2f);
    }

    public override void Tick()
    {
      
        if (blackBoard.myPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
            return;
        }

        // charge only when safe and spirit empty
        if (blackBoard.mySpiritLow && !blackBoard.playerIsAttacking
            && !blackBoard.playerInRange)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Charging);
            return;
        }

        // react to player attack
        if (blackBoard.playerIsAttacking && blackBoard.playerInRange)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Defending);
            return;
        }

        // punish posture break immediately
        if (blackBoard.playerPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Attacking);
            return;
        }

        // attack on timer
       
    }

    public override void Exit()
    {
        decisionTimer = 0f;
    }
}

// =====================================================================
// ATTACKING C — uses AICombatDecider for direction
// =====================================================================
public class AttackingC : States
{
    private bool  attackFired;
    private float timeoutTimer;
    private float exitDelay; // ← add this
    private const float ATTACK_TIMEOUT = 2f;
    private const float EXIT_DELAY     = 0.5f; // wait before checking isAttacking

    
    public AttackingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        attackFired   = false;
        timeoutTimer  = ATTACK_TIMEOUT;
        exitDelay     = EXIT_DELAY;
    }

    public override void Tick()
    {
        if (blackBoard.myPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
            return;
        }


        

        // wait before checking if attack finished
        exitDelay -= Time.deltaTime;
        if (exitDelay > 0f) return; // ← don't check yet

        timeoutTimer -= Time.deltaTime;
        if (!blackBoard.myIsAttacking || timeoutTimer <= 0f)
        {
            if (timeoutTimer <= 0f)
                ActionChecker.EnableAll(aiBrain.gameObject);
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
        }
    }

    public override void Exit() { }
}
// =====================================================================
// DEFENDING C — uses AICombatDecider for direction
// =====================================================================
public class DefendingC : States
{
    private float            defendTimer;
    private AICombatDecider  decider;

    public DefendingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input)
    {
        decider = new AICombatDecider();
    }

    public override void Start()
    {
        // decide defend direction based on player attack
        AttackDirection dir = decider.DecideDefend(blackBoard.playerAttackDirection);
       
        // Ensure block permissions are enabled
        ActionChecker.EnableBlock(aiBrain.gameObject);
        aiInput.BlockPressed = true;
        defendTimer = Random.Range(0.5f, 1.2f);
    }

public override void Tick()
{
    if (blackBoard.parryWindowOpen && aiBrain.currentMode == AIMode.Defensive)
    {
        aiBrain.combatFSM.TransitionTo(AiCombatstateNames.TryingToParry);
        return;
    }

    if (blackBoard.myPostureBroken)
    {
        aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
        return;
    }

    if (ActionChecker.CheckCanBlock(aiBrain.gameObject))
        aiInput.BlockPressed = true;

    defendTimer -= Time.deltaTime;
    if (defendTimer <= 0f)
        aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
}

    public override void Exit()
    {
        aiInput.BlockPressed = false;
        // Re-enable block for next engagement
        ActionChecker.EnableBlock(aiBrain.gameObject);
    }
}

// =====================================================================
// TRYING TO PARRY C — unchanged
// =====================================================================
public class TryingToParryC : States
{
    private float timer;

    public TryingToParryC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.BlockPressed = true;
        timer                = 0.3f;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
    }

    public override void Exit()
    {
        aiInput.BlockPressed = false;
    }
}

// =====================================================================
// STUNNED C — unchanged
// =====================================================================
public class StunnedC : States
{
    private float stunTimer;

    public StunnedC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.AttackPressed = false;
        aiInput.BlockPressed  = false;
        stunTimer             = 2f;
    }

    public override void Tick()
    {
        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0f)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
    }

    public override void Exit() { }
}

// =====================================================================
// CHARGING C — new
// =====================================================================
public class ChargingC : States
{
    public ChargingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.AttackPressed = false;
        aiInput.BlockPressed  = false;
        aiInput.ChargePressed = true;
    }

    public override void Tick()
    {
        // stop charging when spirit is full or posture broken
        if (blackBoard.mySpirit >= 3.0f || blackBoard.myPostureBroken)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);

        // still vulnerable — go defensive if player attacks
        if (blackBoard.playerIsAttacking && blackBoard.playerInRange)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Defending);
        if(blackBoard.playerInAttackRange)
        aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);    
    }

    public override void Exit()
    {
        aiInput.ChargePressed = false;
    }
}