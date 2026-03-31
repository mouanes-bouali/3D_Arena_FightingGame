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
    protected virtual void Awake()
    {
        // Try to find the sound profile if it's null (common after scene changes)
        if (soundProfile == null)
        {
            FindSoundProfile();
        }
    }

    protected virtual void Start()
    {
        if (soundProfile == null)
        {
            Debug.LogWarning($"[FightingMap] No MapSoundProfile found for {gameObject.name}");
            return;
        }

        SetupAudioSources();
        StartAmbient();
        PlayTheme();
    }

    // =====================================================================
    // SOUND PROFILE MANAGEMENT
    // =====================================================================
    private void FindSoundProfile()
    {
        // Try to find a MapSoundProfile in the Resources folder
        // Naming convention: MapName + "Profile"
        string profileName = GetProfileName();
        MapSoundProfile[] profiles = Resources.LoadAll<MapSoundProfile>("");

        foreach (var profile in profiles)
        {
            if (profile.name == profileName)
            {
                soundProfile = profile;
                Debug.Log($"[FightingMap] Auto-assigned sound profile: {profileName}");
                return;
            }
        }

        // If not found in Resources, try to find any MapSoundProfile in the project
        if (profiles.Length > 0)
        {
            soundProfile = profiles[0];
            Debug.LogWarning($"[FightingMap] Using first available profile: {soundProfile.name} (expected: {profileName})");
        }
        else
        {
            Debug.LogError($"[FightingMap] No MapSoundProfile found. Create one in Resources folder named '{profileName}'");
        }
    }

    protected virtual string GetProfileName()
    {
        // Default implementation - override in derived classes for custom names
        string className = this.GetType().Name;
        if (className.EndsWith("Map"))
            return className.Substring(0, className.Length - 3) + "Profile";
        return className + "Profile";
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