using UnityEngine;

public class AiBrain : MonoBehaviour
{
    [SerializeField] private GameObject playerGO;

    public  CombatStatesFSM   combatFSM;
    public  MovementStatesFSM movementFSM;
    private BlackBoard        blackBoard;
    private AIInputHandler    aiInput;

    void Start()
    {
        aiInput    = GetComponent<AIInputHandler>();
        blackBoard = new BlackBoard();

        // init — subscribes to events
        blackBoard.Init(gameObject, playerGO);

        combatFSM   = new CombatStatesFSM(this, blackBoard, aiInput);
        movementFSM = new MovementStatesFSM(this, blackBoard, aiInput);

        combatFSM.Start();
        movementFSM.Start();
    }

    void OnDestroy()
    {
        blackBoard.Dispose(); // unsubscribe
    }

    void Update()
    {
        if (blackBoard.playerJustEnteredRange || blackBoard.playerJustLeftRange)
        aiInput.LockOnPressed = true;
    else
        aiInput.LockOnPressed = false;
       blackBoard.Update();     // poll what events cant give us
        combatFSM.Tick();
        movementFSM.Tick();
      
        Debug.Log("movmentstate"+movementFSM.activeState);
        Debug.Log("combat state"+combatFSM.activeState);  

    }
}