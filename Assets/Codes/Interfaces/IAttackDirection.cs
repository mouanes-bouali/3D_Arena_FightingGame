using UnityEngine;
public enum AttackDirection
{
    upward,
    downward,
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
