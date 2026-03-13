using UnityEngine;

public class DefendHandler 
{
   bool Isblocking;
    
void SetDefendON() => Isblocking=true;
void SetDefendOff()=> Isblocking=false;
public void SetDefend(bool state)=> Isblocking=state;
public bool GetDefendState()=>  Isblocking;
}
public enum DefendResult
{
    Success,
    Perfect,
    Failed
}