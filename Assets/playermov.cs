using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class PlayerMov : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float rotationSmoothTime = 0.1f;
    public float jumpForce = 7f;
    public float airControl = 0.5f;
    public float jumpDelay = 0.2f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundMask;

    [Header("Wall Slide Settings")]
    public float wallSlideSpeed = 2f;
    public Transform wallCheck;
    public float wallCheckDistance = 1f;
    public LayerMask wallLayer;

    [Header("Dash Settings")]
    public float dashForce = 10f;
    public float dashDuration = 1.09f;
    public float dashCooldown = 1f;

    [Header("References")]
    public Transform cameraTransform;

    // --- Private Variables ---
    private Rigidbody rb;
    private Animator anim;

    private Vector3 moveInput;
    private Vector3 moveDir;
    private float turnSmoothVelocity;

    private bool canMove = true;
    private bool isGrounded;
    private bool isRunning = false;
    private bool isDashing = false;
    private bool canDash = true;
    private bool isTouchingWall;
    private bool isWallSliding;

    // --- Animation Hashes ---
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int groundedHash = Animator.StringToHash("Jump");
    private readonly int preJumpHash = Animator.StringToHash("prJump");
    private readonly int runHash = Animator.StringToHash("Run");
    private readonly int dashHash = Animator.StringToHash("Dash");
    private readonly int slideHash = Animator.StringToHash("Slide");

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    { Debug.Log("Update called");
        HandleInput();
        HandleWallSlide();
        HandleJump();
        HandleDash();
    }

    void FixedUpdate()
    {
        Move();

        // Limit downward velocity when sliding on wall
        if (isWallSliding)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                Mathf.Clamp(rb.linearVelocity.y, -wallSlideSpeed, float.MaxValue),
                rb.linearVelocity.z
            );
        }
    }

    // ---------------------------
    //  INPUT AND STATE HANDLING
    // ---------------------------
    void HandleInput()
    {
        // Check if player is running
        isRunning = Input.GetKey(KeyCode.LeftShift);
        anim.SetBool(runHash, isRunning);

        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        anim.SetBool(groundedHash, isGrounded);

        // Wall check
        Vector3 wallCheckDir = transform.forward;
        isTouchingWall = Physics.Raycast(wallCheck.position, wallCheckDir, wallCheckDistance, wallLayer);
        Debug.DrawRay(wallCheck.position, wallCheckDir * wallCheckDistance, isTouchingWall ? Color.green : Color.red);
    }

    void HandleWallSlide()
    {
        if (isTouchingWall && !isGrounded)
        {
            // Start wall sliding
            isWallSliding = true;
            anim.SetBool(slideHash, true);
            canMove = false;
            canDash = false;

            // Wall jump
            if (Input.GetButtonDown("Jump"))
            {
                WallJump();
            }
        }
        else
        {
            // Stop wall sliding
            isWallSliding = false;
            anim.SetBool(slideHash, false);
            canMove = true;
            canDash = true;
        }
    }

    void WallJump()
    {
        if (Physics.Raycast(wallCheck.position, transform.forward, out RaycastHit hit, wallCheckDistance, wallLayer))
        {
            Vector3 wallNormal = hit.normal;
            Vector3 wallJumpDirection = (wallNormal + Vector3.up).normalized;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(wallJumpDirection * jumpForce, ForceMode.VelocityChange);

            // Flip facing direction after wall jump
            moveDir *= -1;
            if (rb.linearVelocity.x != 0)
                transform.localScale = new Vector3(Mathf.Sign(rb.linearVelocity.x), transform.localScale.y, transform.localScale.z);

            isWallSliding = false;
            anim.SetBool(slideHash, false);
            canMove = true;
            canDash = true;
        }
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            if (isRunning)
                StartCoroutine(LongJumpWithDelay());
            else
                StartCoroutine(JumpWithDelay());
        }
    }

    void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt) && canDash && !isDashing)
        {
            StartCoroutine(SideDash());
        }
    }

    // ---------------------------
    //  MOVEMENT LOGIC
    // ---------------------------
    void Move()
    {
        if (!canMove || isDashing) return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveInput = new Vector3(horizontal, 0f, vertical).normalized;

        if (moveInput.magnitude >= 0.1f)
        {
            // Rotate player toward movement direction (relative to camera)
            float targetAngle = Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);

            // Move in direction
            moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            // Determine speed
            float speed = isRunning ? runSpeed : moveSpeed;
            if (!isGrounded) speed *= airControl;

            // Apply movement
            Vector3 targetVelocity = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.z * speed);
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, 0.15f);

            Debug.Log("Moving with speed: " + speed);
        }
        else if (isGrounded)
        {
            // Stop horizontal movement when idle
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }

        // Update animation speed parameter
        float speedPercent = moveInput.magnitude * (isRunning ? 1.5f : 1f);
        anim.SetFloat(speedHash, speedPercent, 0.05f, Time.deltaTime);
    }

    // ---------------------------
    //  COROUTINES
    // ---------------------------
    private System.Collections.IEnumerator JumpWithDelay()
    {
        canMove = false;
        anim.SetFloat(speedHash, 0f);
        anim.SetBool(preJumpHash, true);
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(jumpDelay);

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        canMove = true;
        anim.SetBool(preJumpHash, false);
    }

    private System.Collections.IEnumerator LongJumpWithDelay()
    {
        anim.SetBool(preJumpHash, true);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

        yield return new WaitForSeconds(0.5f);
        anim.SetBool(preJumpHash, false);
    }

    private System.Collections.IEnumerator SideDash()
    {
        isDashing = true;
        canDash = false;
        canMove = false;
        anim.SetBool(dashHash, true);

        yield return new WaitForSeconds(0.3f);

        Vector3 dashDir = transform.forward.normalized;
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            rb.linearVelocity = dashDir * dashForce + Vector3.up * rb.linearVelocity.y;
            elapsed += Time.deltaTime;
            yield return null;
        }

        isDashing = false;
        anim.SetBool(dashHash, false);
        canMove = true;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    // ---------------------------
    //  GIZMOS (for debugging)
    // ---------------------------
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + transform.forward * wallCheckDistance);
        }
    }
}
