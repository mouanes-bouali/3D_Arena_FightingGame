using UnityEngine;


public interface Ihealth 
{
    int CurrentHealth{get;}
    int MaxHealth{get;} 
    bool IsAlive{get;}   
void takeDamage(float damage);
void heal(float amount);
bool isDead();
}
