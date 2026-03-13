using UnityEngine;

public abstract class States 
{
    protected AiBrain aiBrain;
    protected BlackBoard blackBoard;

    protected AIInputHandler aiInput;

    protected States (AiBrain aB,BlackBoard bB,AIInputHandler input)
    {
        this.aiBrain=aB;
        this.aiInput=input;
        this.blackBoard=bB;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public abstract void Start();
   

    // Update is called once per frame
    public abstract void  Tick();

    public abstract void Exit();
    
}
