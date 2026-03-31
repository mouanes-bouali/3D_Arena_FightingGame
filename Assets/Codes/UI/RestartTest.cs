using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Test script to verify restart functionality
/// Attach this to a test object in your game scene
/// </summary>
public class RestartTest : MonoBehaviour
{
    [Header("Test Controls")]
    [Tooltip("Button to test restart functionality")]
    [SerializeField] private Button testRestartButton;
    
    [Tooltip("Button to test exit functionality")]
    [SerializeField] private Button testExitButton;

    private void Start()
    {
        // Set up test buttons if provided
        if (testRestartButton != null)
        {
            testRestartButton.onClick.AddListener(OnTestRestart);
        }
        
        if (testExitButton != null)
        {
            testExitButton.onClick.AddListener(OnTestExit);
        }

        Debug.Log("RestartTest: Test system initialized");
    }

    /// <summary>
    /// Test restart functionality
    /// </summary>
    private void OnTestRestart()
    {
        Debug.Log("RestartTest: Testing restart functionality");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // Get current scene name and restart
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneName);
    }

    /// <summary>
    /// Test exit functionality
    /// </summary>
    private void OnTestExit()
    {
        Debug.Log("RestartTest: Testing exit functionality");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // Exit application
        Application.Quit();
        
        // For editor testing
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void OnDestroy()
    {
        // Clean up test buttons
        if (testRestartButton != null)
        {
            testRestartButton.onClick.RemoveListener(OnTestRestart);
        }
        
        if (testExitButton != null)
        {
            testExitButton.onClick.RemoveListener(OnTestExit);
        }
    }
}