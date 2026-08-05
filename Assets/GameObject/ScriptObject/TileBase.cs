using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TileBase : MonoBehaviour
{
    [HideInInspector]
    public Vector2Int gridPosition;
    public virtual void OnInteract()
    {

    }
}
