using UnityEngine;
using System.Collections;

public class enemieIA : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float circleDistance = 3f;
    public bool canmove = true;

    private AIAttacker aiAttack;
    private Vector3 circleDir;
    private string currentState = "Circle"; // Circle, Faint, Attack, Retreat
    private float stateTimer = 0f;
    private float circleAngle = 0f; // Angle for orbiting around the player
    private float circleSpeed = 1f; // Speed for orbiting around the player
    public GameObject sloweffect;
    public Camera cameracontroler;
    public MouseDirectionTracker directionTracker;
    public Animator anim;

    
    void Start()
    { 
        aiAttack = GetComponent<AIAttacker>();
        PickNewCircleDirection();
    }

    void Update()
    {
        if (!canmove) return; // 🧠 stop moving if attacking
        if (player == null) return;

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case "Circle":
                CircleAroundPlayer();
                if (stateTimer <= 0)
                {
                    // Randomly faint or attack
                    float r = Random.value;
                    if (r < 0.3f)
                        StartFaint();
                    else if (r < 0.6f)
                        StartAttack();
                    else
                        PickNewCircleDirection();
                }
                break;

            case "Faint":
                FaintBehavior();
                break;

            case "Attack":
                AttackBehavior();
                break;

            case "Retreat":
                RetreatBehavior();
                break;
        }
    }

    // ===== STATES =====

    void CircleAroundPlayer()
    {
        if (player == null) return;

        float circleDirection = Random.value > 0.5f ? 1 : -1;

        // Keep orbiting around player's *current* position
        Vector3 center = player.position;

        // Update circle angle (remove the second "float" declaration)
        circleAngle += circleSpeed * Time.deltaTime * circleDirection;

        // Calculate the new offset around the player
        float radians = circleAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Sin(radians), 0, Mathf.Cos(radians)) * circleDistance;

        // Move smoothly to that position
        Vector3 targetPos = center + offset;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // Always face the player
        transform.LookAt(player);
    }


    void StartFaint()
    {
        currentState = "Faint";
        stateTimer = 0.8f;
        Debug.Log("😏 Enemy fakes an attack...");
    }

    void FaintBehavior()
    {
        transform.LookAt(player);
        if (stateTimer <= 0)
        {
            StartRetreat();
        }
    }

    void StartAttack()
    {
        currentState = "Attack";
        stateTimer = 0.5f;
        Debug.Log("⚔️ Enemy decides to attack!");
        aiAttack.TryAttack(); // Use your existing attack system
    }

    void AttackBehavior()
    {
        transform.LookAt(player);
        if (stateTimer <= 0)
        {
            StartRetreat();
        }
    }

    void StartRetreat()
    {
        currentState = "Retreat";
        stateTimer = Random.Range(1f, 2f);
        Debug.Log("🏃 Enemy retreats!");
    }

    void RetreatBehavior()
    {
        Vector3 dir = (transform.position - player.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
        if (stateTimer <= 0)
        {
            currentState = "Circle";
            stateTimer = Random.Range(2f, 4f);
            PickNewCircleDirection();
        }
    }

    void PickNewCircleDirection()
    {
        currentState = "Circle";
        stateTimer = Random.Range(2f, 4f);
    }
    public void timeslow()
    {
        Time.timeScale = 0.55f; // 30% of normal speed
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
        cameracontroler.transform.rotation = Quaternion.identity;
        sloweffect.SetActive(true);
        if (directionTracker != null)
            directionTracker.StartDirectionSelection();
        
       
    }
    public void timeback()
    {
        Time.timeScale = 1f; // back to normal speed
        Time.fixedDeltaTime = 0.02f;
        sloweffect.SetActive(false);


        string direction = directionTracker.EndDirectionSelection();

        if (direction == aiAttack.lastAttackDirection)
        {

            Debug.Log("player blocked the attack!");
            anim.SetTrigger("Block");
        }
        else
        {  
            Debug.Log("player got hit by the attack!");
            anim.SetTrigger("Hit");
        }
       
    }
}
