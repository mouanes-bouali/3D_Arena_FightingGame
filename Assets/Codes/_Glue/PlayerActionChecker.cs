using System.Collections.Generic;
using UnityEngine;

public static class ActionChecker
{
    private static Dictionary<GameObject, ActionState> states = new();

public static void Register(GameObject owner)
{
    states[owner] = ActionState.All;
}
    // Modify specific field — no ref needed

    public static void DisableDash(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canDash = false;
        states[owner] = state;
    }

    public static void EnableDash(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canDash = true;
        states[owner] = state;
    }
    public static void DisableRun(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canRun = false;
        states[owner] = state;
    }
    public static void Run(GameObject owner,bool canRun)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canRun = canRun;
        states[owner] = state;
    }

    public static void EnableRun(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canRun = true;
        states[owner] = state;
    }
    public static void DisableBlock(GameObject owner)
    {
      EnsureExists(owner);
        var state = states[owner];
        state.canBlock = false;
        states[owner] = state;
    }
    public static void EnableBlock(GameObject owner)
    {
      EnsureExists(owner);
        var state = states[owner];
        state.canBlock = true;
        states[owner] = state;
    }
    
    public static void EnableProjectile(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canShoot = true;
        states[owner] = state;
    }
    public static void Disableprojectile(GameObject owner)
    {
      EnsureExists(owner);
        var state = states[owner];
        state.canShoot = false;
        states[owner] = state;
    }
    public static void OnAttack(GameObject owner)
    {
        var state = states[owner];
        state.canMove=false;
        state.canBlock=false;
        state.canDash=false;
        state.canJump=false;
        state.canShoot=false;
        state.canBlock=false;
        states[owner]=state;
    }
    public static void DisableAttack(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canAttack = false;
        states[owner] = state;
    }
     public static void EnableAttack(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canAttack = true;
        states[owner] = state;
    }
     public static void DisableDeffense(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canBlock = false;
        states[owner] = state;
    }
     public static void EnableDeffense(GameObject owner)
    {
        EnsureExists(owner);
        var state = states[owner];
        state.canBlock = true;
        states[owner] = state;
    }
 public static void OnAttackEnd(GameObject owner)
    {
        var state = states[owner];
        state.canMove=true;
        state.canBlock=true;
        state.canDash=true;
        state.canJump=true;
           state.canShoot=true;
        state.canBlock=true;
         states[owner]=state;
    }
    public static void SetState(GameObject owner, ActionState newState)
        => states[owner] = newState;

    public static void ClearState(GameObject owner)
        => states.Remove(owner);
    public static void DisableAll(GameObject owner)
    {
         var state = states[owner];
        state.canMove=false;
        state.canBlock=false;
        state.canDash=false;
        state.canJump=false;
           state.canShoot=false;
        state.canBlock=false;
        state.canAttack=false;
        state.canCharge=false;
         states[owner]=state;
        
    }
     public static void EnableAll(GameObject owner)
    {
         var state = states[owner];
        state.canMove=true;
        state.canBlock=true;
        state.canDash=true;
        state.canJump=true;
           state.canShoot=true;
        state.canBlock=true;
        state.canAttack=true;
        state.canCharge=true;
         states[owner]=state;
        
    }

    // Checks
    public static bool CheckCanMove(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canMove;
    public static bool CheckCanDash(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canDash;
    public static bool CheckCanJump(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canJump;
    public static bool CheckCanAttack(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canAttack;
    public static bool CheckCanBlock(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canBlock;
         public static bool CheckCanRun(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canRun;
     public static bool CheckCanCharge(GameObject owner)
        => !states.ContainsKey(owner) || states[owner].canCharge;
    // Makes sure entry exists before modifying
    private static void EnsureExists(GameObject owner)
    {
        if (!states.ContainsKey(owner))
            states[owner] = ActionState.All;
    }

    /// <summary>
    /// Reset the action checker for scene reload by clearing all states
    /// </summary>
    public static void ResetForSceneReload()
    {
        states.Clear();
    }

    /// <summary>
    /// Get a copy of all action states for debugging/monitoring
    /// </summary>
    /// <returns>Dictionary containing all GameObject states</returns>
    public static Dictionary<GameObject, ActionState> GetDebugStates()
    {
        return new Dictionary<GameObject, ActionState>(states);
    }
}