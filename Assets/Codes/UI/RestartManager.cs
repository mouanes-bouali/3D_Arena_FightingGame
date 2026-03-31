using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

/// <summary>
/// Manager to handle proper game restart with complete memory and event cleanup
/// Also includes a real-time static monitor that survives scene loads
/// </summary>
public class RestartManager : MonoBehaviour
{
    private static RestartManager instance;

    [Header("Static Monitor Settings")]
    public KeyCode toggleKey = KeyCode.F3;
    public bool startVisible = true;            // Start visible immediately
    public Vector2 position = new Vector2(10, 10);
    public float width = 600;
    public float height = 400;
    public Color textColor = Color.white;
    public int fontSize = 12;

    private bool isVisible;
    private Vector2 scrollPos;
    private StringBuilder displayText = new StringBuilder(5000);
    private float lastRefreshTime;
    private float refreshInterval = 0.5f;       // Update every 0.5 seconds

    private void Awake()
    {
        // Singleton pattern – keep only one instance
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // Subscribe to scene loaded event to refresh data immediately
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        isVisible = startVisible;
        RefreshData(); // immediate first refresh
        Debug.Log("RestartManager monitor started – press F3 to toggle");
    }

    private void OnDestroy()
    {
        // Clean up subscription
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Force a refresh right after new scene is loaded
        RefreshData();
        Debug.Log("Scene loaded – monitor refreshed");
        
        // Force reset only non-combat CharacterEvents after scene is fully loaded
        // This prevents subscription accumulation while preserving combat functionality
        CharacterEvents.ResetNonCombatEvents();
        Debug.Log("Non-combat CharacterEvents reset after scene load");
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
            isVisible = !isVisible;

        // Periodic refresh
        if (Time.time - lastRefreshTime > refreshInterval)
        {
            RefreshData();
            lastRefreshTime = Time.time;
        }
    }

    private void OnGUI()
    {
        if (!isVisible) return;

        GUI.color = textColor;
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = fontSize;
        style.normal.textColor = textColor;
        style.alignment = TextAnchor.UpperLeft;
        style.wordWrap = true;

        GUILayout.BeginArea(new Rect(position.x, position.y, width, height));
        GUI.Box(new Rect(0, 0, width, height), ""); // Background

        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(width), GUILayout.Height(height - 20));
        GUILayout.Label(displayText.ToString(), style);
        GUILayout.EndScrollView();

        GUILayout.EndArea();
    }

    /// <summary>
    /// Refresh the monitor data – always produces at least a header
    /// </summary>
    private void RefreshData()
    {
        displayText.Clear();
        displayText.AppendLine("=== STATIC MONITOR ===\n");
        displayText.AppendLine($"Last refresh: {System.DateTime.Now:HH:mm:ss}\n");

        // 1. CharacterEvents subscribers
        displayText.AppendLine("CHARACTER EVENTS:");
        var eventType = typeof(CharacterEvents);
        var events = eventType.GetEvents(BindingFlags.Static | BindingFlags.Public);
        bool anyEventData = false;
        foreach (var e in events)
        {
            var field = eventType.GetField(e.Name, BindingFlags.Static | BindingFlags.NonPublic);
            if (field == null) continue;

            var delegateInstance = field.GetValue(null) as System.Delegate;
            if (delegateInstance == null)
            {
                displayText.AppendLine($"  {e.Name}: 0 subscribers");
                continue;
            }

            var invocationList = delegateInstance.GetInvocationList();
            displayText.AppendLine($"  {e.Name}: {invocationList.Length} subscribers");
            anyEventData = true;
            for (int i = 0; i < invocationList.Length; i++)
            {
                var d = invocationList[i];
                var target = d.Target;
                string targetInfo = target != null ? target.ToString() : "static method";
                string methodName = d.Method.Name;
                string objectName = "unknown";

                if (target is MonoBehaviour mb)
                    objectName = mb.gameObject.name;
                else if (target is GameObject go)
                    objectName = go.name;
                else if (target != null)
                    objectName = target.GetType().Name;

                displayText.AppendLine($"    [{i}] {objectName}.{methodName} -> {targetInfo}");
            }
        }
        if (!anyEventData)
            displayText.AppendLine("  (No events with subscribers)");

        // 2. ActionChecker entries
        displayText.AppendLine("\nACTIONCHECKER DICTIONARY:");
        var dict = ActionChecker.GetDebugStates();
        if (dict != null && dict.Count > 0)
        {
            displayText.AppendLine($"  Total entries: {dict.Count}");
            foreach (var kvp in dict)
            {
                GameObject go = kvp.Key;
                ActionState state = kvp.Value;

                string goName = go ? go.name : "null";
                string goStatus = go ? (go == null ? "DESTROYED" : "alive") : "null";

                displayText.AppendLine($"  [{goName}] ({goStatus})");
                displayText.AppendLine($"    canMove:{state.canMove} canDash:{state.canDash} canAttack:{state.canAttack}");
                displayText.AppendLine($"    canBlock:{state.canBlock} canJump:{state.canJump} canRun:{state.canRun}");
                displayText.AppendLine($"    canShoot:{state.canShoot} canCharge:{state.canCharge}");
            }
        }
        else
        {
            displayText.AppendLine("  No entries (or dictionary not accessible)");
        }

        // 3. Singleton checks (add more as needed)
        displayText.AppendLine("\nSINGLETONS:");
        CheckSingleton<HUDManager>("HUDManager");
        

        // 4. AnimationControllers in scene
        displayText.AppendLine("\nANIMATION CONTROLLERS:");
        var animControllers = FindObjectsByType<AnimationController>(FindObjectsSortMode.None);
        if (animControllers.Length > 0)
        {
            displayText.AppendLine($"  Found {animControllers.Length} instance(s):");
            foreach (var ac in animControllers)
            {
                string ownerName = ac.gameObject ? ac.gameObject.name : "unknown";
                string enabledStatus = ac.enabled ? "enabled" : "disabled";
                displayText.AppendLine($"    [{ownerName}] - {enabledStatus}");
            }
        }
        else
        {
            displayText.AppendLine("  No AnimationController instances found");
        }

        // Ensure there's always something visible
        if (displayText.Length == 0)
            displayText.AppendLine("  [No data – this should not happen]");
    }

    private void CheckSingleton<T>(string name) where T : class
    {
        var type = typeof(T);
        var prop = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
        if (prop != null)
        {
            var val = prop.GetValue(null);
            displayText.AppendLine($"  {name}: {(val != null ? "exists" : "null")}");
        }
        else
        {
            displayText.AppendLine($"  {name}: Instance property not found");
        }
    }

    // ------------------- Restart Methods -------------------

    public static void RestartGame()
    {
        Debug.Log("RestartManager: Starting game restart...");
        
        // Only reset events that are known to accumulate subscriptions
        // Avoid resetting critical combat events like OnHitColider
        CharacterEvents.ResetNonCombatEvents();
        Debug.Log("Non-combat CharacterEvents reset");
        
        Time.timeScale = 1f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public static void ExitGame()
    {
        Debug.Log("RestartManager: Exiting game...");
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Optional: Hard Reset (destroy everything) – not needed now
}