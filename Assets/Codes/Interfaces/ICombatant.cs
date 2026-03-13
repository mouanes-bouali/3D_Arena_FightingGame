using UnityEngine;
public enum combatState
{
    Idle,
    Moving,      // ADD
    Attacking,
    Defending,
    Dashing,
    Dodging,
    Charging,    // ADD
    ShadowStep,  // ADD
    Stunned,     // ADD
    Dead         // ADD
}
public interface ICombatant
{
    float PostureGauge    { get; }
    float MaxPostureGauge { get; }
    float SpiritGauge     { get; }
    bool  IsStunned       { get; }
    void  ReceivePostureDamage(float amount);
    bool  TryDeflect();
    bool  TryAttack(AttackType type);
    bool  ActivateLimitBreak();
}