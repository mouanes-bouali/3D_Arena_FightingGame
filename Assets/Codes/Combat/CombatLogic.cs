using System;
using System.Collections;
using UnityEngine;

public class CombatLogics
{
    // =====================================================================
    // RUNTIME STATE
    // =====================================================================
    private bool isAttacking = false;
    private int comboCount = 0;
    private float comboTimer = 0f;
    private float comboResetTime = 1.5f;
    private readonly string[] lightAttacks = { "LightAttack1", "LightAttack2", "LightAttack3" };

    // =====================================================================
    // PUBLIC API
    // =====================================================================
    public void Attack(GameObject attacker, AttackDirection direction)
    {
        

        isAttacking = true;
        
        // Use combo-based attack names
        string attackName = lightAttacks[comboCount];
        CharacterEvents.RaiseAttack(attacker, attackName, direction);
        
        // Update combo
        comboCount = (comboCount + 1) % lightAttacks.Length;
        comboTimer = comboResetTime;
    }

    public void Tick(float dt)
    {
        // Handle combo timer
        if (comboTimer > 0f)
        {
            comboTimer -= dt;
            if (comboTimer <= 0f)
            {
                comboCount = 0;
            }
        }
        
        // Reset attacking flag after animation time
        // This should be called from animation event ideally
    }

    public void ResetCombo()
    {
        comboCount = 0;
        comboTimer = 0f;
    }

    /// <summary>
    /// Reset all combat logic state for scene reload
    /// </summary>
    public void Reset()
    {
        isAttacking = false;
        comboCount = 0;
        comboTimer = 0f;
    }

    public void OnAttackFinished()
    {
        isAttacking = false;
    }

    public int GetComboCount() => comboCount;
}