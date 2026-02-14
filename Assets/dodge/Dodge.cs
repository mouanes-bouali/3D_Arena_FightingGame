using System.Collections;
using UnityEngine;

public class ChamplooFlowController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform swordTip;
    public Transform player;
    private Dash glitchScript;
    
    [Header("Rhythm")]
    public float tempo = 2f;
    public float rhythmIntensity = 1f;
    
    [Header("Bones")]
    public BoneFlow[] bones;
    
    [Header("Dodge Settings")]
    public float triggerDistance = 0.8f;
    public float holdDuration = 0.5f;
    public float blendBackTime = 0.2f;
    public float dodgeCooldown = 0.3f;
    
    private bool dodgeActive = false;
    private Vector3 dodgeDir;
    private Vector3 threatPositionOverride;
    private float lastDodgeTime;
    
    void Start()
    { glitchScript = GetComponent<Dash>();
        foreach (var b in bones)
            b.Initialize();
    }
    
    void LateUpdate()
    {
        if (!swordTip || dodgeActive) return;
        
        // Check sword tip proximity
        if (Vector3.Distance(transform.position, swordTip.position) < triggerDistance)
        {
            TriggerDodge(swordTip.position);
        }
    }
    
    /// <summary>
    /// Called externally by SlashTrigger
    /// </summary>
    public void TriggerDodgeFromSlash(Vector3 slashPosition)
    {
        TriggerDodge(slashPosition);
    }
    
    void TriggerDodge(Vector3 threatPosition)
    {
        // Cooldown check
        if (Time.time - lastDodgeTime < dodgeCooldown)
            return;
        
        if (dodgeActive)
            return;
        
        threatPositionOverride = threatPosition;
        lastDodgeTime = Time.time;
        StartCoroutine(DoDodge());
    }
    
    IEnumerator DoDodge()
    { 
        dodgeActive = true;
        glitchScript.SpawnDashHologram();
        // 1️⃣ Disable Animator
        animator.enabled = false;
        
        // 2️⃣ Determine dodge direction
        Vector3 threatPos = threatPositionOverride != Vector3.zero 
            ? threatPositionOverride 
            : swordTip.position;
            
        Vector3 swordDir = (threatPos - transform.position).normalized;
        dodgeDir = Vector3.Cross(Vector3.up, swordDir).normalized;
        
        // Reset override
        threatPositionOverride = Vector3.zero;
        
        // Move player
        if (player != null)
            player.position = transform.position + dodgeDir * 0.5f;
        
        if (Random.value > 0.5f)
            dodgeDir = -dodgeDir;
        
        // 3️⃣ Compute rhythm
        float rhythm = Mathf.Abs(Mathf.Sin(Time.time * tempo)) * rhythmIntensity;
        
        // 4️⃣ Commit all bones to pose
        foreach (var b in bones)
            b.Commit(dodgeDir, rhythm);
        
        // 5️⃣ Hold the pose
        float timer = 0f;
        while (timer < holdDuration)
        {
            timer += Time.deltaTime;
            foreach (var b in bones)
                b.Apply();
            yield return null;
        }
        
        // 6️⃣ Blend back
        float blendTimer = 0f;
        while (blendTimer < blendBackTime)
        {
            blendTimer += Time.deltaTime;
            foreach (var b in bones)
                b.Reset();
            yield return null;
        }
        
        // 7️⃣ Re-enable Animator
        animator.enabled = true;
        dodgeActive = false;
    }
    
    void OnDrawGizmosSelected()
    {
        if (!swordTip) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(swordTip.position, triggerDistance);
    }
}