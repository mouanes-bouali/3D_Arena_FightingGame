using UnityEngine;

/// <summary>
/// Tracks one character's UI data — health, posture, spirit.
/// No images or UI components here — just clean data with smooth lerping.
/// When you add visuals later, read from the public properties below.
///
/// WHAT IT EXPOSES FOR YOUR FUTURE UI/SHADER:
///   HealthFill    → 0 to 1 (smooth)
///   GhostFill     → 0 to 1 (trails behind health for damage feedback)
///   PostureFill   → 0 to 1 (smooth)
///   SpiritFill    → 0 to 1 (smooth, divide into 3 sections yourself)
///   IsPostureBroken → bool
///   CharacterIcon   → Sprite from CharacterProfile
/// </summary>
public class CharacterHUD : MonoBehaviour
{
    // =====================================================================
    // SETTINGS
    // =====================================================================
    [Header("Animation Speeds")]
    [SerializeField] private float healthLerpSpeed  = 5f;
    [SerializeField] private float ghostLerpSpeed   = 2f;
    [SerializeField] private float ghostDelay       = 0.5f;
    [SerializeField] private float postureLerpSpeed = 8f;
    [SerializeField] private float spiritLerpSpeed  = 6f;

    // =====================================================================
    // PUBLIC DATA — read these in your UI/shader later
    // =====================================================================
    public float  HealthFill       { get; private set; } = 1f;
    public float  GhostFill        { get; private set; } = 1f;
    public float  PostureFill      { get; private set; } = 1f;
    public float  SpiritFill       { get; private set; } = 2f;
    public bool   IsPostureBroken  { get; private set; } = false;
    public Sprite CharacterIcon    { get; private set; }
    public string CharacterName    { get; private set; }

    // Spirit section states — true when that section is fully charged
    public bool Section1Active => SpiritFill >= 0.33f;
    public bool Section2Active => SpiritFill >= 0.66f;
    public bool Section3Active => SpiritFill >= 0.99f;

    // =====================================================================
    // PRIVATE STATE
    // =====================================================================
    private CharacterBase character;

    private float targetHealth  = 1f;
    private float targetPosture = 0.9f;
    private float targetSpirit  = 0.3f;
    private float ghostTimer    = 0f;

    // =====================================================================
    // ASSIGN CHARACTER — called by HUDManager at match start
    // =====================================================================
    public void SetCharacter(CharacterBase newCharacter)
    {
        if (character != null)
            UnsubscribeFromEvents();

        character = newCharacter;
        if (character == null) return;

        // Read icon and name from CharacterBootstrap profile
        var bootstrap = character.GetComponent<CharacterBootstrap>();
        if (bootstrap?.GetProfile() != null)
        {
            CharacterIcon = bootstrap.GetProfile().characterIcon;
            CharacterName = bootstrap.GetProfile().characterName;
        }

        ResetData();
        SubscribeToEvents();
    }

    public void ClearCharacter()
    {
        UnsubscribeFromEvents();
        character = null;
        ResetData();
    }

    // =====================================================================
    // EVENTS
    // =====================================================================
    private void SubscribeToEvents()
    {
        CharacterBase.OnHealthChanged  += HandleHealthChanged;
        CharacterBase.OnPostureChanged += HandlePostureChanged;
        CharacterBase.OnPostureBroken  += HandlePostureBroken;
    }

    private void UnsubscribeFromEvents()
    {
        CharacterBase.OnHealthChanged  -= HandleHealthChanged;
        CharacterBase.OnPostureChanged -= HandlePostureChanged;
        CharacterBase.OnPostureBroken  -= HandlePostureBroken;
    }

    private void OnDisable() => UnsubscribeFromEvents();

    // =====================================================================
    // HANDLERS — only react to OUR character
    // =====================================================================
    private void HandleHealthChanged(CharacterBase owner, float newHP)
    {
        if (owner != character) return;
        targetHealth = newHP / character.MaxHP;
        ghostTimer   = ghostDelay;
    }

    private void HandlePostureChanged(CharacterBase owner, float newPosture)
    {
        if (owner != character) return;
        targetPosture    = newPosture / character.MaxPostureGauge;
        IsPostureBroken  = false;
    }

    private void HandlePostureBroken(CharacterBase owner,GameObject gameObject)
    {
        if (owner != character) return;
        IsPostureBroken = true;
    }

    // =====================================================================
    // UPDATE — smooth lerping every frame
    // =====================================================================
    private void Update()
    {
        if (character == null) return;

        // Health — smooth fill
        HealthFill = Mathf.Lerp(HealthFill, targetHealth, Time.deltaTime * healthLerpSpeed);

        // Ghost — waits then slowly catches up
        if (ghostTimer > 0f)
            ghostTimer -= Time.deltaTime;
        else
            GhostFill = Mathf.Lerp(GhostFill, targetHealth, Time.deltaTime * ghostLerpSpeed);

        // Posture — smooth fill
        PostureFill = Mathf.Lerp(PostureFill, targetPosture, Time.deltaTime * postureLerpSpeed);

        // Spirit — read directly from character
       targetSpirit = character.SpiritGauge / character.MaxSpiritBars ;  // MaxSpirit = spiritMaxBars
SpiritFill = Mathf.Lerp(SpiritFill, targetSpirit, Time.deltaTime * spiritLerpSpeed);
    }

    // =====================================================================
    // RESET
    // =====================================================================
    private void ResetData()
    {
        HealthFill      = 1f;
        GhostFill       = 1f;
        PostureFill     = 0f;
        SpiritFill      = 0.5f;
        IsPostureBroken = false;
        targetHealth    = 1f;
        targetPosture   = 0f;
        targetSpirit    = 0f;
        ghostTimer      = 0f;
    }
}