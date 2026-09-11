using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovmentController : MonoBehaviour
{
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

    [Header("Visual Effects")]
    [SerializeField] private Dash dashVisuals;

    private CharacterController controller;
    private IInputHandler inputHandler;
    private float cameracoldown;
    private float speedOverride = 1f;
    private bool lockon=true;

    private MoveLogic moveLogic;
    private DashLogic dashLogic;
    private JumpLogic jumpLogic;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        moveLogic = new MoveLogic { moveSpeed = moveSpeed, runSpeedMultiplier = runSpeedMultiplier };
        dashLogic = new DashLogic { dashSpeed = dashSpeed, dashDuration = dashDuration, dashCooldown = dashCooldown };
        jumpLogic = new JumpLogic { jumpForce = jumpForce, fallSpeed = fallSpeed };
        
        // Subscribe to events
        SubscribeToEvents();
    }

    void OnEnable()
    {
        // Only subscribe if not already subscribed (prevent duplicates on restart)
        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        // Currently no events need subscription in PlayerMovmentMono
        // Jump is handled directly in Update() via input
        // Movement events are raised directly in Update()
        // No subscription management needed for this component
    }

    public void SetCamera(ICameraManager cam) => cameraSystem = cam;

    void Update()
    {
        bool grounded = controller.isGrounded;
        moveLogic.isGrounded = grounded;
        jumpLogic.isGrounded = grounded;

        PlayerInputData input = inputHandler.ConsumeInput();

        dashLogic.Update(Time.deltaTime);

        Transform camTransform = cameraSystem is BotCameraManager ? transform : Camera.main.transform;
        ActionChecker.Run(gameObject, !lockon);

        if (input.lockOnPressed && cameracoldown <= 0f)
        { 
            lockon = !lockon;
            if (cameraSystem != null) cameraSystem.ToggleLockOn();
            CharacterEvents.RaiseCameraModeFree(gameObject, lockon);
            cameracoldown = 2.4f;
        }
        cameracoldown -= Time.deltaTime;

        if (ActionChecker.CheckCanMove(gameObject))
        {
            Vector3 worldDirection = cameraSystem.ActiveMode.GetMovementDirection(input.moveAxis, transform, camTransform);

            if (moveLogic.TryMove(worldDirection, input.runHeld && ActionChecker.CheckCanRun(gameObject), out Vector3 movementDelta))
            {
                controller.Move(movementDelta);
                float animMagnitude = input.moveAxis.magnitude * (input.runHeld ? runSpeedMultiplier : 1f);
                CharacterEvents.RaiseMoveBlend(gameObject, animMagnitude);
            }
            else
            {
                CharacterEvents.RaiseMoveStopped(gameObject);
            }

            float strafeDir = moveLogic.CalculateStrafeDirection(input.moveAxis);
            CharacterEvents.RaiseStrafeBlend(gameObject, strafeDir);
        }

        if (ActionChecker.CheckCanMove(gameObject))
        {
            Quaternion targetRotation = cameraSystem.ActiveMode.GetTargetRotation(transform.position, input.moveAxis, cameraSystem.GetEnemy());
            if (targetRotation != Quaternion.identity)
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
        }

        if (input.jumpPressed && jumpLogic.TryJump())
            CharacterEvents.RaiseJump(gameObject);

        if (input.dashPressed && dashLogic.CanDash() && ActionChecker.CheckCanDash(gameObject))
        {
            Vector3 dashDir = cameraSystem.ActiveMode.GetMovementDirection(input.moveAxis, transform, Camera.main.transform);
            if (dashDir.magnitude < 0.1f) dashDir = transform.forward;

            if (dashLogic.TryDash(dashDir, out Vector3 dashVelocity))
            {
                var state = ActionState.All;
                state.OnDash();
                ActionChecker.SetState(gameObject, state);
                StartCoroutine(ApplyDash(dashVelocity));
                CharacterEvents.RaiseDash(gameObject);
            }
        }

        controller.Move(jumpLogic.UpdateVerticalMovement());
        CharacterEvents.RaiseGrounded(gameObject, grounded);
    }

    IEnumerator ApplyDash(Vector3 dashVelocity)
    {
        float elapsed = 0f;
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

    public void DisableMovement() => enabled = false;
    public void EnableMovement() => enabled = true;

    void OnDisable()
    {
        // Only raise move stopped event if the gameObject is still valid
        // This prevents null reference exceptions when components are being destroyed
        if (gameObject != null && gameObject.activeInHierarchy)
        {
            CharacterEvents.RaiseMoveStopped(gameObject);
        }
    }

    public void SetInput(IInputHandler input) => inputHandler = input;
    public void SetSpeedOverride(float multiplier) => speedOverride = multiplier;

    public void ApplyProfile(CharacterProfile profile)
    {
        moveSpeed = profile.moveSpeed;
        runSpeedMultiplier = profile.runSpeedMultiplier;
        dashSpeed = profile.dashSpeed;
        dashDuration = profile.dashDuration;
        dashCooldown = profile.dashCooldown;
        jumpForce = profile.jumpForce;
        fallSpeed = profile.fallSpeed;
        rotationSpeed = profile.rotationSpeed;
        inputHandler = profile.inputHandler;

        if (moveLogic != null)
        {
            moveLogic.moveSpeed = moveSpeed;
            moveLogic.runSpeedMultiplier = runSpeedMultiplier;
        }
        if (dashLogic != null)
        {
            dashLogic.dashSpeed = dashSpeed;
            dashLogic.dashDuration = dashDuration;
            dashLogic.dashCooldown = dashCooldown;
        }
        if (jumpLogic != null)
        {
            jumpLogic.jumpForce = jumpForce;
            jumpLogic.fallSpeed = fallSpeed;
        }
    }
}
