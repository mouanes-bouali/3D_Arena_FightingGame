using System.Collections.Generic;
using UnityEngine;

public enum AiMovementStateNames
{
    Idle,
    Moving,
    BackingOff,
    Lunging,
    Strafing    // ← new
}

public class MovementStatesFSM
{
    private Dictionary<AiMovementStateNames, States> states;
    public  States activeState;

    public MovementStatesFSM(AiBrain aB, BlackBoard bB, AIInputHandler input)
    {
        states = new Dictionary<AiMovementStateNames, States>
        {
            { AiMovementStateNames.Idle,      new IdleM(aB, bB, input)      },
            { AiMovementStateNames.Moving,    new MovingM(aB, bB, input)    },
            { AiMovementStateNames.BackingOff,new BackingOffM(aB, bB, input)},
            { AiMovementStateNames.Lunging,   new LungingM(aB, bB, input)   },
            { AiMovementStateNames.Strafing,  new StrafingM(aB, bB, input)  }, // ← new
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
// IDLE M — unchanged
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
        {
            // enter correct movement state based on mode
            if (aiBrain.currentMode == AIMode.Defensive)
                aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Strafing);
            else
                aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
        }
    }

    public override void Exit() { }
}

// =====================================================================
// MOVING M — offensive, close distance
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

        // mode switched to defensive
        if (aiBrain.currentMode == AIMode.Defensive)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Strafing);
            return;
        }

        if (blackBoard.myPostureBroken)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.BackingOff);
            return;
        }

        // More aggressive lunge distance in offensive mode
        if (blackBoard.playerDistance > 5f)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Lunging);
            return;
        }

        // When close to player, use strafe movement for better animations
        if (blackBoard.playerDistance < 4f)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Strafing);
            return;
        }

        // advance toward player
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
// BACKING OFF M — unchanged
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
        {
            if (aiBrain.currentMode == AIMode.Defensive)
                aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Strafing);
            else
                aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
        }
    }

    public override void Exit()
    {
        aiInput.MoveAxis = Vector2.zero;
    }
}

// =====================================================================
// LUNGING M — unchanged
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

// =====================================================================
// STRAFING M — movement state for close-range circling
// Used by both offensive and defensive modes when close to player
// =====================================================================
public class StrafingM : States
{
    private float strafeTimer;
    private float strafeDirection = 1f; // 1 = right, -1 = left

    public StrafingM(AiBrain aB, BlackBoard bB, AIInputHandler input)
        : base(aB, bB, input) { }

    public override void Start()
    {
        strafeTimer     = Random.Range(1f, 2f);
        strafeDirection = Random.value > 0.5f ? 1f : -1f;
    }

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

        // too close → back off
        if (blackBoard.playerDistance < 2f)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.BackingOff);
            return;
        }

        // Only switch back to Moving when far enough and in offensive mode
        // Use hysteresis (5f threshold) to prevent rapid switching
        if (aiBrain.currentMode == AIMode.Offensive && blackBoard.playerDistance > 5f)
        {
            aiBrain.movementFSM.TransitionTo(AiMovementStateNames.Moving);
            return;
        }

        // strafe sideways - compute perpendicular direction to player
        Vector3 dirToPlayer = (blackBoard.playerPosition - aiBrain.transform.position).normalized;
        Vector3 strafeVector = Vector3.Cross(dirToPlayer, Vector3.up) * strafeDirection;
        aiInput.MoveAxis = new Vector2(strafeVector.x, strafeVector.z);

        // flip direction periodically
        strafeTimer -= Time.deltaTime;
        if (strafeTimer <= 0f)
        {
            strafeDirection *= -1f;
            strafeTimer      = Random.Range(1f, 2f);
        }
    }

    public override void Exit()
    {
        aiInput.MoveAxis = Vector2.zero;
    }
}
