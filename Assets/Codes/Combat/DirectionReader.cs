using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DirectionReader
{
    private Mouse  currentCursor;
    private Camera mainCamera;
    private GameObject up;
     private GameObject down;
      private GameObject left;
       private GameObject right;

    public DirectionReader(Mouse mouse, Camera camera)
    {
        currentCursor = mouse;
        mainCamera    = camera;
    }

    public IEnumerator Read(float readTime, Action<AttackDirection> onComplete)
    {
        Cursor.lockState = CursorLockMode.None;
        mainCamera.transform.rotation= new Quaternion();

        float   timer   = 0f;
        Vector2 lastPos = currentCursor.position.ReadValue();

        while (timer < readTime)
        {
            lastPos = currentCursor.position.ReadValue();
            timer  += Time.deltaTime;
            yield return null;
        }

        

        onComplete(GetDirection(lastPos));
    }

    private AttackDirection GetDirection(Vector2 pos)
    {
        if (pos.y > Screen.height * 0.66f) return AttackDirection.Up;
        if (pos.y < Screen.height * 0.33f) return AttackDirection.Down;
        if (pos.x < Screen.width  * 0.33f) return AttackDirection.Left;
        if (pos.x > Screen.width  * 0.66f) return AttackDirection.Right;
        return AttackDirection.None;
    }
    public void RenderArrow(AttackDirection direction)
{
    
    GameObject target = direction switch
    {
        AttackDirection.Up    => up,
        AttackDirection.Down  => down,
        AttackDirection.Left  => left,
        AttackDirection.Right => right,
        _                     => null
    };

    if (target == null) return;

    target.SetActive(true);
    Debug.Log(" target "+target);
    target.GetComponent<ParticleSystem>().Play();
}

public void HideAllArrows()
{
    up?.SetActive(false);
    down?.SetActive(false);
    left?.SetActive(false);
    right?.SetActive(false);
}

    public void SetUp(GameObject particle) => up=particle;
    public void SetDown(GameObject particle) => down=particle;
    public void SetLeft(GameObject particle) => left=particle;
    public void SetRight(GameObject particle) => right=particle;
}