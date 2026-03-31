using UnityEngine;

/// <summary>
/// Dash state and cooldown: one responsibility. No Unity lifecycle; used by PlayerMovmentController.
/// </summary>
public class DashLogic
{
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private bool _canDash = true;
    private bool _isDashing;
    private float _dashStartTime;
    private float _lastDashTime;

    public bool IsDashing => _isDashing;
    public bool CanDash() => _canDash && !_isDashing;

    public bool TryDash(Vector3 direction, out Vector3 dashVelocity)
    {
        dashVelocity = Vector3.zero;
        if (!CanDash()) return false;

        _isDashing = true;
        _canDash = false;
        Vector3 d = direction.normalized;
        d.y = 0;
        _dashStartTime = Time.time;
        dashVelocity = d * dashSpeed;
        return true;
    }

    public void Update(float deltaTime)
    {
        if (_isDashing && Time.time >= _dashStartTime + dashDuration)
        {
            _isDashing = false;
            _lastDashTime = Time.time;
        }
        if (!_canDash && Time.time >= _lastDashTime + dashCooldown)
            _canDash = true;
    }
}
