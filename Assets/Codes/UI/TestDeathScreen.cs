using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Test script to verify the death screen system works correctly
/// Attach this to a test object in your game scene for debugging
/// </summary>
public class TestDeathScreen : MonoBehaviour
{
    [Header("Test References")]
    [Tooltip("Reference to the DeathScreenManager")]
    [SerializeField] private DeathScreenManager deathScreenManager;
    
    [Tooltip("Reference to the DeathScreenSetup")]
    [SerializeField] private DeathScreenSetup deathScreenSetup;

    [Header("Test Controls")]
    [Tooltip("Button to manually trigger death screen")]
    [SerializeField] private Button testDeathButton;
    
    [Tooltip("Button to manually hide death screen")]
    [SerializeField] private Button testHideButton;

    private void Awake()
    {
        if (deathScreenManager == null)
        {
            Debug.LogError("DeathScreenManager not assigned in TestDeathScreen");
        }
        
        if (deathScreenSetup == null)
        {
            Debug.LogError("DeathScreenSetup not assigned in TestDeathScreen");
        }
    }

    private void Start()
    {
        // Set up test buttons if provided
        if (testDeathButton != null)
        {
            testDeathButton.onClick.AddListener(OnTestDeath);
        }
        
        if (testHideButton != null)
        {
            testHideButton.onClick.AddListener(OnTestHide);
        }

        Debug.Log("TestDeathScreen: Test system initialized");
        Debug.Log("TestDeathScreen: Death screen should be hidden on start");
    }

    /// <summary>
    /// Manually trigger death screen for testing
    /// </summary>
    private void OnTestDeath()
    {
        if (deathScreenManager != null)
        {
            Debug.Log("TestDeathScreen: Manually triggering death screen");
            deathScreenManager.ShowDeathScreen();
        }
    }

    /// <summary>
    /// Manually hide death screen for testing
    /// </summary>
    private void OnTestHide()
    {
        if (deathScreenManager != null)
        {
            Debug.Log("TestDeathScreen: Manually hiding death screen");
            deathScreenManager.HideDeathScreen();
        }
    }

    private void OnDestroy()
    {
        // Clean up test buttons
        if (testDeathButton != null)
        {
            testDeathButton.onClick.RemoveListener(OnTestDeath);
        }
        
        if (testHideButton != null)
        {
            testHideButton.onClick.RemoveListener(OnTestHide);
        }
    }
}