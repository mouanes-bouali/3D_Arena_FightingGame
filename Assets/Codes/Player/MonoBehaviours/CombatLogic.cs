using UnityEngine;
using System.Collections.Generic;

public class CombatLogic
{
    public List<string> lightAttacks = new List<string>
    { "LightAttack1", "LightAttack2", "LightAttack3" };
    
    public int   comboCount     = 0;
    private int   maxCombo       = 3;
    private float comboTimer     = 0f;
    private float comboResetTime = 1.5f;
    private bool  isParryOpen    = false;

    // Called by CombatSystem every Update
    public void Tick(float deltaTime)
    {
        if (comboTimer > 0f)
        {
            comboTimer -= deltaTime;
            if (comboTimer <= 0f)
                ResetCombo();
        }
    }

    public void Attack(GameObject owner, AttackDirection direction)
    { Debug.Log("attacking");
        string attackName = lightAttacks[comboCount];
        CharacterEvents.RaiseAttack(owner, attackName, direction);

        comboCount = (comboCount + 1) % maxCombo;
        comboTimer = comboResetTime;
    }

    public void ResetCombo()
    {
        comboCount = 0;
        comboTimer = 0f;
    }

    public void SetParryWindow(bool open) => isParryOpen = open;
    public bool IsParryOpen()             => isParryOpen;
}