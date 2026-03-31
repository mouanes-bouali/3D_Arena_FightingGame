using UnityEngine;

public interface IInputHandler 
{ 
     PlayerInputData PeekInput();
    
     PlayerInputData ConsumeInput();
    
}
