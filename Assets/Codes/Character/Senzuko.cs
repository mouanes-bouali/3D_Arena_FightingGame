using UnityEngine;
using System.Collections;

/// <summary>
/// Senzuko — the first playable samurai monkey.
/// Extends PlayerBase, only overrides what's unique to him:
///   - Shadow Step special move
///   - Demon Form limit break
///   - His death sequence
///
/// Everything else (input, movement, health, posture, spirit)
/// is handled automatically by PlayerBase and CharacterBase.
/// </summary>
public class Senzuko : CharacterBase
{
    // =====================================================================
    // SENZUKO-SPECIFIC STATE
    // =====================================================================
    [Header("Senzuko — Demon Form (Limit Break)")]
    [SerializeField] private float demonFormSpeedMultiplier = 2f;

    [Header("Senzuko — Shadow Step (Special)")]
    [SerializeField] private float shadowStepDistance = 6f;
    [SerializeField] private float shadowStepFollowUpDelay = 0.15f;
    bool wasCharging;
    
    private bool      demonFormActive = false;
    private Coroutine demonFormCoroutine;
    private Coroutine shadowStepCoroutine;

    protected override void ActivateLimitBreakBehaviour()
    {
        throw new System.NotImplementedException();
    }

    // =====================================================================
    // AWAKE
    // =====================================================================

    protected override void Awake()
    {
        base.Awake();  // PlayerBase.Awake() → CharacterBase.Awake()
        // Senzuko-specific init here if needed
    }

    protected override void HandleInput()
{
    var input = base.inputHandler.PeekInput();

    bool otherActionPressed = input.attackPressed ||
                              input.dashPressed   ||
                              input.blockPressed  ||
                              input.jumpPressed   ||
                               input.moveAxis.magnitude > 0.1f;

    bool isCharging = input.chargeonPressed
                   && !otherActionPressed
                   && ActionChecker.CheckCanAttack(gameObject);

    if (isCharging)
    {
      
                   var state= ActionState.All;
                 state.canMove=false;
                  ActionChecker.SetState(gameObject,state);
        CharacterEvents.RaiseEnergyCharge(gameObject, true);

        AddSpirit(chargerate * Time.deltaTime);

    }
    else if (wasCharging && !isCharging)
    {
        var state= ActionState.All;
                 state.canMove=true;
                  ActionChecker.SetState(gameObject,state);  // restore movement
        CharacterEvents.RaiseEnergyCharge(gameObject, false);
    }

    wasCharging = isCharging;
}
   


    // =====================================================================
    // ATTACK INPUT — override to add Shadow Step on special
    // =====================================================================


}
