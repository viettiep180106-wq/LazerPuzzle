using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorTile : TileBase
{
    [SerializeField] private float rotationStep = 90f;
    // thêm
    public bool IsTrue =true;
    // hết
    public override void OnInteract()
    {
        RotateMirror();
    }
    public void RotateMirror()
    {
        transform.Rotate(0,0,rotationStep);
    }
}
