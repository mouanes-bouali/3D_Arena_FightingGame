using UnityEngine;
using System.Collections;
using CameraSystem = PlayerCameraManager;

/// <summary>
/// SINGLE UNIFIED CONTROLLER FOR THE PLAYER
/// This is the ONLY MonoBehaviour you need to attach to the player GameObject
/// It orchestrates all player systems (input, movement, combat, animation, etc.)
/// </summary>
[RequireComponent(typeof(SanzukoCharacter))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerController : MonoBehaviour
{
    // ========== CORE REFERENCES ==========
    private SanzukoCharacter sanzuko;
    private CharacterController controller;
    private PlayerInputHandler inputHandler;
    private Animator animator;
    
    // ========== EXTERNAL SYSTEMS ==========
    [Header("External Systems")]
    [SerializeField] private PlayerCameraManager cameraSystem;
    
    [Header("Visual Effects")]
    [SerializeField] private Dash dashVisuals;
    
    // ========== INTERNAL STATE ==========
    private PlayerMovementLogic movement;
    private float cameraToggleCooldown = 0f;
    private bool isEnabled = true;
    
    // ========== INITIALIZATION ==========
    private void Awake()
    {
        InitializeComponents();
    }
    
    private void InitializeComponents()
    {
        // Get required components
        sanzuko = GetComponent<SanzukoCharacter>();
        controller = GetComponent<CharacterController>();
        inputHandler = GetComponent<PlayerInputHandler>();
        animator = GetComponent<Animator>();
        
        // Find camera system if not assigned
        if (cameraSystem == null)
            cameraSystem = FindAnyObjectByType<CameraSystem>();
        
        // Get movement logic from character
        movement = sanzuko.GetMovementLogic();
    }
    
    // ========== UPDATE LOOP ==========
    private void Update()
    {
        if (!isEnabled || !sanzuko.IsAlive) return;
        
        // Sync state with CharacterController
        UpdateMovementState();
        
        // Get player input
        PlayerInputData input = inputHandler.PeekInput();
        
        // Handle camera toggle
        HandleCameraToggle(input);
        
        // Handle movement
        HandleMovement(input);
        
        // Handle rotation
        HandleRotation(input);
        
        // Handle jump
        HandleJump(input);
        
        // Handle dash
        HandleDash(input);
        
        // Handle vertical movement (gravity)
        HandleVerticalMovement();
        
        // Update animations
        UpdateAnimations(input);
    }
    
    // ========== STATE MANAGEMENT ==========
    private void UpdateMovementState()
    {
        movement.isGrounded = controller.isGrounded;
        movement.position = transform.position;
        movement.rotation = transform.rotation;
    }
    
    // ========== CAMERA HANDLING ==========
    private void HandleCameraToggle(PlayerInputData input)
    {
        if (cameraSystem == null) return;
        
        if (input.lockOnPressed && cameraToggleCooldown <= 0f)
        {
            cameraSystem.ToggleLockOn();
            cameraToggleCooldown = 2.4f;
        }
        cameraToggleCooldown -= Time.deltaTime;
    }
    
    // ========== MOVEMENT HANDLING ==========
    private void HandleMovement(PlayerInputData input)
    {
        if (movement.isDashing) return;
        
        // Get movement direction from camera
        Vector3 worldDirection = cameraSystem.ActiveMode.GetMovementDirection(
            input.moveAxis,
            transform,
            Camera.main.transform
        );
        
        if (sanzuko.TryMove(worldDirection, input.runHeld, out Vector3 movementDelta))
        {
            controller.Move(movementDelta);
        }
    }
    
    // ========== ROTATION HANDLING ==========
    private void HandleRotation(PlayerInputData input)
    {
        if (cameraSystem == null) return;
        
        Quaternion targetRotation = cameraSystem.ActiveMode.GetTargetRotation(
            transform.position,
            input.moveAxis,
            cameraSystem.GetEnemy()
        );
        
        if (targetRotation != Quaternion.identity)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                movement.rotationSpeed
            );
        }
    }
    
    // ========== JUMP HANDLING ==========
    private void HandleJump(PlayerInputData input)
    {
        if (input.jumpPressed && sanzuko.TryJump())
        {
            animator.SetTrigger("Jump");
        }
    }
    
    // ========== DASH HANDLING ==========
    private void HandleDash(PlayerInputData input)
    {
        if (!input.dashPressed || !movement.CanDash()) return;
        
        // Get dash direction
        Vector3 dashDir = cameraSystem.ActiveMode.GetMovementDirection(
            input.moveAxis,
            transform,
            Camera.main.transform
        );
        
        // If no input, dash forward
        if (dashDir.magnitude < 0.1f)
            dashDir = transform.forward;
        
        // Execute dash
        if (sanzuko.TryDash(dashDir, out Vector3 dashVelocity))
        {
            StartCoroutine(ApplyDashMovement(dashVelocity));
            animator.SetTrigger("Dash");
            
            // Visual effects
            if (dashVisuals != null)
                dashVisuals.SpawnDashHologram();
        }
    }
    
    private IEnumerator ApplyDashMovement(Vector3 dashVelocity)
    {
        float elapsed = 0;
        
        while (elapsed < movement.dashDuration)
        {
            controller.Move(dashVelocity * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
    
    // ========== VERTICAL MOVEMENT ==========
    private void HandleVerticalMovement()
    {
        Vector3 verticalMovement = movement.UpdateVerticalMovement();
        controller.Move(verticalMovement);
    }
    
    // ========== ANIMATION ==========
    private void UpdateAnimations(PlayerInputData input)
    {
        if (animator == null) return;
        
        // Movement magnitude
        if (!movement.isDashing)
        {
            float inputMagnitude = input.moveAxis.magnitude;
            float speedMultiplier = input.runHeld ? movement.runSpeedMultiplier : 1f;
            float animMagnitude = inputMagnitude * speedMultiplier;
            animator.SetFloat("InputMagnitude", animMagnitude, 0.1f, Time.deltaTime);
            
            // Strafe direction
            float strafeDir = movement.CalculateStrafeDirection(input.moveAxis);
            animator.SetFloat("StrafeDirection", strafeDir);
        }
        else
        {
            animator.SetFloat("InputMagnitude", 0, 0.1f, Time.deltaTime);
        }
        
        // Grounded state
        animator.SetBool("isGrounded", movement.isGrounded);
    }
    
    // ========== PUBLIC API ==========
    public void EnableController()
    {
        isEnabled = true;
    }
    
    public void DisableController()
    {
        isEnabled = false;
        if (animator != null)
            animator.SetFloat("InputMagnitude", 0);
    }
    
    public SanzukoCharacter GetCharacter() => sanzuko;
    
    // ========== UNITY CALLBACKS ==========
    private void OnDisable()
    {
        if (animator != null)
            animator.SetFloat("InputMagnitude", 0);
    }
}
