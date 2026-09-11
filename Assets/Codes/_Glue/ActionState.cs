using System.Diagnostics;
using UnityEngine;

public struct ActionState
{
    public bool canMove;
    public bool canDash;
    public bool canAttack;
    public bool canBlock;
    public bool canJump;
    public bool canShoot;
    public bool canRun;
    public bool canCharge;

    public static ActionState All => new ActionState
    { canMove=true, canDash=true, canAttack=true, canBlock=true, canJump=true, canRun=true };

    public static ActionState None => new ActionState
    { canMove=false, canDash=false, canAttack=false, canBlock=false, canJump=false };

  public void OnDash()   {canMove   = false;
  canAttack = false;
    canBlock  = false;
    canJump   = false;
  
  
  }
  public void OnDashEnd()   {canMove   = true;
  canAttack = true; 
    canBlock  = true;
    canJump   = true;}
  
    public void DisableDash()   => canDash   = false;
    public void EnableDash()    => canDash   = true;
    public void DisableMove()   => canMove   = false;
    public void EnableMove()    => canMove   = true;
    public void DisableAttack() => canAttack = false;
    public void EnableAttack()  => canAttack = true;
    public void DisableBlock()  => canBlock  = false;
    public void EnableBlock()   => canBlock  = true;
    public void DisableJump()   => canJump   = false;
    public void EnableJump()    => canJump   = true;
    public bool GetBlock() => canBlock;
private bool _canBlock;
    public bool CanBlock
    {
        get => _canBlock;
        set
        {
            //if (!value) UnityEngine.Debug.Log($"canBlock set FALSE\n{new System.Diagnostics.StackTrace()}"); // REMOVED: Causes GC alloc
            _canBlock = value;
        }
    }
    

}