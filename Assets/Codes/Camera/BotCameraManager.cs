using UnityEngine;

public class BotCameraManager : MonoBehaviour, ICameraManager
{
    public Transform  target;
    private bool       isLockedOn;

    private CameraMode freeLookMode;
    private CameraMode lockOnMode;

    public CameraMode ActiveMode { get; private set; }

     void Start()
    {
        

        // FreeLookMode uses cameraTransform for forward/right
        // bot has no camera — use own transform as fake camera
        freeLookMode = new FreeLookCameraMode(transform);

        // LockOnMode uses enemy transform — pass player
        var lockOn = new LockOnCameraMode(transform);
        lockOn.SetEnemy(target);
        lockOnMode = lockOn;

        // bot starts locked on — always faces player
        ActiveMode = lockOnMode;
        isLockedOn = true;
    }

    public Transform GetEnemy() => target;

    public void ToggleLockOn()
    {
        isLockedOn = !isLockedOn;
        ActiveMode = isLockedOn ? lockOnMode : freeLookMode;
    }

    void Update()
    {
        if (target == null) return;

        // rotate bot transform to face player
        // this makes FreeLookMode work correctly too
        // since it uses this transform as fake camera
        Vector3 dir = (target.position - transform.position);
        dir.y = 0;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);
    }
}