using UnityEngine;

public class BlackBoard
{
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
    public bool            myIsAttacking;
    public float           mySpirit;
    public float           myPosture;
    public bool            mySpiritLow; 
            // ← new
    public bool            parryWindowOpen;
    public bool            lockOnPlayer = false;
    public bool            playerSafeToCharge; // true when playerDistance > 6f AND !playerIsAttacking

    public bool playerJustEnteredRange { get; private set; }
    public bool playerJustLeftRange    { get; private set; }

    private GameObject    playerGO;
    private GameObject    selfGO;
    private CharacterBase playerBase;
    private CharacterBase myBase;
    private CombatSystem  myCombat;
    private CombatSystem  playerCombat;
    private Transform     playerTransform;

    private const float LOW_SPIRIT_THRESHOLD = 2f;

    public void Init(GameObject self, GameObject player)
    {
        selfGO          = self;
        playerGO        = player;
        playerBase      = player.GetComponent<CharacterBase>();
        myBase          = self.GetComponent<CharacterBase>();
        myCombat        = self.GetComponent<CombatSystem>();
        playerCombat    = player.GetComponent<CombatSystem>();
        playerTransform = player.transform;

        CharacterEvents.OnAttack += OnPlayerAttack;
        CharacterEvents.OnDefend += OnPlayerDefend;
        ActionChecker.Register(selfGO);
    }

    public void Dispose()
    {
        CharacterEvents.OnAttack -= OnPlayerAttack;
        CharacterEvents.OnDefend -= OnPlayerDefend;
    }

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

    public void Update()
    {
        bool wasInRange     = playerInRange;
        playerDistance      = Vector3.Distance(selfGO.transform.position,
                                               playerTransform.position);
        playerInRange       = playerDistance < 10f;
        playerInAttackRange = playerDistance < 3f; // bigger window to allow attack range without immediate backing off
        playerPosition      = playerTransform.position;

        playerIsAttacking   = playerCombat.isAttacking;
        playerPostureBroken = playerBase.IsStunned;
        myPostureBroken     = myBase.IsStunned;
        mySpirit            = myBase.SpiritGauge;
        myPosture           = myBase.PostureGauge;
        myIsDefending       = myCombat.IsDefending();
        myIsAttacking       = myCombat.isAttacking;
        parryWindowOpen     = playerCombat.IsParryOpen();
        mySpiritLow         = mySpirit < LOW_SPIRIT_THRESHOLD; // ← new
        myCanAttack         = ActionChecker.CheckCanAttack(selfGO);
        myCanBlock          = ActionChecker.CheckCanBlock(selfGO);

        // Safe to charge only when player is far enough and not attacking
        playerSafeToCharge  = playerDistance > 6f && !playerIsAttacking;

        playerJustEnteredRange = !wasInRange && playerInRange;
        playerJustLeftRange    =  wasInRange && !playerInRange;
    }
}