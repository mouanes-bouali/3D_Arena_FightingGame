using UnityEngine;

public class AICombatDecider
{
    // =====================================================================
    // ATTACK — pattern based
    // =====================================================================
    private AttackDirection[] attackPattern;
    private int patternIndex = 0;

    public AICombatDecider()
    {
        // define attack pattern — AI cycles through these
        attackPattern = new AttackDirection[]
        {
            AttackDirection.Right,
            AttackDirection.Up,
            AttackDirection.Left,
            AttackDirection.Right,
            AttackDirection.Down,
        };
    }

    public AttackDirection DecideAttack()
    {
        // cycle through pattern
        AttackDirection dir = attackPattern[patternIndex];
        patternIndex = (patternIndex + 1) % attackPattern.Length;
        return dir;
    }

    // =====================================================================
    // DEFEND — probability based on player attack direction
    // =====================================================================
    public AttackDirection DecideDefend(AttackDirection playerAttackDir)
    {
        // 70% chance correct block, 30% chance wrong
        if (Random.value < 0.4f)
            return playerAttackDir;

        // wrong block — pick random other direction
        AttackDirection wrong;
        do { wrong = (AttackDirection)Random.Range(1, 4); }
        while (wrong == playerAttackDir);
        return wrong;
    }
}