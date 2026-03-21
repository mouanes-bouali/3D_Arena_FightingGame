using UnityEngine;

[CreateAssetMenu]
public class CharacterProfile : ScriptableObject
{
    [Header("Identity")]
    public string characterName;
    public Sprite characterIcon;
    public IInputHandler inputHandler;

    [Header("Stats")]
    public float maxHP;
    public float maxPosture;
    public float   maxEnergy = 3;
    public float postureRecoveryRate;
    public int   spiritMaxBars;
    public float deflectWindow;

    [Header("Movement")]
    public float moveSpeed;
    public float runSpeedMultiplier;
    public float dashSpeed;
    public float dashDuration;
    public float dashCooldown;
    public float jumpForce;
    public float fallSpeed;
    public float rotationSpeed;
    public float chargeRate;
    public float dashconsume;
    public float blockConsume;
    public float projectileConsume;
    public float reverseAttackconsume;

    [Header("Combat")]
    public float lightDamage;
    public float heavyDamage;
    public float lightPostureDamage;
    public float heavyPostureDamage;
    public float projectileDamage;
    public float chargedProjectileDamage;
    public float projectileSpiritCost;
    public float chargedProjectileSpiritCost;
    public float ability1;  // Generic slot for character-specific abilities (e.g. Senzuko's Demon Form duration)

    [Header("Audio")]
    public AudioClip[] footstepsGrass;
    public AudioClip[] footstepsStone;
    public AudioClip[] lightSwing;
    public AudioClip[] heavySwing;
    public AudioClip[] lightImpact;
    public AudioClip[] heavyImpact;
    public AudioClip[] deflectSounds;
    public AudioClip[] blockSounds;
    public AudioClip   postureBreak;
    public AudioClip   limitBreak;
    public AudioClip[] jumpGrunt;
    public AudioClip[] dashWhoosh;
    public AudioClip   landThud;

    [Header("Visual")]
    public AnimatorOverrideController animatorOverride;
    public GameObject                 hitSparkPrefab;
    public GameObject                 parryFlashPrefab;
    public GameObject                 projectilePrefab;
    public GameObject                 chargedProjectilePrefab;
    [Header("Direction Arrows")]
public GameObject directionArrowUp;
public GameObject directionArrowDown;
public GameObject directionArrowLeft;
public GameObject directionArrowRight;
}