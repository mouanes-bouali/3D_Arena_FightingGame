using UnityEngine;

public class Dash : MonoBehaviour
{
    [Header("References")]
    public GameObject hologramPrefab;   // Prefab with MeshFilter + MeshRenderer + glitch shader
    public SkinnedMeshRenderer[] playerRenderers; // Assign all renderers in Inspector

    [Header("Settings")]
    public float hologramLifetime = 0.8f;

    public void SpawnDashHologram()
    {
        if (hologramPrefab == null || playerRenderers.Length == 0) return;

        foreach (var renderer in playerRenderers)
        {
            // Bake snapshot
            Mesh bakedMesh = new Mesh();
            renderer.BakeMesh(bakedMesh);

            // Spawn hologram for this piece
            GameObject holo = Instantiate(hologramPrefab, renderer.transform.position, renderer.transform.rotation);

            var mf = holo.GetComponent<MeshFilter>();
            var mr = holo.GetComponent<MeshRenderer>();

            if (mf != null)
                mf.mesh = bakedMesh;

            if (mr != null)
                mr.material = new Material(mr.material);

            // Parent it under something (optional, keeps hierarchy clean)
            holo.transform.SetParent(null);

            // Destroy after fade time
            Destroy(holo, hologramLifetime);
        }
    }
}
