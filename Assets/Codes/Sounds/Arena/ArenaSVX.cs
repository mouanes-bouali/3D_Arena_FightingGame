using UnityEngine;
using System.Collections.Generic;

// =====================================================================
// SOUND ENTRY — one clip with its own volume control
// Shows up nicely in Inspector as a list
// =====================================================================
[System.Serializable]
public class SoundEntry
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    public bool loop = false;
}

// =====================================================================
// MAP SOUND PROFILE — ScriptableObject
// Create one per map, assign clips and volumes in Inspector
// =====================================================================
[CreateAssetMenu(fileName = "NewMapSoundProfile", menuName = "Samurai Monkey/Map Sound Profile")]
public class MapSoundProfile : ScriptableObject
{
    [Header("Main Theme")]
    public SoundEntry mainTheme;

    [Header("Ambient Sounds")]
    [Tooltip("All ambient sounds that play together for this map")]
    public List<SoundEntry> ambientSounds;
}

// =====================================================================
// FIGHTING MAP — abstract base for every map
// =====================================================================
public abstract class FightingMap : MonoBehaviour
{
    [SerializeField] protected MapSoundProfile soundProfile;

    // One AudioSource per ambient sound + one for theme
    private AudioSource               themeSource;
    private List<AudioSource>         ambientSources = new List<AudioSource>();

    // =====================================================================
    // UNITY LIFECYCLE
    // =====================================================================
    protected virtual void Start()
    {
        if (soundProfile == null)
        {
            Debug.LogWarning($"[FightingMap] No MapSoundProfile assigned on {gameObject.name}");
            return;
        }

        SetupAudioSources();
        StartAmbient();
        PlayTheme();
    }

    protected virtual void OnDestroy()
    {
        StopAll();
    }

    // =====================================================================
    // SETUP — create one AudioSource per sound entry
    // =====================================================================
    private void SetupAudioSources()
    {
        // Theme source
        themeSource             = gameObject.AddComponent<AudioSource>();
        themeSource.playOnAwake = false;
        themeSource.spatialBlend= 0f; // 2D — theme plays everywhere

        // Ambient sources — one per entry in the list
        foreach (var entry in soundProfile.ambientSounds)
        {
            AudioSource source      = gameObject.AddComponent<AudioSource>();
            source.playOnAwake      = false;
            source.spatialBlend     = 0f; // 2D — ambient plays everywhere
            source.clip             = entry.clip;
            source.volume           = entry.volume;
            source.loop             = entry.loop;
            ambientSources.Add(source);
        }
    }

    // =====================================================================
    // SHARED METHODS — same for every map
    // =====================================================================
    public void PlayTheme()
    {
        if (soundProfile.mainTheme?.clip == null) return;
        themeSource.clip   = soundProfile.mainTheme.clip;
        themeSource.volume = soundProfile.mainTheme.volume;
        themeSource.loop   = soundProfile.mainTheme.loop;
        themeSource.Play();
    }

    public void StartAmbient()
    {
        for (int i = 0; i < ambientSources.Count; i++)
        {
            if (soundProfile.ambientSounds[i].clip != null)
                ambientSources[i].Play();
        }
    }

    public void StopAmbient()
    {
        foreach (var source in ambientSources)
            source.Stop();
    }

    public void StopTheme()
    {
        themeSource?.Stop();
    }

    public void StopAll()
    {
        StopTheme();
        StopAmbient();
    }

    // =====================================================================
    // ABSTRACT — each map defines its own big moment reaction
    // Called by ArenaSFX when limit break, death, posture break happens
    // =====================================================================
    public abstract void OnBigMoment();
}