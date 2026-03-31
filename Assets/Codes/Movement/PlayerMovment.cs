using UnityEngine;

public class PlayerMovementLogic : IMovable
{
    // ========== SETTINGS (same as your old code) ==========
    public float moveSpeed = 5f;
    public float runSpeedMultiplier = 2.0f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public float jumpForce = 20f;
    public float fallSpeed = 0.2f;
    public float rotationSpeed = 0.1f;
    
    // ========== STATE ==========
    public MoveState currentState { get; private set; } = MoveState.Idle;
    public bool isGrounded { get; set; }
    public bool isDashing { get; private set; }
    public Vector3 position { get; set; }
    public Quaternion rotation { get; set; }
    
    private bool canDash = true;
    private float lastDashTime;
    private float verticalVel;
    private int jumpsnumber = 0;
    private bool isRunning = false;
    private bool wantsToRun = false;
    private Vector3 dashDirection;
    private float dashStartTime;
    
    // Strafe direction (for animation)
    private float smoothedStrafeDirection;
    private float directionSmoothing = 5f;
    
    // ========== MOVEMENT CALCULATION ==========
    public bool TryMove(Vector3 worldDirection, bool runHeld, out Vector3 movementDelta)
    {
        wantsToRun = runHeld;
        UpdateRunningState();
        
        float currentSpeedMultiplier = isRunning ? runSpeedMultiplier : 1.0f;
        float finalSpeed = moveSpeed * currentSpeedMultiplier;
        
        movementDelta = worldDirection * finalSpeed * Time.deltaTime;
        
        return worldDirection.magnitude > 0.1f;
    }
    
    public float CalculateStrafeDirection(Vector2 moveAxis)
    {
        float targetDirection = 0f;
        float magnitude = moveAxis.magnitude;
       
        if (magnitude > 0.1f)
        {
            if (Mathf.Abs(moveAxis.x) > Mathf.Abs(moveAxis.y))
            {
                targetDirection = moveAxis.x;
            }
            else
            {
                targetDirection = moveAxis.y * 0.5f;
            }
        }
        
        smoothedStrafeDirection = Mathf.Lerp(smoothedStrafeDirection, targetDirection, 
                                             Time.deltaTime * directionSmoothing);
        return smoothedStrafeDirection;
    }
    
    private void UpdateRunningState()
    {
        if (isGrounded)
        {
            isRunning = wantsToRun;
        }
        else
        {
            if (!wantsToRun)
            {
                isRunning = false;
            }
        }
    }
    
    // ========== JUMP LOGIC ==========
    public bool TryJump()
    {
        if (isGrounded)
        {
            verticalVel = jumpForce;
            jumpsnumber++;
            isRunning = false;
            return true;
        }
        else if (jumpsnumber < 2) // Double jump
        {
            verticalVel = jumpForce;
            jumpsnumber++;
            isRunning = false;
            return true;
        }
        
        return false;
    }
    
    public Vector3 UpdateVerticalMovement()
    {
        if (isGrounded)
        {
            jumpsnumber = 0;
            if (verticalVel < 0)
                verticalVel = 0f;
        }
        else
        {
            verticalVel -= fallSpeed * Time.deltaTime;
            verticalVel -= 1; // Additional gravity
        }
        
        return new Vector3(0, verticalVel * fallSpeed * Time.deltaTime, 0);
    }
    
    // ========== DASH LOGIC ==========
    public bool CanDash()
    {
        return canDash && !isDashing;
    }
    
    public bool TryDash(Vector3 direction, out Vector3 dashVelocity)
    {   
        if (!CanDash())
        {
            dashVelocity = Vector3.zero;
            return false;
        }
        
        isDashing = true;
        canDash = false;
        dashDirection = direction.normalized;
        dashDirection.y = 0;
        dashStartTime = Time.time;
        
        dashVelocity = dashDirection * dashSpeed;
        return true;
    }
    
    public void UpdateDash()
    {
        if (isDashing && Time.time >= dashStartTime + dashDuration)
        {
            isDashing = false;
            StartDashCooldown();
        }
    }
    
    private void StartDashCooldown()
    {
        lastDashTime = Time.time;
    }
    
    public void UpdateDashCooldown()
    {
        if (!canDash && Time.time >= lastDashTime + dashCooldown)
        {
            canDash = true;
        }
    }
    
    // ========== ROTATION ==========
    public Quaternion CalculateRotationTowardsEnemy(Vector3 enemyPosition)
    {
        Vector3 directionToEnemy = enemyPosition - position;
        directionToEnemy.y = 0;
        
        if (directionToEnemy.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy);
            return Quaternion.Slerp(rotation, targetRotation, rotationSpeed);
        }
        
        return rotation;
    }
    
    // ========== UPDATE ==========
    public void Update(float deltaTime)
    {
        UpdateDash();
        UpdateDashCooldown();
    }
    
    // ========== INTERFACE IMPLEMENTATION ==========
    MoveState IMovable.MoveState => currentState;
    
    bool IMovable.TryMove(Vector3 direction, bool isRunning, out Vector3 movementDelta)
    {
        return TryMove(direction, isRunning, out movementDelta);
    }
    
    bool IMovable.TryJump()
    {
        return TryJump();
    }
    
    bool IMovable.TryDash(Vector3 direction, out Vector3 dashVelocity)
    {
        return TryDash(direction, out dashVelocity);
    }
    
    public void StopMovement()
    {
        currentState = MoveState.Idle;
    }
    
    public void ResumeMovement()
    {
        // Resume from idle
    }
}
