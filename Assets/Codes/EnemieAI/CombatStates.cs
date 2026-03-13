using System.Collections.Generic;
using UnityEngine;

// =====================================================================
// ENUM
// =====================================================================
public enum AiCombatstateNames
{
    Idle,
    Engaging,
    Attacking,
    Defending,
    TryingToParry,
    Stunned
}

// =====================================================================
// COMBAT FSM
// =====================================================================
public class CombatStatesFSM
{
    private Dictionary<AiCombatstateNames, States> states;
    public States activeState;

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
// IDLE C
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
// ENGAGING C
// =====================================================================
public class EngagingC : States
{
    private float decisionTimer;

    public EngagingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        decisionTimer = Random.Range(1f, 2.5f);
    }

    public override void Tick()
    {
        if (blackBoard.playerIsAttacking && blackBoard.playerInRange)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Defending);
            return;
        }

        if (blackBoard.playerPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Attacking);
            return;
        }

        if (blackBoard.myPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
            return;
        }

        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0f)
        {
            if (blackBoard.playerInAttackRange && blackBoard.myCanAttack)
                aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Attacking);

            decisionTimer = Random.Range(1f, 2.5f);
        }
    }

    public override void Exit()
    {
        decisionTimer = 0f;
    }
}

// =====================================================================
// ATTACKING C
// =====================================================================
public class AttackingC : States
{
    private bool attackFired;

    public AttackingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        attackFired = false;
    }

    public override void Tick()
    {
        if (blackBoard.myPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
            return;
        }

        if (!attackFired)
        {
            aiInput.AttackPressed = true;
            Debug.Log("attack lunched");
            attackFired           = true;
            return;
        }

        aiInput.AttackPressed = false;
          if (!blackBoard.myIsAttacking)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
    }

    public override void Exit()
    {
        aiInput.AttackPressed = false;
    }
}

// =====================================================================
// DEFENDING C
// =====================================================================
public class DefendingC : States
{
    private float defendTimer;

    public DefendingC(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.BlockPressed = true;
        defendTimer          = Random.Range(0.5f, 1.2f);
    }

    public override void Tick()
    {
        if (blackBoard.parryWindowOpen)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.TryingToParry);
            return;
        }

        if (blackBoard.myPostureBroken)
        {
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Stunned);
            return;
        }

        defendTimer -= Time.deltaTime;
        if (defendTimer <= 0f || !blackBoard.playerIsAttacking)
            aiBrain.combatFSM.TransitionTo(AiCombatstateNames.Engaging);
    }

    public override void Exit()
    {
        aiInput.BlockPressed = false;
    }
}

// =====================================================================
// TRYING TO PARRY C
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
// STUNNED C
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