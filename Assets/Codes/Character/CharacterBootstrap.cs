using UnityEngine;

/// <summary>
/// THE ONE COMPONENT TO ATTACH.
/// 
/// Drop this on your character prefab.
/// Assign a CharacterProfile ScriptableObject in the Inspector.
/// On Awake(), this pushes every stat into every system automatically.
///
/// You never manually wire stats between components again.
/// Different character = just swap the SO asset.
/// </summary>
public class CharacterBootstrap : MonoBehaviour
{
    [Header("Assign your character's ScriptableObject here")]
    [SerializeField] private
     CharacterProfile profile;
     [SerializeField] bool aBot=false;
     private ICameraManager cameraManager;

    private void Awake()
    {
        if (profile == null)
        {
            Debug.LogError($"[CharacterBootstrap] No CharacterProfile assigned on {gameObject.name}! Please assign one in the Inspector.", this);
            return;
        }

        // Push stats to CharacterBase (and PlayerBase/EnemyBase by inheritance)
        CharacterBase character = GetComponent<CharacterBase>();
        CombatSystem combatSystem = GetComponent<CombatSystem>();
        PlayerMovmentController playerMovmentController = GetComponent<PlayerMovmentController>();
        IInputHandler inputHandler=GetComponent<IInputHandler>();
          Debug.Log("Bootstrap found input: " + inputHandler?.GetType().Name);
        profile.inputHandler= inputHandler;
        if (character != null)
        {
            character.ApplyProfile(profile);
            Debug.Log($"[CharacterBootstrap] Applied profile '{profile.characterName}' to {gameObject.name}");
        }
        else
        {
            Debug.LogError($"[CharacterBootstrap] No CharacterBase component found on {gameObject.name}!", this);
        }
        combatSystem.ApplyProfile(profile);
        combatSystem.SetCharacterBase(character);
        playerMovmentController.ApplyProfile(profile);
         combatSystem.SetInput(inputHandler);
          if (aBot){
           
        BotCameraManager botCam = GetComponent<BotCameraManager>(); // ← get from GameObject
        playerMovmentController.SetCamera(botCam);
        // target set later by MatchManager
    }
    else
    {
        PlayerCameraManager cam = GetComponent<PlayerCameraManager>(); // ← get from GameObject
        playerMovmentController.SetCamera(cam);
    
    }
    
    }
    public CharacterProfile GetProfile()
    {
        
           
            return profile;
        
    }

#if UNITY_EDITOR
    // Show profile name in Inspector for quick identification
    private void OnValidate()
    {
        if (profile != null)
           if(aBot) gameObject.name = $"[{profile.characterName}]";
           else     gameObject.name = $"[{profile.characterName}BOT]";
    }
#endif
}
