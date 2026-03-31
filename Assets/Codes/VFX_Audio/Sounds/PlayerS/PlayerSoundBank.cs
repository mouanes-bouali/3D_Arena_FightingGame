using UnityEngine;

[CreateAssetMenu(fileName = "NewSoundBank", menuName = "Samurai Monkey/Sound Bank")]
public class SoundBank : ScriptableObject
{
    [Header("Footsteps")]
    public AudioClip[] footstepsGrass;
    public AudioClip[] footstepsStone;
    public AudioClip[] footstepsDirt;
    public AudioClip[] footstepsWood;

    [Header("Combat — Attack")]
    public AudioClip[] lightSwing;
    public AudioClip[] heavySwing;
    public AudioClip[] lightImpact;
    public AudioClip[] heavyImpact;

    [Header("Combat — Defense")]
    [Tooltip("Plays on any block press — dull thud")]
    public AudioClip[] blockSounds;
    [Tooltip("Plays on perfect deflect — sharp metallic ring")]
    public AudioClip[] deflectSounds;   // ← this is your parry sound

    [Header("Combat — States")]
    public AudioClip   postureBreak;
    public AudioClip   limitBreak;

    [Header("Body")]
    public AudioClip[] jumpGrunt;
    public AudioClip[] dashWhoosh;
    public AudioClip   landThud;

    // =====================================================================
    // GETTERS — random pick so sounds never repeat exactly
    // =====================================================================

    public AudioClip GetSwing(AttackType type)  => type == AttackType.Heavy ? GetRandom(heavySwing)  : GetRandom(lightSwing);
    public AudioClip GetImpact(AttackType type) => type == AttackType.Heavy ? GetRandom(heavyImpact) : GetRandom(lightImpact);
    public AudioClip GetBlock()                 => GetRandom(blockSounds);
    public AudioClip GetDeflect()               => GetRandom(deflectSounds);   // parry sound
    public AudioClip GetJumpGrunt()             => GetRandom(jumpGrunt);
    public AudioClip GetDashWhoosh()            => GetRandom(dashWhoosh);

    // =====================================================================
    // UTILITY
    // =====================================================================
    private AudioClip GetRandom(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return null;
        return clips[Random.Range(0, clips.Length)];
    }
}