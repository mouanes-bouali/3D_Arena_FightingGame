using UnityEngine;
public enum combatState
{
    Idle,
    Attacking,
    Defending,
    Dashing,
    Dodging
}
public interface ICombatant 
{combatState CurrentCombatState{get;}
void attack();
void Dash();
void dodge();
void defend();
void Idle();
void stopActions();

}
