using UnityEngine;

public class ComponentsManager : MonoBehaviour
{
    private CombatSystem combatSystem;
    private PlayerMovmentController playerMovmentController;
    private MonoBehaviour inputHandlerComponent;
    private CharacterBase characterBase;
    private AnimationController animationController;

    void Start()
    {
        combatSystem = GetComponent<CombatSystem>();
        playerMovmentController = GetComponent<PlayerMovmentController>();
        characterBase = GetComponent<CharacterBase>();
        animationController = GetComponent<AnimationController>();
        
        // Find any component that implements IInputHandler
        MonoBehaviour[] allComponents = GetComponents<MonoBehaviour>();
        foreach (var comp in allComponents)
        {
            if (comp is IInputHandler)
            {
                inputHandlerComponent = comp;
                break;
            }
        }
    }

    public void DisableGameobjectScripts()
    {
        if (combatSystem != null)
            combatSystem.enabled = false;
            
        if (playerMovmentController != null)
            playerMovmentController.enabled = false;
            
        if (inputHandlerComponent != null)
            inputHandlerComponent.enabled = false;
            
        // Note: AnimationController is disabled separately in HitStun/PostureStun
    }

    public void EnableGameobjectScripts()
    {
        if (combatSystem != null)
            combatSystem.enabled = true;
            
        if (playerMovmentController != null)
            playerMovmentController.enabled = true;
            
        if (inputHandlerComponent != null)
            inputHandlerComponent.enabled = true;
    }
}