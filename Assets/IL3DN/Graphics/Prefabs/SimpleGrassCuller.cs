using UnityEngine;

public class SimpleGrassCuller : MonoBehaviour
{
    [Header("Culling Distances")]
    public float disableDistance = 50f;
    public float enableDistance = 40f;
    
    private Renderer grassRenderer;
    private Transform player;
    
    void Start()
    {
        grassRenderer = GetComponent<Renderer>();
        player = Camera.main.transform;
    }
    
    void Update()
    {
        if (player == null) return;
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        if (distance > disableDistance)
        {
            grassRenderer.enabled = false;
        }
        else if (distance < enableDistance && !grassRenderer.enabled)
        {
            grassRenderer.enabled = true;
        }
    }
}