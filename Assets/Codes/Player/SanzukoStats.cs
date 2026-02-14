using UnityEngine;

/// <summary>
/// ScriptableObject to hold Sanzuko's stats
/// Makes it easy to tweak values in the inspector and share between instances
/// </summary>
[CreateAssetMenu(fileName = "SanzukoStats", menuName = "Sanzukoo/Character Stats/Sanzuko")]
public class SanzukoStats : ScriptableObject
{
    [Header("Health")]
    public int maxHealth = 100;
    
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float runSpeedMultiplier = 2.0f;
    public float rotationSpeed = 0.1f;
    
    [Header("Jump")]
    public float jumpForce = 20f;
    public float fallSpeed = 0.2f;
    public int maxJumps = 2;
    
    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    
    [Header("Combat")]
    public float attackDamage = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 0.5f;
    
    [Header("Defense")]
    public float blockReduction = 0.5f;
    public float dodgeInvulnerabilityTime = 0.3f;
}
