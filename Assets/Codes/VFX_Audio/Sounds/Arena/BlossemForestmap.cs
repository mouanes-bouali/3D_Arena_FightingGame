using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Blossom Forest map — complete audio system with serialized fields.
/// Everything can be set directly in the Inspector.
/// No external MapSoundProfile needed.
/// </summary>
public class BlossomForestMap : MonoBehaviour
{
    [Header("Main Theme")]
    [SerializeField] private AudioClip mainThemeClip;
    [Range(0f, 1f)]
    [SerializeField] private float mainThemeVolume = 0.8f;
    [SerializeField] private bool mainThemeLoop = true;

    [Header("Ambient Sounds")]
    [SerializeField] private List<AudioClip> ambientClips = new List<AudioClip>();
    [SerializeField] private List<float> ambientVolumes = new List<float>();
    [SerializeField] private List<bool> ambientLoops = new List<bool>();

    [Header("Blossom Forest — Big Moment")]
    [SerializeField] private AudioClip birdsScatterClip;
    [Range(0f, 1f)]
    [SerializeField] private float birdsScatterVolume = 0.8f;

    // Audio sources
    private AudioSource themeSource;
    private List<AudioSource> ambientSources = new List<AudioSource>();
    private AudioSource momentSource;

    // =====================================================================
    // UNITY LIFECYCLE
    // =====================================================================
    private void Awake()
    {
        // Create audio sources
        themeSource = gameObject.AddComponent<AudioSource>();
        momentSource = gameObject.AddComponent<AudioSource>();
        momentSource.playOnAwake = false;
        momentSource.spatialBlend = 0f;

        // Create ambient sources for each clip
        for (int i = 0; i < ambientClips.Count; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.clip = ambientClips[i];
            source.volume = ambientVolumes.Count > i ? ambientVolumes[i] : 1f;
            source.loop = ambientLoops.Count > i ? ambientLoops[i] : true;
            ambientSources.Add(source);
        }
    }

    private void Start()
    {
        PlayTheme();
        StartAmbient();
    }

    private void OnDestroy()
    {
        StopAll();
    }

    // =====================================================================
    // AUDIO CONTROL METHODS
    // =====================================================================

    public void PlayTheme()
    {
        if (mainThemeClip == null) return;
        themeSource.clip = mainThemeClip;
        themeSource.volume = mainThemeVolume;
        themeSource.loop = mainThemeLoop;
        themeSource.Play();
    }

    public void StartAmbient()
    {
        for (int i = 0; i < ambientSources.Count; i++)
        {
            if (ambientClips[i] != null)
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
    // BIG MOMENT — what happens in THIS map during limit break, death, posture break
    // =====================================================================
    public void OnBigMoment()
    {
        if (birdsScatterClip == null) return;
        momentSource.PlayOneShot(birdsScatterClip, birdsScatterVolume);
    }

    // =====================================================================
    // PUBLIC API — easy access methods
    // =====================================================================
    public void TriggerBigMoment()
    {
        OnBigMoment();
    }

    public void PlayMainTheme()
    {
        PlayTheme();
    }

    public void StartAmbientSounds()
    {
        StartAmbient();
    }

    public void StopAllAudio()
    {
        StopAll();
    }
}
