using UnityEngine;

public interface ICameraManager
{
    CameraMode ActiveMode { get; }
    Transform  GetEnemy();
    void       ToggleLockOn();
}