using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Simple death screen manager for handling character death UI
/// </summary>
public class DeathScreenManager : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Entire Canvas that contains the death screen UI")]
    [SerializeField] private Canvas deathScreenCanvas;
    
    [Tooltip("Death screen panel that shows when character dies")]
    [SerializeField] private GameObject deathScreenPanel;
    
    [Tooltip("Replay button in the death screen")]
    [SerializeField] private Button replayButton;
    
    [Tooltip("Exit button in the death screen")]
    [SerializeField] private Button exitButton;

    [Header("Scene Configuration")]
    [Tooltip("Name of the game scene to reload when replay is clicked")]
    [SerializeField] private string gameSceneName = "GameScene";
    
    [Tooltip("Name of the main menu scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        // Ensure we have the required UI elements
        if (deathScreenPanel == null)
        {
            Debug.LogError("Death screen panel is not assigned in DeathScreenManager");
        }
        
        if (replayButton == null)
        {
            Debug.LogError("Replay button is not assigned in DeathScreenManager");
        }
        
        if (exitButton == null)
        {
            Debug.LogError("Exit button is not assigned in DeathScreenManager");
        }
    }

    private void Start()
    {
        // Deactivate entire Canvas on start to hide all UI elements
        if (deathScreenCanvas != null)
        {
            deathScreenCanvas.enabled = false;
            Debug.Log("DeathScreenManager: Deactivated Canvas on start");
        }
        else
        {
            // Fallback: hide just the panel if Canvas is not assigned
            if (deathScreenPanel != null)
            {
                deathScreenPanel.SetActive(false);
            }
        }
        
        // Set up button listeners
        if (replayButton != null)
        {
            replayButton.onClick.AddListener(OnReplayButtonClicked);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitButtonClicked);
        }
    }

    /// <summary>
    /// Shows the death screen
    /// </summary>
    public void ShowDeathScreen()
    {
        Debug.Log("Character died - Showing death screen");
        
        // Activate entire Canvas to show all UI elements
        if (deathScreenCanvas != null)
        {
            deathScreenCanvas.enabled = true;
            Debug.Log("DeathScreenManager: Activated Canvas on death");
        }
        
        // Also ensure the panel is active as fallback
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(true);
        }
        
        // Pause the game
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Hides the death screen
    /// </summary>
    public void HideDeathScreen()
    {
        Debug.Log("Hiding death screen");
        
        // Deactivate entire Canvas to hide all UI elements
        if (deathScreenCanvas != null)
        {
            deathScreenCanvas.enabled = false;
            Debug.Log("DeathScreenManager: Deactivated Canvas on hide");
        }
        
        // Also ensure the panel is inactive as fallback
        if (deathScreenPanel != null)
        {
            deathScreenPanel.SetActive(false);
        }
        
        // Resume the game
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Called when the replay button is clicked
    /// </summary>
    private void OnReplayButtonClicked()
    {
        Debug.Log("Replay button clicked - Restarting game scene");
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // Get current scene name and restart
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneName);
    }

    /// <summary>
    /// Called when the exit button is clicked
    /// </summary>
    private void OnExitButtonClicked()
    {
        Debug.Log("Exit button clicked - Exiting game");
        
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
        // Clean up event listeners
        if (replayButton != null)
        {
            replayButton.onClick.RemoveListener(OnReplayButtonClicked);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(OnExitButtonClicked);
        }
    }
}