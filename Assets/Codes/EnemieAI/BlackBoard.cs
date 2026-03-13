using NUnit.Framework;
using UnityEngine;

public class BlackBoard
{
    // =====================================================================
    // WORLD STATE
    // =====================================================================
    public bool            playerIsAttacking;
    public bool            playerIsDefending;
    public bool            playerPostureBroken;
    public AttackDirection playerAttackDirection;
    public float           playerDistance;
    public bool            playerInRange;
    public bool            playerInAttackRange;
    public Vector3         playerPosition;

    public bool            myCanAttack;
    public bool            myCanBlock;
    public bool            myPostureBroken;
    public bool            myIsDefending;
    public float           mySpirit;
    public float           myPosture;

    private GameObject     playerGO;
    private GameObject     selfGO;
    private CharacterBase  playerBase;
    private CharacterBase  myBase;
    private CombatSystem   myCombat;
    private Transform      playerTransform;
    public bool myIsAttacking;
    public bool lockOnPlayer=false;
    public bool playerJustEnteredRange  { get; private set; }
public bool playerJustLeftRange     { get; private set; }
public bool parryWindowOpen;

  
    // =====================================================================
    // INIT — subscribe to CharacterEvents
    // =====================================================================
    public void Init(GameObject self, GameObject player)
    {
        selfGO          = self;
        playerGO        = player;
        playerBase      = player.GetComponent<CharacterBase>();
        myBase          = self.GetComponent<CharacterBase>();
        myCombat        = self.GetComponent<CombatSystem>();
        playerTransform = player.transform;

        // subscribe — filter by playerGO inside handler
        CharacterEvents.OnAttack       += OnPlayerAttack;
        CharacterEvents.OnDefend       += OnPlayerDefend;
         ActionChecker.Register(selfGO);
      
    }

    public void Dispose()
    {
        CharacterEvents.OnAttack       -= OnPlayerAttack;
        CharacterEvents.OnDefend       -= OnPlayerDefend;
     
    }

    // =====================================================================
    // EVENT HANDLERS — only care about player events
    // =====================================================================
    private void OnPlayerAttack(GameObject owner, string name, AttackDirection dir)
    {
        if (owner != playerGO) return;
      
        playerAttackDirection = dir;
    }
 

    private void OnPlayerDefend(GameObject owner, bool isDefending)
    {
        if (owner != playerGO) return;
        playerIsDefending = isDefending;
    }

   

   

    // =====================================================================
    // UPDATE — only polls what events cant tell us
    // =====================================================================
    public void Update()
    {    bool wasInRange    = playerInRange;
        // distance — must poll every frame
        playerDistance      = Vector3.Distance(selfGO.transform.position,
                                               playerTransform.position);
        playerInRange       = playerDistance < 10f;
        playerInAttackRange = playerDistance < 10f;
        playerPosition      = playerTransform.position;

        // CharacterBase — poll current values
        playerIsAttacking =playerGO.GetComponent<CombatSystem>().isAttacking;
        playerPostureBroken = playerBase.IsStunned;
        myPostureBroken     = myBase.IsStunned;
        mySpirit            = myBase.SpiritGauge;
        myPosture           = myBase.PostureGauge;
        myIsDefending       = myCombat.IsDefending();
        myIsAttacking       = selfGO.GetComponent<CombatSystem>().isAttacking;
        parryWindowOpen     =playerGO.GetComponent<CombatSystem>().IsParryOpen();
        // ActionChecker — what can I do right now
        myCanAttack = ActionChecker.CheckCanAttack(selfGO);
        
        myCanBlock  = ActionChecker.CheckCanBlock(selfGO);
        playerJustEnteredRange = !wasInRange && playerInRange;
    playerJustLeftRange    = wasInRange  && !playerInRange;
        
    }

}
