using UnityEngine;
using UnityEngine.Events;

public class PlayerCombat : MonoBehaviour
{
    public UnityEvent<EnemyScript> OnHit; // Event that passes which enemy got hit

    private Animator animator;
    private EnemyScript currentTarget;
private Coroutine movementCoroutine;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetTarget(EnemyScript target)
    {
        currentTarget = target;
       
    }

    public void Attack()
    {
        if (currentTarget == null) return;

        // Play attack animation
      
    }

    // Called by animation event during strike frame
 public void Animation_OnHit()
{
    if (currentTarget != null)
    {
        OnHit?.Invoke(currentTarget);
        Debug.Log("Hit " + currentTarget.name);

        // Stop any existing coroutine before starting a new one
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        movementCoroutine = StartCoroutine(EnableMovementAfterDelay(0.43f)); // test with 3s
    }
}
 public void Animation_OnHit1()
{
    if (currentTarget != null)
    {
        OnHit?.Invoke(currentTarget);
        Debug.Log("Hit " + currentTarget.name);

    }}


private System.Collections.IEnumerator EnableMovementAfterDelay(float delay)
{
    Debug.Log("Movement disabled, waiting " + delay + " seconds");
    yield return new WaitForSeconds(delay);
    GetComponent<PlayerMov>().enabled = true;
    Debug.Log("Movement re-enabled after " + delay + " seconds");
}


}
