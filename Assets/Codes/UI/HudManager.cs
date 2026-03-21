using UnityEngine;

/// <summary>
/// Owns both CharacterHUD instances.
/// Assigns characters at match start — doesn't care if player, AI, or player 2.
///
/// HOW TO USE:
///   At match start call:
///   HUDManager.Instance.AssignCharacters(leftCharacter, rightCharacter);
///
///   To read data for your UI/shader:
///   HUDManager.Instance.LeftHUD.HealthFill
///   HUDManager.Instance.RightHUD.PostureFill
///   HUDManager.Instance.LeftHUD.SpiritFill
///   etc.
/// </summary>
public class HUDManager : MonoBehaviour
{
    // =====================================================================
    // SINGLETON
    // =====================================================================
    public static HUDManager Instance { get; private set; }

    // =====================================================================
    // PUBLIC HUD ACCESS — read data from these in your UI scripts later
    // =====================================================================
    public CharacterHUD LeftHUD  { get; private set; }
    public CharacterHUD RightHUD { get; private set; }
   [SerializeField] private CharacterBase player; // Temporary reference to assign player character at start
    [SerializeField] private CharacterBase enemy;  // Temporary reference to assign enemy character at start

    // =====================================================================
    // INIT — create both HUDs as child components
    // =====================================================================
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Create HUDs as child GameObjects
        LeftHUD  = CreateHUD("LeftHUD");
        RightHUD = CreateHUD("RightHUD");
        HUDManager.Instance.AssignCharacters(player, enemy); // Start with empty HUDs
    }

    private CharacterHUD CreateHUD(string name)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform);
        return obj.AddComponent<CharacterHUD>();
    }

    // =====================================================================
    // ASSIGN — call this from MatchManager at match start
    // =====================================================================
    public void AssignCharacters(CharacterBase left, CharacterBase right)
    {
        LeftHUD?.SetCharacter(left);
        if(right != null)
        RightHUD?.SetCharacter(right);
    }

    public void ClearHUD()
    {
        LeftHUD?.ClearCharacter();
        RightHUD?.ClearCharacter();
    }
}