using UnityEngine;
using System;
public static class CharacterEvents
{
    // Each event carries the owner — WHO fired it
    public static event Action<GameObject>        OnJump;
    public static event Action<GameObject>        OnDash;
    public static event Action<GameObject, bool>  OnGrounded;
    public static event Action<GameObject, float> OnMoveBlend;
    public static event Action<GameObject, float> OnStrafeBlend;
    public static event Action<GameObject>        OnMoveStopped;
    public static event Action<GameObject,string,AttackDirection>        OnAttack;
    public static event Action<GameObject,bool>        OnDefend;
    public static event Action<GameObject>        OnAbility1;
    public static event Action<GameObject>        OnShoot;
    public static event Action<GameObject,GameObject>        OnHitColider;
    public static event Action<GameObject> OnParry;
    public static event Action<GameObject> OnDefendEffect;
    public static event Action<GameObject> OnHit;

    public static event Action<GameObject,bool> OnChargeEnegry;
    public static event Action<GameObject,float> OnConsumeEnergy;
    public static event Action<GameObject> OnCancelWindowOpen;
public static event Action<GameObject> OnCancelWindowClose;
public static event Action<GameObject,bool> OnCameraModeFree;
public static event Action<GameObject> OnRecoverFromBrokenPosture;




    public static void RaiseJump(GameObject owner)                     => OnJump?.Invoke(owner);
    public static void RaiseDash(GameObject owner)                     => OnDash?.Invoke(owner);
    public static void RaiseGrounded(GameObject owner, bool grounded)  => OnGrounded?.Invoke(owner, grounded);
    public static void RaiseMoveBlend(GameObject owner, float magnitude)=> OnMoveBlend?.Invoke(owner, magnitude);
    public static void RaiseStrafeBlend(GameObject owner, float dir)   => OnStrafeBlend?.Invoke(owner, dir);
    public static void RaiseMoveStopped(GameObject owner)              => OnMoveStopped?.Invoke(owner);
    public static void RaiseAttack(GameObject owner, string attackName, AttackDirection direction) => OnAttack?.Invoke(owner, attackName, direction);
    public static void RaiseDefend(GameObject owner,bool isBlocking)                   => OnDefend?.Invoke(owner,isBlocking    );
    public static void RaiseAbility1(GameObject owner)                 => OnAbility1?.Invoke(owner);
    public static void RaiseShoot(GameObject owner)                    => OnShoot?.Invoke(owner);
    public static void RaiseHitCollider(GameObject Attacker ,GameObject defender)                      => OnHitColider?.Invoke(Attacker,defender );
    public static void RaiseParry(GameObject owner) => OnParry?.Invoke(owner);
    public static void RaiseDefendEffect(GameObject owner) => OnDefendEffect?.Invoke(owner);
    public static void RaiseHit(GameObject owner) => OnHit?.Invoke(owner);
    public static void RaiseConsumeEnergy(GameObject owner, float amount) =>OnConsumeEnergy?.Invoke(owner,amount);
    public static void RaiseCancelWindowOpen(GameObject owner)
    => OnCancelWindowOpen?.Invoke(owner);
    public static void RaiseCameraModeFree(GameObject owner, bool lockon)=> OnCameraModeFree?.Invoke(owner,lockon);
    public static void RaiseEnergyCharge(GameObject gameObject, bool charging) => OnChargeEnegry?.Invoke(gameObject,charging);
public static void RaiseCancelWindowClose(GameObject owner)
    => OnCancelWindowClose?.Invoke(owner);
      public static void RaiseOnRecover(GameObject owner)
    => OnRecoverFromBrokenPosture?.Invoke(owner);



    public static void ResetAllEvents()
{
    OnJump = null;
    OnDash = null;
    OnGrounded = null;
    OnMoveBlend = null;
    OnStrafeBlend = null;
    OnMoveStopped = null;
    OnAttack = null;
    OnDefend = null;
    OnAbility1 = null;
    OnShoot = null;
    OnHitColider = null;
    OnParry = null;
    OnDefendEffect = null;
    OnHit = null;
    OnChargeEnegry = null;
    OnConsumeEnergy = null;
    OnCancelWindowOpen = null;
    OnCancelWindowClose = null;
    OnCameraModeFree = null;
    OnRecoverFromBrokenPosture = null;
}

    public static void ResetNonCombatEvents()
    {
        // Reset only movement and camera events that are known to accumulate
        // Keep critical combat events like OnHitColider, OnAttack, OnDefend intact
        OnJump = null;
        OnDash = null;
        OnGrounded = null;
        OnMoveBlend = null;
        OnStrafeBlend = null;
        OnMoveStopped = null;
        OnAbility1 = null;
        OnShoot = null;
        OnChargeEnegry = null;
        OnConsumeEnergy = null;
        OnCancelWindowOpen = null;
        OnCancelWindowClose = null;
        OnCameraModeFree = null;
        OnRecoverFromBrokenPosture = null;
        
        // Keep these combat events intact:
        // OnAttack, OnDefend, OnHitColider, OnParry, OnDefendEffect, OnHit
    }


}

