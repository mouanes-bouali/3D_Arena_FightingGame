using UnityEngine;


public interface IHealth
{
    float CurrentHP { get; }
    float MaxHP     { get; }
    bool  IsAlive   { get; }
    void  TakeDamage(float damage);
    void  Heal(float amount);
    void  Die();
}

