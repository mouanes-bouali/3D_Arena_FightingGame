using System.Collections.Generic;
using UnityEngine;
public enum CameraModeType
{
    FreeLook,
    LockOn,
    Cinematic
}

public class CameraSystem : MonoBehaviour
{
    [Header("Camera Objects")]
    [SerializeField] private List<GameObject> cameraObjects;

    [SerializeField] private List<CameraModeType> cameraTypes;

    [Header("Enemy Reference")]
    [SerializeField] private Transform enemy;

    private Dictionary<CameraModeType, CameraMode> modeRegistry
        = new Dictionary<CameraModeType, CameraMode>();

    private Dictionary<CameraModeType, GameObject> cameraRegistry
        = new Dictionary<CameraModeType, GameObject>();

    private CameraMode activeMode;
    private CameraModeType currentMode;

    public CameraMode ActiveMode => activeMode;

    void Start()
    {
        if (cameraObjects.Count != cameraTypes.Count)
        {
            Debug.LogError("Camera objects and camera types count mismatch!");
            return;
        }

        for (int i = 0; i < cameraObjects.Count; i++)
        {
            var type = cameraTypes[i];
            var camObj = cameraObjects[i];

            CameraMode mode = CreateMode(type, camObj.transform);

            if (mode != null)
            {
                modeRegistry[type] = mode;
                cameraRegistry[type] = camObj;
                camObj.SetActive(false);
            }
        }

        ActivateMode(CameraModeType.FreeLook);
    }

    public void ToggleLockOn()
    {
        if (currentMode == CameraModeType.LockOn)
            ActivateMode(CameraModeType.FreeLook);
        else
            ActivateMode(CameraModeType.LockOn);
    }

    private void ActivateMode(CameraModeType type)
    {
        if (!modeRegistry.ContainsKey(type))
            return;

        foreach (var cam in cameraRegistry.Values)
            cam.SetActive(false);

        cameraRegistry[type].SetActive(true);
        activeMode = modeRegistry[type];
        currentMode = type;
    }

    private CameraMode CreateMode(CameraModeType type, Transform camTransform)
    {
        switch (type)
        {
            case CameraModeType.FreeLook:
                return new FreeLookCameraMode(camTransform);

            case CameraModeType.LockOn:
                var lockMode = new LockOnCameraMode(camTransform);
                lockMode.SetEnemy(enemy);
                return lockMode;

            case CameraModeType.Cinematic:
                return null;

            default:
                return null;
        }
    }

    public Transform GetEnemy() => enemy;
}
