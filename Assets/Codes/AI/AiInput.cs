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
        set =>_currentInput.chargeonPressed=value;
    }
    public bool LockOnPressed
    {
        set =>_currentInput.lockOnPressed=value;
    }

    public void ClearOneFrameInputs()
    {
        // Clear one-frame inputs that should reset each frame
        _currentInput.attackPressed = false;
        _currentInput.dashPressed   = false;
        _currentInput.jumpPressed   = false;
        
        
        
        // Note: BlockPressed is NOT cleared here because blocking is a hold action
        // that should persist until the AI decides to stop blocking
    }

    // =====================================================================
    // IInputHandler
    // =====================================================================
    public PlayerInputData PeekInput()    => _currentInput;
    public PlayerInputData ConsumeInput() => _currentInput;
}