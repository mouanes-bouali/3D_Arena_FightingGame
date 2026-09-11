using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour , IInputHandler
{
    // =====================================================================
    // SINGLETON — one instance, accessible from anywhere
    // =====================================================================
    public static PlayerInputHandler Instance { get; private set; }

    // Private backing field so we can modify struct fields properly
    private static PlayerInputData _currentInput;

    private InputAction runAction;

    // =====================================================================
    // AWAKE — set up singleton
    // =====================================================================
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        var playerInput = GetComponent<PlayerInput>();
        runAction = playerInput.actions["Run"];
    }

    // =====================================================================
    // UPDATE — continuous input that needs polling
    // =====================================================================
    private void Update()
    {
        if (runAction != null)
            _currentInput.runHeld = runAction.IsPressed();

        if (Keyboard.current.kKey.wasPressedThisFrame)
            _currentInput.lockOnPressed = !_currentInput.lockOnPressed;

         if (Keyboard.current.cKey.isPressed)
            _currentInput.chargeonPressed = true;
            else _currentInput.chargeonPressed = false; 
         if (Keyboard.current.eKey.isPressed)
            _currentInput.blockPressed = true;
            else _currentInput.blockPressed = false; 
               
         _currentInput.attackPressed = Mouse.current.leftButton.wasPressedThisFrame;


    }

    // =====================================================================
    // INPUT ACCESS — two methods, clear rules on who calls which
    //
    // PeekInput()    → read without resetting — anyone can call anytime
    // ConsumeInput() → read AND reset — only PlayerMovmentController calls this
    // =====================================================================
    public  PlayerInputData PeekInput()
    {
        return _currentInput;
    }

    public  PlayerInputData ConsumeInput()
    {
        PlayerInputData copy = _currentInput;

        // Reset one-frame inputs only
        _currentInput.dashPressed   = false;
        _currentInput.jumpPressed   = false;
        _currentInput.attackPressed = false;
       
        _currentInput.lockOnPressed = false;

        return copy;
    }

    public static void ClearInput()
    {
        _currentInput = PlayerInputData.Empty;
    }

    // =====================================================================
    // UNITY INPUT SYSTEM CALLBACKS
    // Called automatically by Unity's Input System
    // =====================================================================
    public void OnMove(InputValue value)
    {
        _currentInput.moveAxis = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        _currentInput.dashPressed = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        _currentInput.jumpPressed = value.isPressed;
    }

    public void OnAttack(InputValue value)
    { 
        //Debug.Log("attack input"); // REMOVED: Causes GC alloc
        _currentInput.attackPressed = value.isPressed;
    }

    public void OnBlock(InputValue value)
    {
        //Debug.Log("OnBlock: " + value.isPressed); // REMOVED: Causes GC alloc
        _currentInput.blockPressed = value.isPressed;
    }

    public void OnRun(InputValue value)
    {
        _currentInput.runHeld = value.isPressed;
    }
    public void OnCharge(InputValue value)
    { 
        //Debug.Log(" received: " + value.isPressed); // REMOVED: Causes GC alloc
        _currentInput.chargeonPressed = value.isPressed;
    }
}

// =====================================================================
// INPUT DATA STRUCT
// =====================================================================
public struct PlayerInputData
{
    public Vector2 moveAxis;
    public bool    dashPressed;
    public bool    jumpPressed;
    public bool    attackPressed;
    public bool    blockPressed;
    public bool    runHeld;
    public bool    lockOnPressed;

    public bool  chargeonPressed; 

    public static PlayerInputData Empty => new PlayerInputData
    {
        moveAxis     = Vector2.zero,
        dashPressed  = false,
        jumpPressed  = false,
        attackPressed= false,
        blockPressed = false,
        runHeld      = false,
        lockOnPressed= false,
        chargeonPressed = false
    };
}