using UnityEngine;

public class FreeLookCameraMode : CameraMode
{
    private Transform cameraTransform;
    
    public override string ModeName => "FreeLook";
    
    public FreeLookCameraMode(Transform camera)
    {
        cameraTransform = camera;
    }
    
    public override Vector3 GetMovementDirection(Vector2 input, Transform player, Transform cameraTransform)
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();
        
        return (forward * input.y + right * input.x).normalized;
    }
    
   public override Quaternion GetTargetRotation(Vector3 playerPos, Vector2 input, Transform enemy)
{
    // No input — don't rotate
    if (input.magnitude < 0.1f)
        return Quaternion.identity;

    // Get movement direction relative to camera
    Vector3 forward = cameraTransform.forward;
    Vector3 right   = cameraTransform.right;

    forward.y = 0;
    right.y   = 0;
    forward.Normalize();
    right.Normalize();

    Vector3 moveDirection = (forward * input.y + right * input.x).normalized;

    // Return rotation facing that direction
    return Quaternion.LookRotation(moveDirection);
}
}