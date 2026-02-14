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
        // In free look, player rotates with movement
        // This is handled in PlayerController by facing movement direction
        return Quaternion.identity;
    }
}