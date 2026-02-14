using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Dash : MonoBehaviour
{
    [Header("References")]
    public SkinnedMeshRenderer[] sourceRenderers;  // Player's skinned mesh renderers
    public Material hologramMaterial;              // Glitch shader material
    
    [Header("Hologram Settings")]
    public float lifetime = 0.5f;
    public float spawnInterval = 0.1f;
    public int maxHolograms = 5;
    public float hologramScale = 1.02f;  // Slightly larger than player
    
    [Header("Glitch Effect")]
    public float glitchStrength = 0.1f;
    public float colorShiftSpeed = 5f;
    public Color hologramTint = new Color(0.2f, 0.6f, 1f, 0.7f);
    
    private Queue<GameObject> hologramPool = new Queue<GameObject>();
    private List<GameObject> activeHolograms = new List<GameObject>();
    
    void Start()
    {
        // Pre-warm pool
        for (int i = 0; i < maxHolograms; i++)
        {
            CreatePooledHologram();
        }
    }
    
    void CreatePooledHologram()
    {
        // Create a container for all body parts
        GameObject holoContainer = new GameObject("Hologram_Pooled");
        holoContainer.SetActive(false);
        
        // Copy each skinned mesh renderer
        foreach (var source in sourceRenderers)
        {
            if (source == null) continue;
            
            // Create child object for this body part
            GameObject partHolo = new GameObject(source.name + "_Hologram");
            partHolo.transform.SetParent(holoContainer.transform);
            
            // Add MeshFilter and MeshRenderer
            var mf = partHolo.AddComponent<MeshFilter>();
            var mr = partHolo.AddComponent<MeshRenderer>();
            
            // Bake initial mesh
            Mesh bakedMesh = new Mesh();
            source.BakeMesh(bakedMesh);
            mf.mesh = bakedMesh;
            
            // Assign material
            mr.material = hologramMaterial != null 
                ? new Material(hologramMaterial) 
                : CreateDefaultGlitchMaterial();
            
            // Set color
            mr.material.color = hologramTint;
            mr.material.SetColor("_TintColor", hologramTint);
            
            // Copy transform
            partHolo.transform.position = source.transform.position;
            partHolo.transform.rotation = source.transform.rotation;
            partHolo.transform.localScale = source.transform.lossyScale * hologramScale;
        }
        
        hologramPool.Enqueue(holoContainer);
    }
    
    public void SpawnHologram()
    {
        if (sourceRenderers.Length == 0) return;
        
        // Get from pool or create new
        GameObject hologram = GetHologramFromPool();
        if (hologram == null) return;
        
        // Update all meshes with current pose
        UpdateHologramMeshes(hologram);
        
        // Position at player
        hologram.transform.position = transform.position;
        hologram.transform.rotation = transform.rotation;
        
        hologram.SetActive(true);
        activeHolograms.Add(hologram);
        
        // Start effects
        StartCoroutine(FadeHologram(hologram));
        StartCoroutine(GlitchEffect(hologram));
        
        // Auto cleanup
        StartCoroutine(ReturnToPool(hologram, lifetime));
    }
    
    void UpdateHologramMeshes(GameObject hologram)
    {
        int partIndex = 0;
        foreach (var source in sourceRenderers)
        {
            if (source == null) continue;
            
            if (partIndex < hologram.transform.childCount)
            {
                Transform partHolo = hologram.transform.GetChild(partIndex);
                var mf = partHolo.GetComponent<MeshFilter>();
                
                if (mf != null)
                {
                    Mesh bakedMesh = new Mesh();
                    source.BakeMesh(bakedMesh);
                    mf.mesh = bakedMesh;
                }
                
                // Update position/rotation
                partHolo.position = source.transform.position;
                partHolo.rotation = source.transform.rotation;
            }
            partIndex++;
        }
    }
    
    IEnumerator FadeHologram(GameObject hologram)
    {
        float elapsed = 0f;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            // Fade all renderers
            foreach (Transform part in hologram.transform)
            {
                var mr = part.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    Color c = hologramTint;
                    c.a = Mathf.Lerp(hologramTint.a, 0f, t);
                    mr.material.color = c;
                    mr.material.SetColor("_TintColor", c);
                }
            }
            
            yield return null;
        }
    }
    
    IEnumerator GlitchEffect(GameObject hologram)
    {
        float elapsed = 0f;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            
            foreach (Transform part in hologram.transform)
            {
                var mr = part.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    // Random position offset (glitch)
                    if (Random.value > 0.7f)
                    {
                        Vector3 glitchOffset = Random.insideUnitSphere * glitchStrength;
                        part.localPosition += glitchOffset;
                    }
                    
                    // Color shift
                    float hue = Time.time * colorShiftSpeed % 1f;
                    Color glitchColor = Color.HSVToRGB(hue, 0.8f, 1f);
                    glitchColor.a = hologramTint.a;
                    
                    if (Random.value > 0.8f)
                    {
                        mr.material.color = Color.Lerp(mr.material.color, glitchColor, 0.3f);
                    }
                }
            }
            
            yield return new WaitForSeconds(0.05f);
        }
    }
    
    IEnumerator ReturnToPool(GameObject hologram, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        hologram.SetActive(false);
        activeHolograms.Remove(hologram);
        hologramPool.Enqueue(hologram);
    }
    
    GameObject GetHologramFromPool()
    {
        if (hologramPool.Count > 0)
        {
            return hologramPool.Dequeue();
        }
        return null;
    }
    
    Material CreateDefaultGlitchMaterial()
    {
        Material mat = new Material(Shader.Find("Particles/Standard Unlit"));
        mat.renderQueue = 3000;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", hologramTint * 2f);
        return mat;
    }
    
    // Call this from Dash.cs
    public void SpawnDashHologram()
    {
        SpawnHologram();
    }
}