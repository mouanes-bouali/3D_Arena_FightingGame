using UnityEngine;

public enum MoveState 
{ 
    Idle, 
    Walking, 
    Running, 
    Jumping, 
    Falling, 
    Dashing, 
    Stoped  // Note: typo? "Stopped" would be better
}

public interface IMovable
{
    // Property
    MoveState MoveState { get; }

    // Movement decisions (return bool = success, out param = movement vector)
    bool TryMove(Vector3 direction, bool isRunning, out Vector3 movementDelta);
    bool TryJump();
    bool TryDash(Vector3 direction, out Vector3 dashVelocity);

    // State control
    void StopMovement();
    void ResumeMovement();
}
