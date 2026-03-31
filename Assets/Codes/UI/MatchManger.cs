using UnityEngine;

public class MatchManger : MonoBehaviour
{
    [SerializeField] private CharacterBase Leftplayer;
    [SerializeField] private CharacterBase Rightplayer;
    private HUDManager hudManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {hudManager = FindAnyObjectByType<HUDManager>();
        if (hudManager != null)
        {
            hudManager.AssignCharacters(Leftplayer,Rightplayer);}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
