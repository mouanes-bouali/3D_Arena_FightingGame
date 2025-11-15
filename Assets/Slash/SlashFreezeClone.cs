using UnityEngine;

public class SlashFreezeClone : MonoBehaviour
{
   [SerializeField] public GameObject slashPrefab; // Assign your particle prefab here
    public float freezeTime = 0.4f; // Time in seconds to snapshot

    private float timer = 0f;
    private bool hasSpawned = false;

    void Update()
    {
        timer += Time.deltaTime;

        if (!hasSpawned && timer >= freezeTime)
        {
            hasSpawned = true;
            CreateFrozenSlash();
        }
    }

    void CreateFrozenSlash()
    {
        // Spawn clone at the same position and rotation
        GameObject clone = Instantiate(slashPrefab, transform.position, transform.rotation);

        // Simulate clone to the freeze moment and pause
        var ps = clone.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Simulate(freezeTime, true, true);
            ps.Pause();
        }

        // Optional: parent clone to something or destroy later
        Destroy(clone, 2f); // remove after 2s, if you want
    }
}
