using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AIDefender : MonoBehaviour
{
    [Header("Defense Settings")]
    public float minReactionTime = 0.2f;
    public float maxReactionTime = 0.4f;
    public float blockAccuracy = 0.8f; // 80% correct blocks
    public float mistakeChance = 0.1f; // 10% completely wrong

    [Header("Debug Info")]
    public string lastPlayerAttack = "";
    public string lastBlockAttempt = "";
    public bool lastBlockSuccessful = false;
    public bool isDefending = false;
    public Animator animator;

    // Reference to player's combat script
    public Combat playerCombat;

    void Start()
    {
        // Find player combat script
       
        if (playerCombat == null)
            Debug.LogError("AIDefender: No Combat script found on player!");
    }

    // CALL THIS when player attacks the AI
    public void OnPlayerAttack(string playerAttackDirection)
    {
        if (isDefending)
        {
            Debug.Log("AI is already defending!");
            return;
        }

        lastPlayerAttack = playerAttackDirection;
        StartCoroutine(DefendAgainstAttack(playerAttackDirection));
    }

    private IEnumerator DefendAgainstAttack(string attackDirection)
    {
        isDefending = true;

        // Step 1: AI reaction delay (human-like)
        float reactionTime = Random.Range(minReactionTime, maxReactionTime);
        Debug.Log($"AI reacting in {reactionTime:F2}s...");
        yield return new WaitForSeconds(reactionTime);

        // Step 2: AI chooses block direction
        string blockDirection = ChooseBlockDirection(attackDirection);
        lastBlockAttempt = blockDirection;

        // Step 3: Determine if block was successful
        lastBlockSuccessful = (blockDirection == attackDirection);
        
        // Step 4: Execute the result
        if (lastBlockSuccessful)
        {
            SuccessfulBlock(attackDirection);
        }
        else
        {
            FailedBlock(attackDirection, blockDirection);
        }

        isDefending = false;
    }

    private string ChooseBlockDirection(string attackDirection)
{
    // Sometimes make complete mistakes (random wrong direction)
    if (Random.Range(0f, 1f) < mistakeChance)
    {
        string[] allDirections = { "Up", "Down", "Left", "Right" };
        
        // Get all WRONG directions (remove the correct one)
        List<string> wrongDirections = new List<string>();
        foreach (string dir in allDirections)
        {
            if (dir != attackDirection)
            {
                wrongDirections.Add(dir);
            }
        }
        
        string randomDirection = wrongDirections[Random.Range(0, wrongDirections.Count)];
        Debug.Log($"❌ AI MISTAKE: Chose {randomDirection} instead of {attackDirection}");
       
        return randomDirection;
    }

    // Most of the time, try to block correctly
    if (Random.Range(0f, 1f) < blockAccuracy)
    {
        Debug.Log($"✅ AI PERFECT BLOCK: Correctly chose {attackDirection}");
         
        return attackDirection; // Perfect block - SAME as attack
    }
    else
    {
        // Close but wrong (choose adjacent direction)
        string wrongDirection = GetCloseButWrongDirection(attackDirection);
        Debug.Log($"⚠️ AI NEAR MISS: Chose {wrongDirection} instead of {attackDirection}");
        return wrongDirection;
    }
}

  private string GetCloseButWrongDirection(string correctDirection)
{
    // For "close but wrong" blocks - choose a direction that's NOT the correct one
    switch (correctDirection)
    {
        case "Up": 
            return Random.Range(0, 2) == 0 ? "Left" : "Right"; // Never returns "Up"
        case "Down": 
            return Random.Range(0, 2) == 0 ? "Left" : "Right"; // Never returns "Down"
        case "Left": 
            return Random.Range(0, 2) == 0 ? "Up" : "Down"; // Never returns "Left"
        case "Right": 
            return Random.Range(0, 2) == 0 ? "Up" : "Down"; // Never returns "Right"
        default: 
            return "Up";
    }
}

    private void SuccessfulBlock(string attackDirection)
    {
        Debug.Log($"✅ AI SUCCESSFULLY BLOCKED {attackDirection} attack!");
         animator.SetTrigger("Block");
        // Visual/Sound effects for successful block
        // Play block animation
        // Spark effects
        // Sound: "CLANG!"
        
        // Trigger block reaction in your animation system
        // animator.SetTrigger("BlockSuccess");
    }

    private void FailedBlock(string attackDirection, string attemptedBlock)
    {
        Debug.Log($"❌ AI FAILED BLOCK: Tried {attemptedBlock} against {attackDirection} - AI GETS HIT!");
        animator.SetTrigger("Hit");
        // Visual/Sound effects for taking hit
        // Play hit animation
        // Blood/spark effects
        // Sound: Grunt or impact
        
        // Apply damage to AI
        // healthSystem.TakeDamage(10);
        
        // Trigger hit reaction in your animation system
        // animator.SetTrigger("TakeHit");
    }

    // Public method to adjust difficulty
    public void SetDefenseDifficulty(float newAccuracy, float newReactionTime)
    {
        blockAccuracy = Mathf.Clamp01(newAccuracy);
        maxReactionTime = newReactionTime;
        minReactionTime = newReactionTime * 0.7f;
        
        Debug.Log($"AI Defense Updated - Accuracy: {blockAccuracy*100}%, Reaction: {minReactionTime}-{maxReactionTime}s");
    }

    // Check if AI is currently busy defending
    public bool IsBusy()
    {
        return isDefending;
    }
}