using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerMovmentController : MonoBehaviour
{
    // ========== REFERENCES ==========
    private PlayerMovementLogic movement;
    private PlayerInputHandler inputHandler;
    private CharacterController controller;
    private Animator anim;
    
    [Header("Camera")]
    [SerializeField] private CameraSystem cameraSystem;
    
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
    
    
    [Header("Visual Effects")]
    [SerializeField] private Dash dashVisuals;
    
    // ========== INITIALIZATION ==========
    void Start()
    {
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<PlayerInputHandler>();
        anim = GetComponent<Animator>();
        
        if (cameraSystem == null)
            cameraSystem = FindAnyObjectByType<CameraSystem>();
        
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
    
    // ========== UPDATE ==========
    void Update()
    {
        // Sync state
        movement.isGrounded = controller.isGrounded;
        movement.position = transform.position;
        movement.rotation = transform.rotation;
        
        // Get input
        PlayerInputData input = inputHandler.GetCurrentInput();
        
        // Update logic
        movement.Update(Time.deltaTime);
        
        // === LOCK-ON TOGGLE ===
        
        if (input.lockOnPressed && cameracoldown <= 0f)
        {
            cameraSystem.ToggleLockOn();
            cameracoldown = 2.4f; 
        }
        cameracoldown -= Time.deltaTime;
        
        // === MOVEMENT ===
        if (!movement.isDashing)
        {
            // Get direction from active camera mode
            Vector3 worldDirection = cameraSystem.ActiveMode.GetMovementDirection(
                input.moveAxis, 
                transform, 
                Camera.main.transform
            );
            
            if (movement.TryMove(worldDirection, input.runHeld, out Vector3 movementDelta))
            {
                controller.Move(movementDelta);
                
                // Update animation
                float inputMagnitude = input.moveAxis.magnitude;
                float speedMultiplier = input.runHeld ? runSpeedMultiplier : 1f;
                float animMagnitude = inputMagnitude * speedMultiplier;
                anim.SetFloat("InputMagnitude", animMagnitude, 0.1f, Time.deltaTime);
            }
            else
            {
                anim.SetFloat("InputMagnitude", 0, 0.1f, Time.deltaTime);
            }
            
            // Strafe direction
            float strafeDir = movement.CalculateStrafeDirection(input.moveAxis);
            anim.SetFloat("StrafeDirection", strafeDir);
        }
        
        // === ROTATION ===
        Quaternion targetRotation = cameraSystem.ActiveMode.GetTargetRotation(
            transform.position, 
            input.moveAxis, 
            cameraSystem.GetEnemy()
        );
        
        if (targetRotation != Quaternion.identity)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
        }
        
        // === JUMP ===
        if (input.jumpPressed && movement.TryJump())
        {
            anim.SetTrigger("Jump");
        }
        
        // === DASH ===
        if (input.dashPressed && movement.CanDash())
        {
            Vector3 dashDir = cameraSystem.ActiveMode.GetMovementDirection(
                input.moveAxis, 
                transform, 
                Camera.main.transform
            );
            
            if (dashDir.magnitude < 0.1f)
                dashDir = transform.forward;
            
            if (movement.TryDash(dashDir, out Vector3 dashVelocity))
            {
                StartCoroutine(ApplyDash(dashVelocity));
                anim.SetTrigger("Dash");
                
                if (dashVisuals != null)
                    dashVisuals.SpawnDashHologram();
            }
        }
        
        // === VERTICAL MOVEMENT ===
        Vector3 verticalMovement = movement.UpdateVerticalMovement();
        controller.Move(verticalMovement);
        
        // === SYNC ANIMATOR ===
        anim.SetBool("isGrounded", movement.isGrounded);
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
        anim.SetFloat("InputMagnitude", 0);
    }
}