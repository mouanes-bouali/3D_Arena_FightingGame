using UnityEngine;

public class UpdateLockTarget : MonoBehaviour
{
    private EnemyDetection enemyDetection;
    private EnemyScript previousTarget;

    void Start()
    {
        enemyDetection = FindAnyObjectByType<EnemyDetection>();
    }

    void Update()
    {
        EnemyScript currentTarget = enemyDetection.CurrentTarget();

        // If target changed
        if (currentTarget != previousTarget)
        {
            // Disable outline on old target
            if (previousTarget != null)
            {
                Outline oldOutline = previousTarget.GetComponent<Outline>();
                if (oldOutline != null)
                    oldOutline.enabled = false;
            }

            // Enable outline on new target
            if (currentTarget != null)
            {
                Outline newOutline = currentTarget.GetComponent<Outline>();
                if (newOutline != null)
                    newOutline.enabled = true;
            }

            previousTarget = currentTarget;
        }
    }
}
