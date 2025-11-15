using UnityEngine;
using System;
using Unity.VisualScripting;


[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class StanceVisualizer : MonoBehaviour
{
    public enum StanceType { Short, Wide, Long }

    [Header("Stance Settings")]
    public StanceType currentStance;

    [Header("Visual Settings")]
    [Range(3, 100)] public int segments = 30;
    public Material coneMaterial;
    public Transform cameraTransform;
    [Range(1f, 20f)] public float rotationSmoothness = 10f;

    private Mesh coneMesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;
    private Stances stances;
    private float lastRange;
    private float lastAngle;
    private StanceType lastStance;
  [SerializeField] private Combat combat;


        private void Awake() 
    {
        Setup();
       
    }
    private void Update()
    {
        HandleInput();
        UpdateConeShapeIfNeeded();
        RotateTowardCamera();
    }

    private void Setup()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        meshCollider = GetComponent<MeshCollider>();

        if (coneMesh == null)
        {
            coneMesh = new Mesh { name = "ConeMesh" };
            meshFilter.sharedMesh = coneMesh;
        }

        if (coneMaterial != null)
        {
            meshRenderer.sharedMaterial = coneMaterial;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }

        if (meshCollider != null)
        {
            meshCollider.sharedMesh = coneMesh;
            meshCollider.convex = true;  // Must be convex for trigger use
            meshCollider.isTrigger = true;
        }
    }
    void LateUpdate()
{
    // Keep world-space rotation matching camera
    transform.rotation = Quaternion.Euler(0, cameraTransform.eulerAngles.y, 0);
}

    private void HandleInput()
    {
        switch (Input.inputString)
        {
            case "1": currentStance = StanceType.Short;
              combat.att = "Attack1";
              combat.delay = 0.5f;
             
                break;
            case "2": currentStance = StanceType.Wide;
            combat.att = "Attack2";
            combat.delay = 1.0f;
                break;
            case "3": currentStance = StanceType.Long;
                combat.att = "Attack3";
                combat.delay = 1.5f;
                break;
        }
    }

    private void RotateTowardCamera()
    {
        if (cameraTransform == null) return;

        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        if (camForward.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(camForward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSmoothness);
    }

    private void UpdateConeShapeIfNeeded()
    {
        (float range, float angle) = GetStanceSettings(currentStance);

        // Only rebuild if stance or size changed
        if (currentStance != lastStance || !Mathf.Approximately(range, lastRange) || !Mathf.Approximately(angle, lastAngle))
        {
            GenerateCone(range, angle);
            UpdateCollider();

            lastRange = range;
            lastAngle = angle;
            lastStance = currentStance;
        }
    }
    
    private (float range, float angle) GetStanceSettings(StanceType stance)
    {
        return stance switch
        {
            StanceType.Short => (3f, 80f),
            StanceType.Wide => (5f, 140f),
            StanceType.Long => (10f, 10f),
            _ => (5f, 60f)
        };
    }

    private void GenerateCone(float range, float angle)
    {
        if (coneMesh == null) return;

        int vertexCount = segments + 2;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;
        float halfAngle = angle * 0.5f;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = Mathf.Lerp(-halfAngle, halfAngle, (float)i / segments);
            float rad = currentAngle * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad) * range, 0f, Mathf.Cos(rad) * range);
        }

        for (int i = 0; i < segments; i++)
        {
            int baseIndex = i * 3;
            triangles[baseIndex] = 0;
            triangles[baseIndex + 1] = i + 1;
            triangles[baseIndex + 2] = i + 2;
        }

        coneMesh.Clear();
        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        coneMesh.RecalculateNormals();
    }

    private void UpdateCollider()
    {
        if (meshCollider == null) return;
         StanceChecker checker = GetComponent<StanceChecker>();
        if (checker != null)
        {
            checker.ForceTriggerExit();
        }

        // Reassign mesh to force Unity to refresh collider bounds
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = coneMesh;
         meshCollider.enabled = false;
    meshCollider.enabled = true;
    }

    public void ChangeColor(Color newColor)
    {
        if (meshRenderer != null && meshRenderer.sharedMaterial != null)
            meshRenderer.sharedMaterial.color = newColor;
    }
}
