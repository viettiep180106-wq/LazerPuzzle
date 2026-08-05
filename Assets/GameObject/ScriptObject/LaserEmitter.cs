using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserEmitter : TileBase
{
    [Header("Laser Setting")]
    public int maxBound = 10;
    public float maxLenght = 50f;
    private LineRenderer lineRenderer;
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        DrawLaser();
    }
    void DrawLaser()
    {
        int pointsCount = 1;
        lineRenderer.positionCount = pointsCount;
        lineRenderer.SetPosition(0, transform.position);
        Vector2 currentPos = transform.position;
        Vector2 currentDir = transform.right;
        for(int i = 0;i<maxBound;i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPos, currentDir,maxLenght);
            if(hit.collider != null)
            {
                pointsCount++;
                lineRenderer.positionCount = pointsCount;
                lineRenderer.SetPosition(pointsCount - 1, hit.point);
                if(hit.collider.TryGetComponent(out MirrorTile mirror))
                {
                    currentDir = Vector2.Reflect(currentDir, hit.normal);
                    currentPos = hit.point + currentDir * 0.01f;
                }
                else if (hit.collider.TryGetComponent(out LaserReceiver receiver))
                {
                    receiver.ActiveReceiver();
                    break;
                }
                else
                {
                    break;
                }

            }
            else
            {
                pointsCount++;
                lineRenderer.positionCount = pointsCount;
                lineRenderer.SetPosition(pointsCount - 1, currentPos + currentDir * maxLenght);
                break;
            }
        }
    }
}
