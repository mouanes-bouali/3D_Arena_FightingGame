using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Reads CharacterHUD data and pushes values into shader materials every frame.
/// Uses UI Image components — assign your three bar Images in Inspector.
/// </summary>
public class HUDRenderer : MonoBehaviour
{
    [Header("Which side")]
    [SerializeField] private bool isLeftSide = true;

    [Header("Bar Images — assign your UI Images here")]
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Image postureBarImage;
    [SerializeField] private Image spiritBarImage;

    // Private material instances — so we don't modify shared materials
    private Material healthMat;
    private Material postureMat;
    private Material spiritMat;

    // Cached shader property IDs for performance
    private static readonly int FillID            = Shader.PropertyToID("_Fill");
    private static readonly int GhostFillID       = Shader.PropertyToID("_GhostFill");
    private static readonly int IsPostureBrokenID = Shader.PropertyToID("_IsPostureBroken");
    private static readonly int Section1ID        = Shader.PropertyToID("_Section1Active");
    private static readonly int Section2ID        = Shader.PropertyToID("_Section2Active");
    private static readonly int Section3ID        = Shader.PropertyToID("_Section3Active");

    // =====================================================================
    // INIT — create unique material instances from each Image
    // =====================================================================
    private void Start()
    {
        // Instantiate materials so each bar has its own independent copy
        if (healthBarImage  != null) healthMat  = Instantiate(healthBarImage.material);
        if (postureBarImage != null) postureMat = Instantiate(postureBarImage.material);
        if (spiritBarImage  != null) spiritMat  = Instantiate(spiritBarImage.material);

        // Assign instanced materials back to the Images
        if (healthBarImage  != null) healthBarImage.material  = healthMat;
        if (postureBarImage != null) postureBarImage.material = postureMat;
        if (spiritBarImage  != null) spiritBarImage.material  = spiritMat;

        // Posture bar orange tint
        if (postureMat != null)
        {
            postureMat.SetColor("_BarColor",  new Color(0.9f, 0.5f, 0.1f, 1f));
            postureMat.SetColor("_GlowColor", new Color(1.0f, 0.8f, 0.2f, 1f));
        }
    }

    // =====================================================================
    // UPDATE — push HUD data to shaders every frame
    // =====================================================================
    private void Update()
    {
        if (HUDManager.Instance == null) return;

        CharacterHUD hud = isLeftSide
            ? HUDManager.Instance.LeftHUD
            : HUDManager.Instance.RightHUD;

        if (hud == null) return;
  
        // Health bar
        if (healthMat != null)
        {
            healthMat.SetFloat(FillID,      hud.HealthFill);
            healthMat.SetFloat(GhostFillID, hud.GhostFill);
        }

        // Posture bar
        if (postureMat != null)
        {
            postureMat.SetFloat(FillID,            hud.PostureFill);
            postureMat.SetFloat(GhostFillID,       hud.PostureFill);
            postureMat.SetFloat(IsPostureBrokenID, hud.IsPostureBroken ? 1f : 0f);
        }

        // Spirit bar
        if (spiritMat != null)
        {
            spiritMat.SetFloat(FillID,     hud.SpiritFill);
            spiritMat.SetFloat(Section1ID, hud.Section1Active ? 1f : 0f);
            spiritMat.SetFloat(Section2ID, hud.Section2Active ? 1f : 0f);
            spiritMat.SetFloat(Section3ID, hud.Section3Active ? 1f : 0f);
        }
    }
}