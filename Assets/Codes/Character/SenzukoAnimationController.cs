using UnityEngine;

public class SenzukoAnimationController : AnimationController
{
    void Start()
    {
        SubscribeToEvents();
    }
    public override void SubscribeToEvents()
    {
        // CharacterEvents subscriptions
        CharacterEvents.OnJump += HandleJump;
        CharacterEvents.OnDash += HandleDash;
        CharacterEvents.OnGrounded += HandleGrounded;
        CharacterEvents.OnMoveBlend += HandleMoveBlend;
        CharacterEvents.OnStrafeBlend += HandleStrafeBlend;
        CharacterEvents.OnMoveStopped += HandleMoveStopped;
        CharacterEvents.OnAttack += HandleAttack;
        CharacterEvents.OnDefend += HandleDefend;
        CharacterEvents.OnDefendEffect += HandleDefendEffect;
        CharacterEvents.OnCancelWindowClose += OnCancelOff;
        CharacterEvents.OnCancelWindowOpen += OnCancelOn;
        CharacterEvents.OnCameraModeFree += HandleLockonON;
        CharacterEvents.OnChargeEnegry += HandleChargingEnergy;
        CharacterEvents.OnHit += HandleHit;
        CharacterEvents.OnRecoverFromBrokenPosture += HandleRecoverPostureBroken;
        
        // CharacterBase static events subscriptions
        CharacterBase.OnPostureBroken += HandlePostureBroken;
        CharacterBase.OnCharacterDied += HandleCharacterDied;
    }

    public override void UnsubscribeFromEvents()
    {
        // CharacterEvents unsubscriptions
        CharacterEvents.OnJump -= HandleJump;
        CharacterEvents.OnDash -= HandleDash;
        CharacterEvents.OnGrounded -= HandleGrounded;
        CharacterEvents.OnMoveBlend -= HandleMoveBlend;
        CharacterEvents.OnStrafeBlend -= HandleStrafeBlend;
        CharacterEvents.OnMoveStopped -= HandleMoveStopped;
        CharacterEvents.OnAttack -= HandleAttack;
        CharacterEvents.OnDefend -= HandleDefend;
        CharacterEvents.OnDefendEffect -= HandleDefendEffect;
        CharacterEvents.OnCancelWindowClose -= OnCancelOff;
        CharacterEvents.OnCancelWindowOpen -= OnCancelOn;
        CharacterEvents.OnCameraModeFree -= HandleLockonON;
        CharacterEvents.OnChargeEnegry -= HandleChargingEnergy;
        CharacterEvents.OnHit -= HandleHit;
        CharacterEvents.OnRecoverFromBrokenPosture -= HandleRecoverPostureBroken;
        
        // CharacterBase static events unsubscriptions
        CharacterBase.OnPostureBroken -= HandlePostureBroken;
        CharacterBase.OnCharacterDied -= HandleCharacterDied;

        animator.SetBool("Chargin",false);
        animator.SetBool("Block",false);
    }

    // Override only if you need custom behavior
    public override void AE_ShadowStepFlash()
    {
        // Senzuko-specific shadow step effect
        // Fire instance event for VFX
    }
}