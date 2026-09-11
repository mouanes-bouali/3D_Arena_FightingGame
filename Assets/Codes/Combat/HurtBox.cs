using UnityEngine;

public class HurtBox : MonoBehaviour
{Collider hurtBoxCollider;
   private GameObject ThisPlayer;
    public HurtBox(Collider collider)
    {
        hurtBoxCollider=collider;
    }
   void OnTriggerEnter(Collider other)
{
    if (other.gameObject == ThisPlayer) return;
    if (other.transform.IsChildOf(ThisPlayer.transform)) return;

    CharacterBase character = other.GetComponent<CharacterBase>();
    if (character == null) return;

    // Debug.Log("object detected"+other.name); // REMOVED: Causes GC alloc
    CharacterEvents.RaiseHitCollider(ThisPlayer, other.gameObject);
}
    void OnTriggerExit(Collider other)
    {
      
    }
    public void Enable()
    {
        hurtBoxCollider.enabled=true;
    }
    
    public void Disable()
    {
        hurtBoxCollider.enabled=false;
    }
     public void SetColider(Collider collider)
    {
        hurtBoxCollider=collider;
    }
    public  void SetSelf(GameObject gameObject)
    {
        ThisPlayer=gameObject;
    }

}
