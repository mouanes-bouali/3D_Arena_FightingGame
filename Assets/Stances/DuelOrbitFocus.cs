using UnityEngine;
using Unity.Cinemachine;

public class DualCharacterFraming : MonoBehaviour
{
    public Transform player;
    public Transform enemy;
    public CinemachineCamera cinemachineCamera;
    
    [Header("Camera Settings")]
    public float rotationSpeed = 3f;
    public float normalHorizontalValue = 0f;
    public float switchHorizontalValue = -150f; // The value you found that works

    private void LateUpdate()
    {
        if (player == null || enemy == null || cinemachineCamera == null) return;

        Vector3 playerToEnemy = enemy.position - player.position;
        Vector3 currentCameraDir = cinemachineCamera.transform.forward;
        
        float dot = Vector3.Dot(playerToEnemy.normalized, currentCameraDir);
        
        // Just switch between the two horizontal values you know work
        if (dot > 0.3f) 
        {
            // Switch to the "behind enemy" view
            ApplyHorizontalValue(switchHorizontalValue);
        }
        else
        {
            // Return to normal view
            ApplyHorizontalValue(normalHorizontalValue);
        }
    }

    void ApplyHorizontalValue(float targetValue)
    {
        // Simple direct rotation
        Vector3 currentEuler = cinemachineCamera.transform.eulerAngles;
        float newY = Mathf.LerpAngle(currentEuler.y, targetValue, Time.deltaTime * rotationSpeed);
        cinemachineCamera.transform.eulerAngles = new Vector3(currentEuler.x, newY, currentEuler.z);
    }
}