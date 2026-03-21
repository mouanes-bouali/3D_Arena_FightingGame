using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
public enum CameraModeType
{
    FreeLook,
    LockOn,
    Cinematic
}

public class PlayerCameraManager : MonoBehaviour,ICameraManager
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
   public float shakeDuration =0.2f;
   public float shakeIntensity=0.8f;
    void Awake()
    {
        // Ensure event listeners are set up after scene reload
        CharacterEvents.OnHitColider += startshake;
        CharacterEvents.OnParry += startshakeParry;
        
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

        ActivateMode(CameraModeType.LockOn);
    }

    void OnDestroy()
    {
        // Unsubscribe from events to prevent memory leaks
        CharacterEvents.OnHitColider -= startshake;
        CharacterEvents.OnParry -= startshakeParry;
    }

    void Start()
    {
        // Start method remains for any start-specific initialization
    }

    public void ToggleLockOn()
    {
        Debug.Log("Toggling Lock-On");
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
void startshakeParry(GameObject gameObject1) =>ShakeCamera(shakeIntensity,shakeDuration);
    void startshake(GameObject gameObject,GameObject gameObject1) =>ShakeCamera(shakeIntensity,shakeDuration);
    public void ShakeCamera(float intensity, float duration)
{
    StartCoroutine(Shake(intensity, duration));
}
public CinemachineCamera GetActiveCamera()
{
    return cameraRegistry[currentMode].GetComponent<CinemachineCamera>();
}
public IEnumerator Shake( float magnitude,float duration)
{
    var perlin = this.GetActiveCamera()
                 .GetCinemachineComponent(CinemachineCore.Stage.Noise)
                 as CinemachineBasicMultiChannelPerlin;

    if (perlin == null)
    {
        Debug.LogWarning("No noise profile on active camera");
        yield break;
    }

    perlin.AmplitudeGain = magnitude;
    yield return new WaitForSeconds(duration);
    perlin.AmplitudeGain = 0f;
}
}
