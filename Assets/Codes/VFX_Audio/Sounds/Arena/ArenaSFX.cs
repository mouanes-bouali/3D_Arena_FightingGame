using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Arena Sound Manager — singleton that manages fighting map audio across scene changes.
/// Automatically finds and manages the current FightingMap in the scene.
/// 
/// HOW IT WORKS:
///   1. Add this to a persistent GameObject (DontDestroyOnLoad)
///   2. Each map scene should have one FightingMap component (BlossomForestMap, etc.)
///   3. ArenaSFX finds the current map and forwards big moments to it
///   4. Audio profiles stay working across scene changes
/// </summary>
public class ArenaSFX : MonoBehaviour
{
    public static ArenaSFX Instance { get; private set; }

    private FightingMap currentMap;

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Find the current map in the active scene
        FindCurrentMap();
    }

    private void OnEnable()
    {
        // Subscribe to scene loaded events to find new maps
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // When a new scene loads, find the new FightingMap
        FindCurrentMap();
    }

    private void FindCurrentMap()
    {
        // Find any FightingMap in the active scene
        currentMap = FindObjectOfType<FightingMap>();
        
        if (currentMap != null)
        {
            Debug.Log($"[ArenaSFX] Found FightingMap: {currentMap.GetType().Name}");
        }
        else
        {
            Debug.LogWarning("[ArenaSFX] No FightingMap found in current scene");
        }
    }

    // =====================================================================
    // PUBLIC API — call these from anywhere to trigger map audio
    // =====================================================================

    /// <summary>
    /// Called when a big moment happens (limit break, death, posture break)
    /// </summary>
    public void TriggerBigMoment()
    {
        if (currentMap != null)
        {
            currentMap.OnBigMoment();
        }
        else
        {
            Debug.LogWarning("[ArenaSFX] No current map to trigger big moment on");
        }
    }

    /// <summary>
    /// Play the main theme of the current map
    /// </summary>
    public void PlayTheme()
    {
        if (currentMap != null)
        {
            currentMap.PlayTheme();
        }
    }

    /// <summary>
    /// Start ambient sounds of the current map
    /// </summary>
    public void StartAmbient()
    {
        if (currentMap != null)
        {
            currentMap.StartAmbient();
        }
    }

    /// <summary>
    /// Stop all audio from the current map
    /// </summary>
    public void StopAll()
    {
        if (currentMap != null)
        {
            currentMap.StopAll();
        }
    }
}

/// <summary>
/// Extension methods to make it easy to trigger audio from anywhere
/// </summary>
public static class ArenaAudioExtensions
{
    /// <summary>
    /// Trigger a big moment on the current map (limit break, death, posture break)
    /// </summary>
    public static void TriggerBigMoment(this GameObject go)
    {
        ArenaSFX.Instance?.TriggerBigMoment();
    }

    /// <summary>
    /// Play the main theme of the current map
    /// </summary>
    public static void PlayTheme(this GameObject go)
    {
        ArenaSFX.Instance?.PlayTheme();
    }

    /// <summary>
    /// Start ambient sounds of the current map
    /// </summary>
    public static void StartAmbient(this GameObject go)
    {
        ArenaSFX.Instance?.StartAmbient();
    }

    /// <summary>
    /// Stop all audio from the current map
    /// </summary>
    public static void StopAllAudio(this GameObject go)
    {
        ArenaSFX.Instance?.StopAll();
    }
}