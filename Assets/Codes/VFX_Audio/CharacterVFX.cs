using System.Collections;
using UnityEngine;

public abstract class CharacterVFX :MonoBehaviour 
{

   [SerializeField] AudioSource audioSource;
   [SerializeField] AudioClip audioClipAttack;
   [SerializeField] AudioSource audioHit;
      [SerializeField] AudioSource audioClipDeffend;
   [SerializeField] AudioSource audioCharging;
   
   [SerializeField] AudioSource audioParry;
// effects
   [SerializeField] ParticleSystem lightAttack1;
   [SerializeField] GameObject chargingEffect;
   [SerializeField] ParticleSystem deffendEffect;
   [SerializeField] ParticleSystem parryEffect;
   [SerializeField] ParticleSystem hitEffect;

[SerializeField] int stopFrames =5;

    void Start()
    {
        // Subscribe to events
        SubscribeToEvents();
    }

    void OnEnable()
    {
        // Only subscribe if not already subscribed (prevent duplicates on restart)
        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        // Unsubscribe first to prevent duplicate subscriptions
        CharacterEvents.OnAttack -= playLightAttackParticles;
        CharacterEvents.OnHitColider -= PlayHitStopFrames;
        CharacterEvents.OnChargeEnegry -= EnableChargingEffect;
        CharacterEvents.OnChargeEnegry -= PlayChargingEffectSound;
        CharacterEvents.OnDefendEffect -= PlayDefendSound; 
        CharacterEvents.OnHit -= playHitParticles;
        CharacterEvents.OnHit -= playHitSound;
        CharacterEvents.OnParry -= PlayParrySound;
        
        // Then subscribe
        CharacterEvents.OnAttack += playLightAttackParticles;
        CharacterEvents.OnHitColider += PlayHitStopFrames;
        CharacterEvents.OnChargeEnegry += EnableChargingEffect;
        CharacterEvents.OnChargeEnegry += PlayChargingEffectSound;
        CharacterEvents.OnDefendEffect += PlayDefendSound; 
        CharacterEvents.OnHit += playHitParticles;
        CharacterEvents.OnHit += playHitSound;
        CharacterEvents.OnParry += PlayParrySound;
    }

    void OnDisable()
    {
        // Unsubscribe from events to prevent memory leaks
        CharacterEvents.OnAttack -= playLightAttackParticles;
        CharacterEvents.OnHitColider -= PlayHitStopFrames;
        CharacterEvents.OnChargeEnegry -= EnableChargingEffect;
        CharacterEvents.OnChargeEnegry -= PlayChargingEffectSound;
        CharacterEvents.OnDefendEffect -= PlayDefendSound; 
        CharacterEvents.OnHit -= playHitParticles;
        CharacterEvents.OnHit -= playHitSound;
        CharacterEvents.OnParry -= PlayParrySound;
    }

void playLightAttackParticles(GameObject owner, string name, AttackDirection attackDirection)
{
    if (owner != gameObject) return;  // Only owner plays attack effects
    lightAttack1.Play();
    audioSource.PlayOneShot(audioClipAttack);
}

void playHitParticles(GameObject target)
{
    if (target != gameObject) return;  // Only target plays hit effects
    hitEffect.Play();
}

void EnableChargingEffect(GameObject owner, bool isCharging)
{
    if (owner != gameObject) return;
    chargingEffect.SetActive(isCharging);
}

public void PlayHitStopFrames(GameObject attacker, GameObject defender)
{
    // Hit stop affects everyone, so no target check needed
    StartCoroutine(HitStop(stopFrames));
}

private void PlayChargingEffectSound(GameObject owner, bool isCharging)
{
    if (owner != gameObject) return;
    if (isCharging && !audioCharging.isPlaying)
        audioCharging.Play();
    else if (!isCharging)
        audioCharging.Stop();
}

private void PlayDefendSound(GameObject defender)
{
    if (defender != gameObject) return;  // Only defender plays defend effects
    
    audioClipDeffend.Play();
    deffendEffect.Play();
}
private void PlayParrySound(GameObject defender)
{
    if (defender != gameObject) return;  // Only defender plays defend effects
    
    audioParry.Play();
    parryEffect.Play();
}
private void playHitSound(GameObject gameObject)
    {
        audioHit.Play();
    }
 public IEnumerator HitStop(int frames)
{
    Time.timeScale = 0f;
    float duration = frames * (1f / 60f); // convert frames to real time
    yield return new WaitForSecondsRealtime(duration);
    Time.timeScale = 1f;
}}
