using Unity.Cinemachine;
using UnityEngine;

public class CinematicCameraMode : CameraMode
{
    public CinematicCameraMode()
    {
    }

    public override string ModeName => throw new System.NotImplementedException();

    public override Vector3 GetMovementDirection(Vector2 input, Transform player, Transform cameraTransform)
    {
        throw new System.NotImplementedException();
    }

    public override Quaternion GetTargetRotation(Vector3 playerPos, Vector2 input, Transform enemy)
    {
        throw new System.NotImplementedException();
    }
}
