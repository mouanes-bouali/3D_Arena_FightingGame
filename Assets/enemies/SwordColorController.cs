using UnityEngine;

public class SwordColorController : MonoBehaviour
{
    [Header("Sword Settings")]
    private CombatScript combat;
    private string colorstance = "blue";
    public float mvtDurationBlue=0.7f;
    public float mvtDurationRed=0.03f;

     public Renderer swordRenderer;         // MeshRenderer of sword
    public ParticleSystem swordParticles;      // Particle system for sword effects
    public ParticleSystem swordParticles1;
    public ParticleSystem swordParticles2;
    public ParticleSystem swordParticles3;
        private Material swordMat;
        public Color red = Color.white;
        public Color blue = Color.white;


        public Animator animator;
    public float animationSpeed = 1f;



    void    Start()
    { swordMat = swordRenderer.material;

     if (animator != null)
        {
            animator.speed = animationSpeed;
        }
        StanceColor("blue");
        combat = FindAnyObjectByType<CombatScript>();
        if (combat == null)
        {
            Debug.LogError("CombatScript component not found on the GameObject.");
        }
    }
    void Update(){
            animator.speed = animationSpeed;

          if (Input.GetKeyDown(KeyCode.Alpha1))
            StanceColor("blue");

        if (Input.GetKeyDown(KeyCode.Alpha2))
           StanceColor("red");

        if(colorstance=="blue"){
            combat.movementDuration=mvtDurationBlue;
            combat.attackCooldown=1f;
            animationSpeed = 0.9f; 
        }  
        else if(colorstance=="red"){
            combat.movementDuration=mvtDurationRed;
            combat.attackCooldown=0.6f;
            animationSpeed = 1f; 
    }
    
      
    
    }

   



    public void StanceColor(string stance) 
    { colorstance = stance;
        if (stance == "red")
        {
            swordMat.color = red;
            swordMat.SetColor("_EmissiveColor", red *110f);
            swordParticles.startColor = red;
            swordParticles1.startColor = red;
            swordParticles2.startColor = red;
            swordParticles3.startColor = red;
        }
        else if (stance == "blue")
        {
            swordMat.color = blue;
            swordMat.SetColor("_EmissiveColor", blue * 110f);
            swordParticles.startColor = blue;
            swordParticles1.startColor = blue;
            swordParticles2.startColor = blue;  
            swordParticles3.startColor = blue;

        }
        
    }

   
} 
