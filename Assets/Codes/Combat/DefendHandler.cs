using System;
using System.Collections;
using UnityEngine;

public class DefenceHandler : MonoBehaviour
{
    // =====================================================================
    // RUNTIME STATE
    // =====================================================================
    private bool isDefending = false;

    // =====================================================================
    // PUBLIC API
    // =====================================================================
    public void SetDefend(bool state)
    {
        isDefending = state;
    }

    public bool GetDefendState()
    {
        return isDefending;
    }
}