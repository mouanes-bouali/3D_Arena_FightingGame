using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInputHandler : MonoBehaviour
{
    private PlayerInputData currentInput;

      private InputAction runAction;
    
    void Awake()
    {   var playerInput = GetComponent<PlayerInput>();
         runAction = playerInput.actions["Run"];
    }
    void Update()
    {
        if(runAction != null)
        {
            currentInput.runHeld = runAction.IsPressed();
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            Debug.Log("K key was pressed - toggling lock-on");
            currentInput.lockOnPressed = !currentInput.lockOnPressed;
        }
        
    }
    // ========== UNITY INPUT SYSTEM CALLBACKS ==========
    public void OnMove(InputValue value)
    {
        currentInput.moveAxis = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        currentInput.dashPressed = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        currentInput.jumpPressed = value.isPressed;
    }

    public void OnAttack(InputValue value)
    {
        currentInput.attackPressed = value.isPressed;
    }

    public void OnBlock(InputValue value)
    {
        currentInput.blockPressed = value.isPressed;
    }

    public void OnRun(InputValue value)
    {
        currentInput.runHeld = value.isPressed;
       

    }
    
 
    
    public PlayerInputData GetCurrentInput()
    {
        PlayerInputData copy = currentInput;
        
        // Reset one-frame inputs (pressed this frame only)
        currentInput.dashPressed = false;
        currentInput.jumpPressed = false;
        currentInput.attackPressed = false;
        currentInput.blockPressed = false;
        currentInput.lockOnPressed = false;
        
    
        return copy;
    }

    public void ClearInput()
    {
        currentInput = PlayerInputData.Empty;
    }
}
public struct PlayerInputData
{   public Vector2 moveAxis;
    public bool dashPressed;
    public bool jumpPressed;
    public bool attackPressed;
    public bool blockPressed;
    public bool runHeld;
    
    public bool lockOnPressed;

    public static PlayerInputData Empty => new PlayerInputData
    {
        moveAxis = Vector2.zero,
        dashPressed = false,
        jumpPressed = false,
        attackPressed = false,
        blockPressed = false,
        runHeld = false,
        lockOnPressed = false
    };
}