using UnityEngine;

public class StanceChecker : MonoBehaviour
{
    [SerializeField] private StanceVisualizer stanceVisualizer;
    [SerializeField] private Combat combat; // assign in inspector
    private bool enemyInRange = false;
    private Collider enemyTarget;
    private Color color = new Color(0f, 1f, 1f, 0.4f); // cyan color for stance area

    void Update()
    {
        // Player attacks
        if (Input.GetButtonDown("Fire1"))
        {
            if (enemyInRange && enemyTarget != null)
            {

                Debug.Log($"Attacked {enemyTarget.name} within stance area");
                // You can call a method like enemyTarget.GetComponent<Enemy>().TakeDamage();
            }
            else
            {
                Debug.Log("Attack missed - no enemy in stance area");
            }

            // Optional: make cone flash briefly when attacking
            if (stanceVisualizer != null) { }
            //  stanceVisualizer.FlashColor();
        }
    }
    

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("enemy"))
        {
            enemyInRange = true;
            enemyTarget = other;
            Debug.Log("Enemy entered stance area");

            // Optional: highlight cone to show enemy in range
            if (stanceVisualizer != null)
                stanceVisualizer.ChangeColor(new Color(1f, 0.3f, 0.7f, 0.4f)); // reddish glow
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("enemy"))
        {
            stanceVisualizer.ChangeColor(color);
            enemyInRange = false;
            enemyTarget = null;
            Debug.Log("Enemy left stance area");

            if (stanceVisualizer != null) { }
            // stanceVisualizer.ResetColor();
        }
    }
    public void ForceTriggerExit()
    {
        if (enemyInRange)
        {
            enemyInRange = false;
            enemyTarget = null;
            Debug.Log("Enemy forcibly removed from stance area");

            if (stanceVisualizer != null)
                stanceVisualizer.ChangeColor(color);
        }
    }
}
