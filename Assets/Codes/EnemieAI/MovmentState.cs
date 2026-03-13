using System.Collections.Generic;
using UnityEngine;

// =====================================================================
// ENUM
// =====================================================================
public enum AiMovementStateNames
{
    Idle,
    Moving,
    BackingOff,
    Lunging
}

// =====================================================================
// MOVEMENT FSM
// =====================================================================
public class MovementStatesFSM
{
    private Dictionary<AiMovementStateNames, States> states;
    public States activeState;

    public MovementStatesFSM(AiBrain aB, BlackBoard bB, AIInputHandler input)
    {
        states = new Dictionary<AiMovementStateNames, States>
        {
            { AiMovementStateNames.Idle,       new IdleM(aB, bB, input)       },
            { AiMovementStateNames.Moving,     new MovingM(aB, bB, input)     },
            { AiMovementStateNames.BackingOff, new BackingOffM(aB, bB, input) },
            { AiMovementStateNames.Lunging,    new LungingM(aB, bB, input)    },
        };
    }

    public void Start() => TransitionTo(AiMovementStateNames.Idle);
    public void Tick()  => activeState?.Tick();

    public void TransitionTo(AiMovementStateNames type)
    {
        activeState?.Exit();
        activeState = states[type];
        activeState.Start();
    }
}

// =====================================================================
// IDLE M
// =====================================================================
public class IdleM : States
{
    public IdleM(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        aiInput.MoveAxis = Vector2.zero;
    }

    public override void Tick()
    {
        if (blackBoard.playerInRange)
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
    }

    public override void Exit() { }
}

// =====================================================================
// MOVING M
// =====================================================================
public class MovingM : States
{
    public MovingM(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start() { }

    public override void Tick()
    {
        if (!blackBoard.playerInRange)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Idle);
            return;
        }

        if (blackBoard.myPostureBroken)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.BackingOff);
            return;
        }

        Vector3 dir = (blackBoard.playerPosition 
                      - aiBrain.transform.position).normalized;
        aiInput.MoveAxis = new Vector2(dir.x, dir.z);
    }

    public override void Exit()
    {
        aiInput.MoveAxis = Vector2.zero;
    }
}

// =====================================================================
// BACKING OFF M
// =====================================================================
public class BackingOffM : States
{
    private float timer;

    public BackingOffM(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        timer = 1.5f;
    }

    public override void Tick()
    {
        Vector3 dir = (aiBrain.transform.position 
                      - blackBoard.playerPosition).normalized;
        aiInput.MoveAxis = new Vector2(dir.x, dir.z);

        timer -= Time.deltaTime;
        if (timer <= 0f && !blackBoard.myPostureBroken)
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
    }

    public override void Exit()
    {
        aiInput.MoveAxis = Vector2.zero;
    }
}

// =====================================================================
// LUNGING M
// =====================================================================
public class LungingM : States
{
    private float timer;

    public LungingM(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        timer            = 0.3f;
        Vector3 dir      = (blackBoard.playerPosition 
                           - aiBrain.transform.position).normalized;
        aiInput.MoveAxis = new Vector2(dir.x, dir.z);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
    }

    public override void Exit()
    {
        aiInput.MoveAxis = Vector2.zero;
    }
}