using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovementInput : MonoBehaviour
{
    private Animator anim;
    private Camera cam;
    private CharacterController controller;

    private Vector3 desiredMoveDirection;
    private Vector3 moveVector;

    public Vector2 moveAxis;
    private float verticalVel;

    [Header("Settings")]
    [SerializeField] public float movementSpeed = 5f;
    [SerializeField] float rotationSpeed = 0.1f;
    [SerializeField] float fallSpeed = .2f;
    public float acceleration = 1;

    private float jumpsnumber = 0;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    public bool isDashing = false;
    private bool canDash = true;

    [Header("Booleans")]
    [SerializeField] bool blockRotationPlayer;
    private bool isGrounded;

    [Header("Running Settings")]
    [SerializeField] private float runSpeedMultiplier = 2.0f;
    private Dash glitch; // --- IGNORE ---

    // Running state management
    private bool isRunning = false;
    private bool wantsToRun = false; // Track if player wants to run

    public Transform enemy; // Reference to the enemy to face

    void Start()
    {
        glitch = FindAnyObjectByType<Dash>(); // --- IGNORE ---
        anim = this.GetComponent<Animator>();
        cam = Camera.main;
        controller = this.GetComponent<CharacterController>();
        
    }

    void Update()
    {DetectStrafeDirection(); // NEW - detect strafe direction
        if (!isDashing) InputMagnitude();

        isGrounded = controller.isGrounded;
        anim.SetBool("isGrounded", isGrounded);

        HandleJump();
        // ADD THIS LINE - makes player always face enemy
        if (enemy != null)
        {
            // Always position player on enemy's left side
            Vector3 enemyLeft = enemy.position;
            Vector3 directionToLeft = enemyLeft - transform.position;
            directionToLeft.y = 0;

            Quaternion targetRotation = Quaternion.LookRotation(directionToLeft);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
        }

        if (Keyboard.current.fKey.wasPressedThisFrame && canDash && !isDashing)
        {
            StartCoroutine(Dash());
            anim.SetTrigger("Dash");
        }

        moveVector = new Vector3(0, verticalVel * fallSpeed * Time.deltaTime, 0);
        controller.Move(moveVector);

        // Update running state once per frame
        UpdateRunningState();
    }

    private void UpdateRunningState()
    {
        // Update wantsToRun based on shift key
        wantsToRun = Keyboard.current.leftShiftKey.isPressed;

        // Check if player is in strafe stance (moving sideways)
        bool isStrafing = Mathf.Abs(moveAxis.x) > 0.5f && Mathf.Abs(moveAxis.x) > Mathf.Abs(moveAxis.y);

        // Disable running when in strafe stance mode
        if (isStrafing)
        {
            isRunning = false;
        }
        else
        {
            // Allow running if grounded OR if we were already running and just became airborne
            // This prevents the running state from flickering during small ground detection issues
            if (isGrounded)
            {
                isRunning = wantsToRun;
            }
            else
            {
                // Keep running state if we were running and just became airborne briefly
                // Only stop running if player releases shift key
                if (!wantsToRun)
                {
                    isRunning = false;
                }
                // Otherwise maintain the current running state during brief airborne moments
            }
        }
    }

    private void HandleJump()
    {
        if (isGrounded && Keyboard.current.spaceKey.isPressed)
        {
            verticalVel = 20f; // Jump force
            anim.SetTrigger("Jump");
            jumpsnumber++;
            isRunning = false; // Stop running when jumping
        }
        else if (isGrounded)
        {
            jumpsnumber = 0;
            verticalVel = 0f;
        }
        else
        {
            if (jumpsnumber < 2 && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                verticalVel = 20f;
                anim.SetTrigger("Jump");
                jumpsnumber++;
                isRunning = false; // Stop running when double jumping
            }
            else
            {
                verticalVel -= fallSpeed * Time.deltaTime;
            }
        }

        if (isGrounded) verticalVel -= 0;
        else verticalVel -= 1;
    }

    private System.Collections.IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;

        Vector3 dashDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")).normalized;

        // 👇 If no key pressed, dash in facing direction as fallback
        if (dashDirection == Vector3.zero)
            dashDirection = cam.transform.forward; // Use camera's forward direction for better accuracy
        dashDirection.y = 0; // Ensure no vertical movement
        dashDirection.Normalize(); // Normalize to maintain consistent speed

        float startTime = Time.time;

        anim.SetTrigger("Dash");


        while (Time.time < startTime + dashDuration)
        {
            controller.Move(dashSpeed * Time.deltaTime * dashDirection); // Reorder operands for performance
            yield return null;
        }

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void PlayerMoveAndRotation()
    {
        var forward = cam.transform.forward;
        var right = cam.transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        desiredMoveDirection = forward * moveAxis.y + right * moveAxis.x;

        // Use the pre-calculated running state
        float currentSpeedMultiplier = isRunning ? runSpeedMultiplier : 1.0f;
        float finalSpeed = movementSpeed * currentSpeedMultiplier;

        if (blockRotationPlayer == false)
        {

            controller.Move(desiredMoveDirection * Time.deltaTime * finalSpeed);
        }
        else
        {
            controller.Move((transform.forward * moveAxis.y + transform.right * moveAxis.x) * Time.deltaTime * finalSpeed);
        }
    }

    public void LookAt(Vector3 pos)
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(pos), rotationSpeed);
    }

    public void RotateToCamera(Transform t)
    {
        var forward = cam.transform.forward;
        desiredMoveDirection = forward;
        Quaternion lookAtRotation = Quaternion.LookRotation(desiredMoveDirection);
        Quaternion lookAtRotationOnly_Y = Quaternion.Euler(transform.rotation.eulerAngles.x, lookAtRotation.eulerAngles.y, transform.rotation.eulerAngles.z);

        t.rotation = Quaternion.Slerp(transform.rotation, lookAtRotationOnly_Y, rotationSpeed);
    }

    void InputMagnitude()
    {
        float inputMagnitude = new Vector2(moveAxis.x, moveAxis.y).magnitude;

        // Use the same pre-calculated running state
        float speedMultiplier = isRunning ? runSpeedMultiplier : 1f;

        // This controls ONLY the animation
        float animationMagnitude = inputMagnitude * speedMultiplier;

        if (inputMagnitude > 0.1f)
        {
            anim.SetFloat("InputMagnitude", animationMagnitude, 0.1f, Time.deltaTime);
            PlayerMoveAndRotation();
        }
        else
        {
            anim.SetFloat("InputMagnitude", 0, 0.1f, Time.deltaTime);
        }

        // Debug info to see what's happening

    }

    #region Input
    public void OnMove(InputValue value)
    {
        moveAxis.x = value.Get<Vector2>().x;
        moveAxis.y = value.Get<Vector2>().y;
    }
    #endregion

    private void OnDisable()
    {
        anim.SetFloat("InputMagnitude", 0);
    }
   
     private float smoothedStrafeDirection;
[SerializeField] private float directionSmoothing = 5f;

void DetectStrafeDirection()
{
    float targetDirection = 0f;
    float magnitude = moveAxis.magnitude;
   
    if (magnitude > 0.1f)
    {
        // Use continuous values instead of snapping
        if (Mathf.Abs(moveAxis.x) > Mathf.Abs(moveAxis.y))
        {
            targetDirection = moveAxis.x; // Continuous between -1 and 1
        }
        else
        {
            targetDirection = moveAxis.y * 0.5f; // Continuous between -0.5 and 0.5
        }
    }

    // Smooth the direction change
    smoothedStrafeDirection = Mathf.Lerp(smoothedStrafeDirection, targetDirection, Time.deltaTime * directionSmoothing);
    
    anim.SetFloat("StrafeDirection", smoothedStrafeDirection);
   
}
    
}