using UnityEngine;

/// <summary>
/// Simple setup script to integrate DeathScreenManager with CharacterBase
/// Attach this to your main camera or a manager object in your game scene
/// </summary>
public class DeathScreenSetup : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Reference to the DeathScreenManager in your scene")]
    [SerializeField] private DeathScreenManager deathScreenManager;
    
    [Tooltip("Reference to your player character")]
    [SerializeField] private CharacterBase playerCharacter;

    private void Awake()
    {
        // Ensure we have the required references
        if (deathScreenManager == null)
        {
            Debug.LogError("DeathScreenManager is not assigned in DeathScreenSetup");
        }
        
        if (playerCharacter == null)
        {
            Debug.LogError("Player character is not assigned in DeathScreenSetup");
        }
    }

    private void Start()
    {
        // Ensure death screen is hidden on start
        if (deathScreenManager != null)
        {
            deathScreenManager.HideDeathScreen();
            Debug.Log("DeathScreenSetup: Hidden death screen on start");
        }
        
        // Set up the death event listener
        if (playerCharacter != null && deathScreenManager != null)
        {
            // Subscribe to the static CharacterBase death event
            CharacterBase.OnCharacterDied += OnCharacterDied;
            Debug.Log("DeathScreenSetup: Subscribed to CharacterBase death event");
        }
    }

    /// <summary>
    /// Called when any character dies - we only care about the player
    /// </summary>
    private void OnCharacterDied(CharacterBase character, GameObject characterObject)
    {
        // Only show death screen if the player died
      Debug.Log("DeathScreenSetup: Player died, showing death screen");
            
            if (deathScreenManager != null)
            {
                deathScreenManager.ShowDeathScreen();
            }
        
    }

    private void OnDestroy()
    {
        // Clean up event listener
        CharacterBase.OnCharacterDied -= OnCharacterDied;
        Debug.Log("DeathScreenSetup: Unsubscribed from CharacterBase death event");
    }
}