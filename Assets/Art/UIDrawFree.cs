using UnityEngine;
using UnityEngine.UI;

public class MouseDirectionTracker : MonoBehaviour
{
    [Header("UI Highlights")]
    public Image upGlow;
    public Image downGlow;
    public Image leftGlow;
    public Image rightGlow;

    [Header("Settings")]
    public float activationDistance = 50f; // Distance to activate a direction
    public float deadZone = 10f; // Small movements won't register

    private Vector2 startMousePos;
    private Vector2 currentMousePos;
    private bool tracking = false;
    private string finalDirection = "";
    private string currentDirection = "";

    void Start()
    {
        DisableAllGlows();
    }

    void Update()
    {
        if (!tracking) return;

        currentMousePos = Input.mousePosition;
        Vector2 delta = currentMousePos - startMousePos;

        // Update direction based on current mouse position
        UpdateCurrentDirection(delta);

        // Check for selection (you can use any input method you want)
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (currentDirection != "None")
            {
                finalDirection = currentDirection;
                Debug.Log("Direction Selected: " + finalDirection);
            }
            else
            {
                finalDirection = "None";
                Debug.Log("No direction selected");
            }
            
            StopTracking();
        }

        // Optional: Cancel with right click or Escape
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            finalDirection = "Cancelled";
            Debug.Log("Direction selection cancelled");
            StopTracking();
        }
    }

    // Call this when time stops
    public void StartDirectionSelection()
    {
        startMousePos = Input.mousePosition;
        currentMousePos = startMousePos;
        tracking = true;
        finalDirection = "";
        currentDirection = "None";
        DisableAllGlows();
        
        Debug.Log("Direction selection started - Move mouse to choose direction");
    }

    // Call this when time resumes to get the result
    public string EndDirectionSelection()
    {
        if (tracking)
        {
            StopTracking();
        }
        return finalDirection;
    }

    private void UpdateCurrentDirection(Vector2 delta)
    {
        // Reset current direction
        string newDirection = "None";
        DisableAllGlows();

        // Check if mouse has moved beyond dead zone
        if (delta.magnitude > deadZone)
        {
            Vector2 normalized = delta.normalized;
            float absX = Mathf.Abs(normalized.x);
            float absY = Mathf.Abs(normalized.y);

            // Determine which direction has the strongest component
            if (absX > absY)
            {
                if (normalized.x > 0) 
                {
                    newDirection = "Right";
                    rightGlow.enabled = true;
                  
                }
                else 
                {
                    newDirection = "Left";
                    leftGlow.enabled = true;
             
                }
            }
            else
            {
                if (normalized.y > 0) 
                {
                    newDirection = "Up";
                    upGlow.enabled = true;
                   
                }
                else 
                {
                    newDirection = "Down";
                    downGlow.enabled = true;
                   
                }
            }
        }

        currentDirection = newDirection;
    }

    private void DisableAllGlows()
    {
        if (upGlow) upGlow.enabled = false;
        if (downGlow) downGlow.enabled = false;
        if (leftGlow) leftGlow.enabled = false;
        if (rightGlow) rightGlow.enabled = false;
    }

    private void StopTracking()
    {
        tracking = false;
        DisableAllGlows();
        
        // If no direction was explicitly selected, use the current direction
        if (string.IsNullOrEmpty(finalDirection))
        {
            finalDirection = currentDirection;
            Debug.Log("Direction Selected: " + finalDirection);
        }
    }

    // Get the final result
    public string GetResult()
    {
        return finalDirection;
    }

    // Force set a specific direction (optional)
    public void ForceDirection(string direction)
    {
        finalDirection = direction;
        StopTracking();
    }
}