using UnityEngine;

/// <summary>
/// Ground move and run: one responsibility. No Unity lifecycle; used by PlayerMovmentController.
/// </summary>
public class MoveLogic
{
    public float moveSpeed = 5f;
    public float runSpeedMultiplier = 2f;

    public bool isGrounded { get; set; }
    private bool _isRunning;
    private bool _wantsToRun;
    private float _smoothedStrafeDirection;
    private const float DirectionSmoothing = 5f;

    public bool TryMove(Vector3 worldDirection, bool runHeld, out Vector3 movementDelta)
    {
        _wantsToRun = runHeld;
        if (isGrounded) _isRunning = _wantsToRun;
        else if (!_wantsToRun) _isRunning = false;

        float mult = _isRunning ? runSpeedMultiplier : 1f;
        movementDelta = worldDirection * (moveSpeed * mult) * Time.deltaTime;
        return worldDirection.magnitude > 0.1f;
    }

    public float CalculateStrafeDirection(Vector2 moveAxis)
    {
        float target = 0f;
        if (moveAxis.magnitude > 0.1f)
            target = Mathf.Abs(moveAxis.x) > Mathf.Abs(moveAxis.y) ? moveAxis.x : moveAxis.y * 0.5f;
        _smoothedStrafeDirection = Mathf.Lerp(_smoothedStrafeDirection, target, Time.deltaTime * DirectionSmoothing);
        return _smoothedStrafeDirection;
    }
}
