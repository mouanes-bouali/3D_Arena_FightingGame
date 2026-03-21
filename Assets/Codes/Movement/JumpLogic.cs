using UnityEngine;

/// <summary>
/// Jump and vertical movement: one responsibility. No Unity lifecycle; used by PlayerMovmentController.
/// </summary>
public class JumpLogic
{
    public float jumpForce = 20f;
    public float fallSpeed = 0.2f;

    public bool isGrounded { get; set; }
    private int _jumpsUsed;
    private float _verticalVel;

    public bool TryJump()
    {
        if (isGrounded)
        {
            _verticalVel = jumpForce;
            _jumpsUsed = 1;
            return true;
        }
        if (_jumpsUsed < 2)
        {
            _verticalVel = jumpForce;
            _jumpsUsed++;
            return true;
        }
        return false;
    }

    public Vector3 UpdateVerticalMovement()
    {
        if (isGrounded)
        {
            _jumpsUsed = 0;
            if (_verticalVel < 0) _verticalVel = 0f;
        }
        else
        {
            _verticalVel -= fallSpeed * Time.deltaTime;
            _verticalVel -= 1f;
        }
        return new Vector3(0, _verticalVel * fallSpeed * Time.deltaTime, 0);
    }
}
