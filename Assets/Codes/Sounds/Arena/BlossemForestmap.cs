using UnityEngine;

/// <summary>
/// Blossom Forest map — extends FightingMap.
/// Only defines what's unique to this map.
/// All ambient and theme playback handled by FightingMap automatically.
///
/// HOW TO SET UP:
///   1. Add this component to your Blossom Forest scene's manager GameObject
///   2. Right-click Project → Create → Samurai Monkey → Map Sound Profile
///   3. Name it BlossomForestProfile
///   4. Add your clips to the lists with volumes
///   5. Assign the profile in the Inspector
/// </summary>
public class BlossomForestMap : FightingMap
{
    [Header("Blossom Forest — Big Moment")]
    [SerializeField] private AudioClip birdsScatterClip;
    [Range(0f, 1f)]
    [SerializeField] private float     birdsScatterVolume = 0.8f;

    private AudioSource momentSource;

    protected override void Start()
    {
        base.Start(); // FightingMap.Start() — plays theme and ambient

        momentSource             = gameObject.AddComponent<AudioSource>();
        momentSource.playOnAwake = false;
        momentSource.spatialBlend= 0f;

      
    }

    // =====================================================================
    // UNIQUE — what happens in THIS map during a big moment
    // =====================================================================
    public override void OnBigMoment()
    {
        if (birdsScatterClip == null) return;
        momentSource.PlayOneShot(birdsScatterClip, birdsScatterVolume);
    }
}