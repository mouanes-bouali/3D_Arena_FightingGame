using UnityEngine;

public abstract class CameraMode
{
    public abstract string ModeName { get; }
    
    // Get movement direction based on input
    public abstract Vector3 GetMovementDirection(Vector2 input, Transform player, Transform cameraTransform);
    
    // Get target rotation for player
    public abstract Quaternion GetTargetRotation(Vector3 playerPos, Vector2 input, Transform enemy);
}