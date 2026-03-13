using UnityEngine;

public class AIInputHandler : MonoBehaviour, IInputHandler
{
    private PlayerInputData _currentInput;

    // =====================================================================
    // AI BRAIN WRITES THESE DIRECTLY
    // =====================================================================
    public bool AttackPressed
    {
        set => _currentInput.attackPressed = value;
    }
    public bool BlockPressed
    {
        set => _currentInput.blockPressed = value;
    }
    public bool DashPressed
    {
        set => _currentInput.dashPressed = value;
    }
    public bool JumpPressed
    {
        set => _currentInput.jumpPressed = value;
    }
    public Vector2 MoveAxis
    {
        set => _currentInput.moveAxis = value;
    }
    public bool ChargePressed
    {
        set =>_currentInput.jumpPressed=value;
    }
    public bool LockOnPressed
    {
        set =>_currentInput.lockOnPressed=value;
    }

    public void ClearOneFrameInputs()
    {
        _currentInput.attackPressed = false;
        _currentInput.dashPressed   = false;
        _currentInput.jumpPressed   = false;
    }

    // =====================================================================
    // IInputHandler
    // =====================================================================
    public PlayerInputData PeekInput()    => _currentInput;
    public PlayerInputData ConsumeInput() => _currentInput;
}