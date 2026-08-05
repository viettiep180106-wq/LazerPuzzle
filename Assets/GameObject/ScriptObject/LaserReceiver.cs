using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserReceiver : TileBase
{
    private Color activeColor = Color.green;
    private Color inactiveColor = Color.yellow;
    private SpriteRenderer spriteRenderer;
    private bool isHitThisFrame = false;
    private bool isActivated = false;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = inactiveColor;
    }
    public void ActiveReceiver()
    {
        isHitThisFrame = true;
        if (!isActivated)
        {
            isActivated = true; 
            spriteRenderer.color = activeColor;
            GameManager.Instance.ReceiverActivated();
        }
    }
    public void DeactiveReceiver()
    {
        if (isActivated)
        {
            isActivated = false;
            spriteRenderer.color = inactiveColor;
            GameManager.Instance.ReceiverDeactivated();
        }
    }
    private void LateUpdate()
    {

        if (isActivated == true && isHitThisFrame == false)
        {
            DeactiveReceiver(); 
        }

        isHitThisFrame = false;
    }
}
