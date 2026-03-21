using UnityEngine;
using System.Collections;

public class StunManager
{
    private CharacterBase       characterBase;
    private AnimationController animController;
    private ComponentsManager   components;
    private MonoBehaviour       coroutineRunner;

    private Coroutine activeStun;

    public bool IsStunned { get; private set; }
    public bool IsDead    { get; private set; }

    // =====================================================================
    // INIT
    // =====================================================================
    public void Init(
        CharacterBase       cb,
        AnimationController ac,
        ComponentsManager   cm,
        MonoBehaviour       runner)
    {
        characterBase   = cb;
        animController  = ac;
        components      = cm;
        coroutineRunner = runner;
        IsDead          = false;
        IsStunned       = false;
    }

    // =====================================================================
    // PUBLIC API
    // =====================================================================
    public void ApplyHitStun(float duration)
    {
        if (IsDead || IsStunned) return;
        StartStun(duration);
    }

    public void ApplyPostureStun(float duration)
    {
        if (IsDead) return;
        CancelActive();
        StartStun(duration);
    }

    public void ApplyDeath()
    {
        if (IsDead) return;
        IsDead    = true;
        IsStunned = false;
        CancelActive();

        // disable anim events only — animator stays on for death clip
        if (animController != null)
        {
            animController.UnsubscribeFromEvents();
            animController.enabled = false;
        }

        if (components != null)
            components.DisableGameobjectScripts();

        // play death — re-enable animator just for trigger
        if (animController != null)
            animController.enabled = true;

        Animator anim = coroutineRunner?.GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Death");
    }

    // =====================================================================
    // INTERNAL
    // =====================================================================
    private void StartStun(float duration)
    {
        CancelActive();
        if (coroutineRunner != null)
            activeStun = coroutineRunner.StartCoroutine(StunRoutine(duration));
    }

    private void CancelActive()
    {
        if (activeStun != null && coroutineRunner != null)
        {
            coroutineRunner.StopCoroutine(activeStun);
            activeStun = null;
        }
    }

    private IEnumerator StunRoutine(float duration)
    {
        EnterStun();
        yield return new WaitForSeconds(duration);
        if (!IsDead) ExitStun();
    }

    private void EnterStun()
    {
        IsStunned = true;
        characterBase.GetComponent<CombatSystem>()?.ForceResetAttack();
        // disable anim events — stops Hit/Attack triggers firing
        if (animController != null)
        {
            animController.UnsubscribeFromEvents();
            animController.enabled = false;
        }

        // disable combat + movement — stops input processing
        if (components != null)
            components.DisableGameobjectScripts();

        // ActionChecker — NOT touched here
        // CharacterBase.Update handles this based on IsStunned
    }

   private void ExitStun()
{
    IsStunned = false;

    ActionChecker.EnableAll(characterBase.gameObject); // ← add this

    if (animController != null)
        animController.enabled = true;

    if (components != null)
        components.EnableGameobjectScripts();

    CharacterEvents.RaiseOnRecover(characterBase.gameObject);

    Animator anim = coroutineRunner?.GetComponent<Animator>();
    if (anim != null) anim.SetTrigger("Recover");
}
}