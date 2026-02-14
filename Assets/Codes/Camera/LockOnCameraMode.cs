using UnityEngine;

public class LockOnCameraMode : CameraMode
{
    private Transform cameraTransform;
    private Transform currentEnemy;
    
    public override string ModeName => "LockOn";
    
    public LockOnCameraMode(Transform camera)
    {
        cameraTransform = camera;
    }
    
    public void SetEnemy(Transform enemy)
    {
        currentEnemy = enemy;
    }
    
    public override Vector3 GetMovementDirection(Vector2 input, Transform player, Transform cameraTransform)
    {
        if (currentEnemy == null)
            return Vector3.zero;
        
        // Strafe movement relative to enemy
        Vector3 toEnemy = (currentEnemy.position - player.position).normalized;
        toEnemy.y = 0;
        
        Vector3 right = Vector3.Cross(Vector3.up, toEnemy);
        
        return (toEnemy * input.y + right * input.x).normalized;
    }
    
    public override Quaternion GetTargetRotation(Vector3 playerPos, Vector2 input, Transform enemy)
    {
        if (enemy == null)
            return Quaternion.identity;
        
        // Always face enemy
        Vector3 dirToEnemy = enemy.position - playerPos;
        dirToEnemy.y = 0;
        
        if (dirToEnemy.sqrMagnitude > 0.01f)
        {
            return Quaternion.LookRotation(dirToEnemy);
        }
        
        return Quaternion.identity;
    }
}