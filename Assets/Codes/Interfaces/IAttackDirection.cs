using UnityEngine;
public enum AttackDirection
{
    Up,
    Down,
    Left,
    Right,
    None
}
public interface IAttackDirection 
{
AttackDirection CurrentAttackDirection{get;}
void SetAttackDirection(AttackDirection direction); 
void ClearAttackDirection();

}
