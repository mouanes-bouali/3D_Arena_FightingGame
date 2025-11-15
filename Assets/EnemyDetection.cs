using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    private MovementInput movementInput;
    private CombatScript combatScript;

    public LayerMask layerMask;

    [SerializeField] private Vector3 inputDirection;
    [SerializeField] private EnemyScript currentTarget;

    public GameObject cam;

    private void Start()
    {
        movementInput = GetComponentInParent<MovementInput>();
        combatScript = GetComponentInParent<CombatScript>();
    }

    // Called by CombatScript when starting an attack
    public void LockTarget()
    {
        currentTarget = FindBestTarget();
        if (currentTarget == null && enemyManager.AliveEnemyCount() > 0)
            currentTarget = enemyManager.RandomEnemy();
    }

    // Clear target (after attack finishes, or if you want to reset)
    public void ReleaseTarget()
    {
        currentTarget = null;
    }

    // Find best target using WASD direction or fallback to closest
    private EnemyScript FindBestTarget()
    {
        // If player not moving, fallback to nearest enemy
        if (movementInput.moveAxis.magnitude < 0.1f)
            return FindClosestEnemy();

        var forward = Camera.main.transform.forward;
        var right = Camera.main.transform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();

        inputDirection = forward * movementInput.moveAxis.y + right * movementInput.moveAxis.x;
        inputDirection.Normalize();

        Collider[] hits = Physics.OverlapSphere(transform.position, 10f, layerMask);
        EnemyScript bestTarget = null;
        float bestScore = Mathf.Infinity;

        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyScript>();
            if (enemy == null || !enemy.IsAttackable()) continue;

            Vector3 toEnemy = (enemy.transform.position - transform.position).normalized;
            float angle = Vector3.Angle(inputDirection, toEnemy);
            float dist = Vector3.Distance(transform.position, enemy.transform.position);

            float score = angle * 2f + dist; // angle is weighted more

            if (score < bestScore)
            {
                bestScore = score;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    // Simple fallback: nearest enemy regardless of input
    private EnemyScript FindClosestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 10f, layerMask);
        EnemyScript closest = null;
        float minDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyScript>();
            if (enemy == null || !enemy.IsAttackable()) continue;

            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy;
            }
        }

        return closest;
    }

    public EnemyScript CurrentTarget()
    {
        return currentTarget;
    }

    public void SetCurrentTarget(EnemyScript target)
    {
        currentTarget = target;
    }

    public float InputMagnitude()
    {
        return inputDirection.magnitude;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, 1);
        if (CurrentTarget() != null)
            Gizmos.DrawSphere(CurrentTarget().transform.position, .5f);
    }
}
