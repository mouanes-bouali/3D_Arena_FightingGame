using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Dash : MonoBehaviour
{
    [Header("References")]
    public SkinnedMeshRenderer[] sourceRenderers;
    public Material hologramMaterial;

    [Header("Settings")]
    public float lifetime     = 0.4f;
    public int   maxHolograms = 5;
    public float hologramScale = 1.0f;
    private Queue<GameObject> pool = new Queue<GameObject>();

    // =====================================================================
    // INIT
    // =====================================================================
    private void Start()
    {
        for (int i = 0; i < maxHolograms; i++)
            pool.Enqueue(CreateHologram());

        CharacterEvents.OnDash += OnDashFired;
    }

    private void OnDisable()
    {
        CharacterEvents.OnDash -= OnDashFired;
    }

    // =====================================================================
    // EVENT HANDLER
    // =====================================================================
    private void OnDashFired(GameObject owner)
    {
        if (owner != gameObject) return;
        SpawnDashHologram();
    }

    // =====================================================================
    // SPAWN
    // =====================================================================
    public void SpawnDashHologram()
    {
        if (sourceRenderers == null || sourceRenderers.Length == 0) return;

        GameObject hologram = pool.Count > 0 ? pool.Dequeue() : CreateHologram();

        // Place container at world origin with no rotation, no scale
        // The baked meshes already contain world-space vertex positions
        hologram.transform.position   = Vector3.zero;
        hologram.transform.rotation   = Quaternion.identity;
        hologram.transform.localScale = Vector3.one;

        // Bake each renderer's current pose directly into world space
        var parts = hologram.GetComponentsInChildren<MeshFilter>();
        for (int i = 0; i < parts.Length && i < sourceRenderers.Length; i++)
        {
            if (sourceRenderers[i] == null) continue;

            Mesh baked = new Mesh();
            // BakeMesh bakes into local space of the SkinnedMeshRenderer
            // We convert to world space by transforming vertices manually
            sourceRenderers[i].BakeMesh(baked);

            // Transform vertices to world space
            Vector3 center = sourceRenderers[i].transform.position;
              Vector3[] verts = baked.vertices;
               for (int v = 0; v < verts.Length; v++)
          {
            Vector3 worldPos = sourceRenderers[i].transform.TransformPoint(verts[v]);
                 verts[v] = center + (worldPos - center) * hologramScale;
                  }
baked.vertices = verts;
baked.RecalculateBounds();

            parts[i].mesh = baked;
        }

        hologram.SetActive(true);
        StartCoroutine(FadeAndReturn(hologram));
    }

    // =====================================================================
    // CREATE — one container per hologram slot in the pool
    // =====================================================================
    private GameObject CreateHologram()
    {
        GameObject container = new GameObject("Hologram");
        container.SetActive(false);

        // One child MeshFilter+MeshRenderer per source renderer
        foreach (var source in sourceRenderers)
        {
            if (source == null) continue;

            GameObject part     = new GameObject(source.name);
            part.transform.SetParent(container.transform);
            // No position/rotation/scale — verts are already in world space
            part.transform.localPosition = Vector3.zero;
            part.transform.localRotation = Quaternion.identity;
            part.transform.localScale    = Vector3.one;

            part.AddComponent<MeshFilter>();
            var mr      = part.AddComponent<MeshRenderer>();
            mr.material = hologramMaterial != null
                ? new Material(hologramMaterial)
                : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        }

        return container;
    }

    // =====================================================================
    // FADE — alpha 1 to 0 over lifetime, then return to pool
    // =====================================================================
    private IEnumerator FadeAndReturn(GameObject hologram)
    {
        float elapsed   = 0f;
        var renderers   = hologram.GetComponentsInChildren<MeshRenderer>();

        // Set full alpha at start
        SetAlpha(renderers, 1f);

        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            SetAlpha(renderers, Mathf.Lerp(1f, 0f, elapsed / lifetime));
            yield return null;
        }

        hologram.SetActive(false);
        pool.Enqueue(hologram);
    }

    private void SetAlpha(MeshRenderer[] renderers, float alpha)
    {
        foreach (var mr in renderers)
        {
            Material mat = mr.material;
            
            // Try different common color property names for Shader Graph materials
            if (mat.HasColor("_Color"))
            {
                Color c = mat.GetColor("_Color");
                c.a = alpha;
                mat.SetColor("_Color", c);
            }
            else if (mat.HasColor("_BaseColor"))
            {
                Color c = mat.GetColor("_BaseColor");
                c.a = alpha;
                mat.SetColor("_BaseColor", c);
            }
            else if (mat.HasColor("_MainColor"))
            {
                Color c = mat.GetColor("_MainColor");
                c.a = alpha;
                mat.SetColor("_MainColor", c);
            }
            else if (mat.HasColor("_EmissionColor"))
            {
                Color c = mat.GetColor("_EmissionColor");
                c.a = alpha;
                mat.SetColor("_EmissionColor", c);
            }
            else
            {
                // Fallback to the original method for standard materials
                try
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
                catch
                {
                    // If all else fails, just continue without setting alpha
                    Debug.LogWarning($"[Dash] Could not set alpha for material {mat.name}");
                }
            }
        }
    }
}