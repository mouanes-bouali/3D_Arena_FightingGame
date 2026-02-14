using UnityEngine;
using System.Collections;

public class Combat : MonoBehaviour
{
    public Animator anim;
    public Transform cam;
    public Transform PlayerBody;
    private MovementInput movementInput;
    public string att = "Attack1";
    public float delay = 0.5f;
    public ParticleSystem slashEffect;

    public float slashSpeed = 5f;
    public float moveTime = 1f;
    public Transform slashSpawnPoint;
    public GameObject sloweffect;
    public Camera cameracontroler;
    public MouseDirectionTracker directionTracker;

    public AIDefender aiDefender;
    public MouseDirectionTracker directiontracker;
 private bool touch = false;
    void Start()
    {
        // try to auto-assign MovementInput if it's on the same GameObject
        movementInput = GetComponent<MovementInput>();
        // optional: check Animator/cam/PlayerBody assigned in inspector
        if (anim == null) Debug.LogWarning("Animator not assigned on Combat script.");
        if (cam == null) Debug.LogWarning("Cam not assigned on Combat script.");
        if (PlayerBody == null) Debug.LogWarning("PlayerBody not assigned on Combat script.");
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {

            // Start the coroutine instead of calling the IEnumerator directly
            StartCoroutine(Attack(att, delay));
        }
    }
    public System.Collections.IEnumerator Attack(string attack, float delay)
    {
        // safety checks
        if (cam == null || PlayerBody == null)
            yield break;
        switch (attack)
        {
            case "Attack1":
                break;
            case "Attack2":
                slashEffect.Play();
                CreateMovingFrozenSlash(0.22f);
                break;
            case "Attack3":
                CreateMovingFrozenSlash(0.22f);
                break;
        }

        // rotate player to camera forward on horizontal plane
        Vector3 forward = cam.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude > 0.001f)
            PlayerBody.forward = forward;

        // disable movement if available
        if (movementInput != null) movementInput.enabled = false;

        // trigger animation
        if (anim != null) anim.SetTrigger(attack);

        // wait for the animation timing


        // SMOOTH FORWARD MOVEMENT
        float moveDistance = 3f; // How far to move
        float moveDuration = 0.3f; // How long the movement takes
        float timer = 0f;
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + PlayerBody.forward * moveDistance;
        Debug.Log($"Player attacking AI with: {directionTracker.GetResult()}");

        // Check if AI is ready to defend
        if (aiDefender != null)
        {
            // Tell AI to defend against this attack
            aiDefender.OnPlayerAttack(directionTracker.GetResult());

            // Wait a moment then check if attack was successful
            StartCoroutine(ResolveAttack());
        }


        Debug.Log("AI is not ready to defend - automatic hit!");


        while (timer < moveDuration)
        {
            timer += Time.deltaTime;
            if (!touch)
            {
                transform.position = Vector3.Lerp(startPosition, targetPosition, timer / moveDuration);
                yield return null;
            }
        }


        // re-enable movement
        if (movementInput != null) movementInput.enabled = true;



    }





    public void CreateMovingFrozenSlash(float delay)
    {
        StartCoroutine(MovingSlashRoutine(delay));
    }

    private System.Collections.IEnumerator MovingSlashRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Instantiate the prefab (this copies everything including children)
        GameObject frozenSlash = Instantiate(slashEffect.gameObject,
                                          slashSpawnPoint.position,
                                          slashSpawnPoint.rotation);

        // Freeze all particle systems
        ParticleSystem[] allPS = frozenSlash.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem ps in allPS)
        {
            ps.Simulate(delay, true, true);
            ps.Pause();
        }

        // Add movement
        StartCoroutine(MoveSlashForward(frozenSlash.transform));
    }

    private System.Collections.IEnumerator MoveSlashForward(Transform slashTransform)
    {
        float timer = 0f;
        Vector3 playerForward = PlayerBody.forward;
        while (timer < moveTime)
        {
            timer += Time.deltaTime;
            slashTransform.position += playerForward * slashSpeed * Time.deltaTime;
            yield return null;
        }

        Destroy(slashTransform.gameObject);
    }
    public void timeslow()
    {
        Time.timeScale = 0.2f; // 30% of normal speed
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        sloweffect.SetActive(true);
        cameracontroler.transform.rotation = Quaternion.identity;
        if (directionTracker != null)
            directionTracker.StartDirectionSelection();
    }
    public void timeback()
    {
        Time.timeScale = 1f; // back to normal speed
        Time.fixedDeltaTime = 0.02f;
        sloweffect.SetActive(false);
        if (directionTracker != null)
        {
            string direction = directionTracker.EndDirectionSelection();
            Debug.Log("Player chose direction: " + direction);

            // Use the direction for your attack
            if (direction != "None" && direction != "Cancelled")
            {
                // Apply the direction to your attack logic
                ApplyAttackDirection(direction);
            }
        }
    }

    private void ApplyAttackDirection(string direction)
    {
        Vector3 attackDir = Vector3.forward;

        switch (direction)
        {
            case "Up": attackDir = Vector3.forward; break;
            case "Down": attackDir = Vector3.back; break;
            case "Left": attackDir = Vector3.left; break;
            case "Right": attackDir = Vector3.right; break;
        }
    }

    // Use attackDir for your attack movement
    // For example: PlayerBody.forward = attackDir;
    private IEnumerator ResolveAttack()
    {
        // Cache the WaitForSeconds instance
        WaitForSeconds wait = new WaitForSeconds(0.5f);

        // Wait for AI to finish defending
        yield return wait;

        if (aiDefender.lastBlockSuccessful)
        {
            Debug.Log("Attack was BLOCKED by AI!");
            // Play blocked effects
        }
        else
        {
            Debug.Log("Attack HIT the AI!");
            // Play hit effects, apply damage
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("enemy"))
        {
            touch = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("enemy"))
        {
            touch = false;
        }
    }
}
    
