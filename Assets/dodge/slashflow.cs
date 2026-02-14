using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SlashTrigger : MonoBehaviour
{
    [Header("Sword References")]
    public Transform swordBase;    // Hilt/base of sword
    public Transform swordTip;     // Tip of sword
    
    [Header("Slash Visual")]
    public GameObject slashPrefab; // Assign a 3D slash prefab (plane/quad with shader)
    public float slashDuration = 0.3f;
    public float slashWidth = 1.5f;
    public float slashHeight = 0.2f;
    public Color slashColor = new Color(1f, 0.3f, 0.3f, 0.8f);
    public AnimationCurve opacityCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0.8f, 1, 1.2f);
    
    [Header("Trail Effect")]
    public bool useTrail = true;
    public TrailRenderer trailPrefab;
    public float trailDuration = 0.2f;
    
    [Header("Collision Settings")]
    public float hitRadius = 0.3f;
    public int hitForce = 500;
    public LayerMask hitLayer;
    
    [Header("Debug")]
    public bool showDebugGizmos = true;
    public Color gizmoColor = new Color(1f, 0.3f, 0.3f, 0.3f);
    
    private bool isSlashing = false;
    private List<GameObject> activeSlashMeshes = new List<GameObject>();
    private HashSet<GameObject> hitObjects = new HashSet<GameObject>();
    
    void Start()
    {
        // Create slash prefab if not assigned
        if (slashPrefab == null)
        {
            slashPrefab = CreateDefaultSlashPrefab();
        }
    }
    
    /// <summary>
    /// Call this from animation event or code to trigger slash
    /// </summary>
    public void TriggerSlash()
    {
        
         Debug.Log("Slash triggered!");
            StartCoroutine(PerformSlash());
        
    }
    
    IEnumerator PerformSlash()
    {
        isSlashing = true;
        hitObjects.Clear();
        
        Vector3 startPos = swordBase.position;
        Vector3 endPos = swordTip.position;
        Vector3 direction = (endPos - startPos).normalized;
        Vector3 slashCenter = (startPos + endPos) * 0.5f;
        Vector3 slashNormal = transform.right; // Adjust based on your sword orientation
        
        // Calculate slash arc
        Vector3 arcMid = startPos + (endPos - startPos) * 0.5f + transform.up * 0.5f;
        
        // Create visual effect
        GameObject slashMesh = CreateSlashVisual(arcMid, direction, slashNormal);
        
        float elapsed = 0f;
        
        while (elapsed < slashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slashDuration;
            float easedT = Mathf.SmoothStep(0, 1, t);
            
            // Update slash visual
            if (slashMesh != null)
            {
                // Fade out
                var renderers = slashMesh.GetComponentsInChildren<Renderer>();
                foreach (var renderer in renderers)
                {
                    Color color = slashColor;
                    color.a = opacityCurve.Evaluate(t);
                    renderer.material.color = color;
                    renderer.material.SetColor("_TintColor", color);
                }
                
                // Scale up
                float scale = scaleCurve.Evaluate(t);
                slashMesh.transform.localScale = new Vector3(scale, scale, 1f);
            }
            
            // Collision detection - Continuous sweep along arc
            CheckSlashCollisionArc(startPos, arcMid, endPos);
            
            // Trail effect
            if (useTrail && trailPrefab != null && t < 0.8f)
            {
                CreateTrailSegment(Vector3.Lerp(startPos, arcMid, t));
            }
            
            yield return null;
        }
        
        // Cleanup
        if (slashMesh != null)
            Destroy(slashMesh, 0.5f);
        
        isSlashing = false;
    }
    
    GameObject CreateSlashVisual(Vector3 position, Vector3 direction, Vector3 normal)
    {
        // Instantiate and position the slash mesh
        GameObject slash = Instantiate(slashPrefab, position, Quaternion.identity);
        
        // Rotate to face the direction of slash
        slash.transform.rotation = Quaternion.LookRotation(direction, normal);
        
        // Scale based on slash length
        float length = Vector3.Distance(swordBase.position, swordTip.position);
        slash.transform.localScale = new Vector3(length * 0.8f, slashWidth, slashHeight);
        
        activeSlashMeshes.Add(slash);
        return slash;
    }
    
    void CheckSlashCollisionArc(Vector3 start, Vector3 middle, Vector3 end)
    {
        // Check multiple points along curved path
        int samples = 10;
        
        for (int i = 0; i < samples; i++)
        {
            float t = i / (float)(samples - 1);
            
            // Quadratic bezier for arc
            Vector3 point = CalculateBezierPoint(t, start, middle, end);
            
            // Capsule cast from previous point to current point
            Vector3 prevPoint = i > 0 ? 
                CalculateBezierPoint((i - 1) / (float)(samples - 1), start, middle, end) : 
                point;
            
            Vector3 castDirection = (point - prevPoint).normalized;
            float castDistance = Vector3.Distance(prevPoint, point);
            
            if (castDistance < 0.01f) continue;
            
            // Perform sphere cast
            RaycastHit[] hits = Physics.SphereCastAll(
                prevPoint, 
                hitRadius, 
                castDirection, 
                castDistance, 
                hitLayer
            );
            
            foreach (RaycastHit hit in hits)
            {
                ProcessHit(hit.collider.gameObject, hit.point);
            }
        }
    }
    
    Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        
        Vector3 point = uu * p0;
        point += 2 * u * t * p1;
        point += tt * p2;
        
        return point;
    }
    
    void ProcessHit(GameObject hitObject, Vector3 hitPoint)
    {
        // Prevent hitting the same object multiple times
        if (hitObjects.Contains(hitObject))
            return;
            
        hitObjects.Add(hitObject);
        
        // Try to get ChamplooFlowController
        ChamplooFlowController controller = hitObject.GetComponent<ChamplooFlowController>();
        
        if (controller != null)
        {
            // Trigger dodge!
            controller.TriggerDodgeFromSlash(hitPoint);
            
            // Add impact effect
            CreateHitEffect(hitPoint);
        }
        
        // Add physics force
        Rigidbody rb = hitObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 forceDirection = (hitPoint - swordBase.position).normalized;
            forceDirection.y = 0.5f;
            rb.AddForceAtPosition(forceDirection * hitForce, hitPoint);
        }
    }
    
    void CreateHitEffect(Vector3 position)
    {
        // Simple hit effect - you can expand this
        GameObject hitEffect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hitEffect.transform.position = position;
        hitEffect.transform.localScale = Vector3.one * 0.2f;
        hitEffect.GetComponent<Renderer>().material.color = Color.white;
        Destroy(hitEffect, 0.1f);
    }
    
    void CreateTrailSegment(Vector3 position)
    {
        if (trailPrefab == null) return;
        
        TrailRenderer trail = Instantiate(trailPrefab, position, Quaternion.identity);
        trail.time = trailDuration;
        trail.startColor = slashColor;
        trail.endColor = new Color(slashColor.r, slashColor.g, slashColor.b, 0);
        Destroy(trail.gameObject, trailDuration + 0.1f);
    }
    
    GameObject CreateDefaultSlashPrefab()
    {
        // Create a default slash mesh if none assigned
        GameObject defaultSlash = GameObject.CreatePrimitive(PrimitiveType.Quad);
        defaultSlash.name = "DefaultSlashMesh";
        
        // Create material
        Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.color = slashColor;
        mat.renderQueue = 3000;
        
        // Add to quad
        defaultSlash.GetComponent<Renderer>().material = mat;
        
        // Make it face camera
        var billboard = defaultSlash.AddComponent<Billboard>();
        
        return defaultSlash;
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos || swordBase == null || swordTip == null)
            return;
            
        Gizmos.color = gizmoColor;
        
        // Draw slash arc
        Vector3 start = swordBase.position;
        Vector3 end = swordTip.position;
        Vector3 mid = start + (end - start) * 0.5f + transform.up * 0.5f;
        
        // Draw curved path
        int segments = 20;
        Vector3 prevPoint = start;
        
        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 point = CalculateBezierPoint(t, start, mid, end);
            
            // Draw path
            Gizmos.DrawLine(prevPoint, point);
            
            // Draw hit radius spheres
            Gizmos.DrawWireSphere(point, hitRadius);
            
            prevPoint = point;
        }
        
        // Draw sword line
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(swordBase.position, swordTip.position);
    }
}

// Helper component for billboard effect
public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main != null)
            transform.LookAt(transform.position + Camera.main.transform.forward);
    }
}