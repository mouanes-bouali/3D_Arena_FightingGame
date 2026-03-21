using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Simple home page manager for main menu functionality
/// </summary>
public class HomePageManager : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Play button in the main menu")]
    [SerializeField] private Button playButton;
    
    [Tooltip("Exit button in the main menu")]
    [SerializeField] private Button exitButton;

    [Header("Scene Configuration")]
    [Tooltip("Name of the game scene to load when play is clicked")]
    [SerializeField] private string gameSceneName = "GameScene";
    
    [Tooltip("Name of the main menu scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        // Ensure we have the required UI elements
        if (playButton == null)
        {
            Debug.LogError("Play button is not assigned in HomePageManager");
        }
        
        if (exitButton == null)
        {
            Debug.LogError("Exit button is not assigned in HomePageManager");
        }
    }

    private void Start()
    {
        // Set up button listeners
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitButtonClicked);
        }
    }

    /// <summary>
    /// Called when the play button is clicked
    /// </summary>
    public void OnPlayButtonClicked()
    {
        Debug.Log("Play button clicked - Loading game scene: " + gameSceneName);
        
        // Load the game scene
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Called when the exit button is clicked
    /// </summary>
    public void OnExitButtonClicked()
    {
        Debug.Log("Exit button clicked");
        
        // Quit the application (only works in build, not in editor)
        Application.Quit();
        
        // For editor testing
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    /// <summary>
    /// Returns to main menu
    /// </summary>
    public void ReturnToMainMenu()
    {
        Debug.Log("Returning to main menu: " + mainMenuSceneName);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        // Clean up event listeners
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(OnPlayButtonClicked);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(OnExitButtonClicked);
        }
    }
}