using UnityEngine;
using System.Collections;
using System;

[RequireComponent(typeof(CharacterController))]

public class PlayerMovmentController : MonoBehaviour
{
    // ========== REFERENCES ==========
    private PlayerMovementLogic movement;
    private IInputHandler inputHandler;
    private CharacterController controller;
    
    
    [Header("Camera")]
    [SerializeField] private ICameraManager cameraSystem;
    
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeedMultiplier = 2.0f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float fallSpeed = 0.2f;
    [SerializeField] private float rotationSpeed = 0.1f;
    float cameracoldown= 0f;
    private float speedOverride = 1f;
    private bool lockon= false;
    
    
    
    [Header("Visual Effects")]
    [SerializeField] private Dash dashVisuals;
    
    // ========== INITIALIZATION ==========
    void Start()
    {
        controller = GetComponent<CharacterController>();
      
       
        
       
        
        // Create logic instance
        movement = new PlayerMovementLogic();
        movement.moveSpeed = moveSpeed;
        movement.runSpeedMultiplier = runSpeedMultiplier;
        movement.dashSpeed = dashSpeed;
        movement.dashDuration = dashDuration;
        movement.dashCooldown = dashCooldown;
        movement.jumpForce = jumpForce;
        movement.fallSpeed = fallSpeed;
        movement.rotationSpeed = rotationSpeed;
        
    }
    public void SetCamera(ICameraManager cam) => cameraSystem = cam;
    // ========== UPDATE ==========
    void Update()
    {
        // Sync state
        movement.isGrounded = controller.isGrounded;
        movement.position = transform.position;
        movement.rotation = transform.rotation;
        
        // Get input
        PlayerInputData input = inputHandler.ConsumeInput();
        
        // Update logic
        movement.Update(Time.deltaTime);
        
        // === LOCK-ON TOGGLE ===
       
        if (input.lockOnPressed && cameracoldown <= 0f)
        { lockon=!lockon;
            if(cameraSystem !=null)
            cameraSystem.ToggleLockOn();
            Debug.Log("Raising CameraModeFree: " + lockon);
            CharacterEvents.RaiseCameraModeFree(gameObject,lockon);
            cameracoldown = 2.4f; 
        }
        cameracoldown -= Time.deltaTime;
        Transform camTransform = cameraSystem is BotCameraManager 
    ? transform 
    : Camera.main.transform;
        // === MOVEMENT ===
        if (ActionChecker.CheckCanMove(gameObject))
        {
            // Get direction from active camera mode
            Vector3 worldDirection = cameraSystem.ActiveMode.GetMovementDirection(
                input.moveAxis, 
                transform, 
                camTransform
            );
           
            if (movement.TryMove(worldDirection, input.runHeld && ActionChecker.CheckCanRun(gameObject), out Vector3 movementDelta))
            {
                controller.Move(movementDelta);
                
                // Update animation
                float inputMagnitude = input.moveAxis.magnitude;
                float speedMultiplier = input.runHeld ? runSpeedMultiplier : 1f;
                float animMagnitude = inputMagnitude * speedMultiplier;
                CharacterEvents.RaiseMoveBlend(gameObject,animMagnitude);
            }
            else
            {
                CharacterEvents.RaiseMoveStopped(gameObject);
            }
            
            // Strafe direction
            float strafeDir = movement.CalculateStrafeDirection(input.moveAxis);
            CharacterEvents.RaiseStrafeBlend(gameObject, strafeDir);
        }
        
        if(ActionChecker.CheckCanMove(gameObject)){
        Quaternion targetRotation = cameraSystem.ActiveMode.GetTargetRotation(
            transform.position, 
            input.moveAxis, 
            cameraSystem.GetEnemy()
        );
        
        if (targetRotation != Quaternion.identity)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
        }}
        
        // === JUMP ===
        if (input.jumpPressed && movement.TryJump())
        {
            CharacterEvents.RaiseJump(gameObject);
        }
        
        // === DASH ===
        if (input.dashPressed && movement.CanDash() && ActionChecker.CheckCanDash(gameObject))
        { 
            Vector3 dashDir = cameraSystem.ActiveMode.GetMovementDirection(
                input.moveAxis, 
                transform, 
                Camera.main.transform
            );
            var state = ActionState.All;
            state.OnDash();
            ActionChecker.SetState(gameObject, state);
             
            
            if (dashDir.magnitude < 0.1f)
                dashDir = transform.forward;
            
            if (movement.TryDash(dashDir, out Vector3 dashVelocity))
            {
                StartCoroutine(ApplyDash(dashVelocity));
                CharacterEvents.RaiseDash(gameObject);
                
                
            }
           
        }
        
        // === VERTICAL MOVEMENT ===
        Vector3 verticalMovement = movement.UpdateVerticalMovement();
        controller.Move(verticalMovement);
        
        // === SYNC ANIMATOR ===
        CharacterEvents.RaiseGrounded(gameObject, movement.isGrounded);
    }
    
    // ========== HELPER METHODS ==========
    private IEnumerator ApplyDash(Vector3 dashVelocity)
    {
        float elapsed = 0;
        
        while (elapsed < dashDuration)
        {
            controller.Move(dashVelocity * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
         var state = ActionState.All;
    state.OnDashEnd();
    ActionChecker.SetState(gameObject, state);
    }
    
    public void DisableMovement()
    {
        enabled = false;
    }
    
    public void EnableMovement()
    {
        enabled = true;
    }
    
    private void OnDisable()
    {
        CharacterEvents.RaiseMoveStopped(gameObject);
    }
    public void SetInput(IInputHandler input)
    {
        inputHandler=input;
    }
    public void SetSpeedOverride(float multiplier)
{
    speedOverride = multiplier;
}
    public void ApplyProfile(CharacterProfile profile)
{
    moveSpeed          = profile.moveSpeed;
    runSpeedMultiplier = profile.runSpeedMultiplier;
    dashSpeed          = profile.dashSpeed;
    dashDuration       = profile.dashDuration;
    dashCooldown       = profile.dashCooldown;
    jumpForce          = profile.jumpForce;
    fallSpeed          = profile.fallSpeed;
    rotationSpeed      = profile.rotationSpeed;
    inputHandler=profile.inputHandler;

    if (movement != null)
    {
        movement.moveSpeed          = moveSpeed;
        movement.runSpeedMultiplier = runSpeedMultiplier;
        movement.dashSpeed          = dashSpeed;
        movement.dashDuration       = dashDuration;
        movement.dashCooldown       = dashCooldown;
        movement.jumpForce          = jumpForce;
        movement.fallSpeed          = fallSpeed;
        movement.rotationSpeed      = rotationSpeed;
    }
}
}