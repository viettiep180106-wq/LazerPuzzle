using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class Booster : MonoBehaviour
{
    public Button btn;
    private Dictionary<int,float>ansewMirror = new Dictionary<int, float>();
    private void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(CheckAnsew);
    }
    public void GetDataMirror(LevelData data)
    {
        int i=0;
        foreach(TileSpawnData item in data.tilesToSpawn)
        {
            TileBase test = item.tilePrefab.GetComponent<TileBase>();
            MirrorTile mirror = test as MirrorTile;
            if(test is MirrorTile && mirror.IsTrue)
            {
                Debug.Log("booster_có mirror nhé");
                ansewMirror[i] =item.rotationZ;
                i++;
            }
        }
    }
    // hàm này chạy khi được click Booster
    public void CheckAnsew()
    {
        Debug.Log("OK");
        int max = 0;
        if(ansewMirror.Count==1)max =1;
        else max = ansewMirror.Count/2;
        if(max >3)max=3;
        int[]listidx = new int[ansewMirror.Count];
        System.Random rand = new System.Random();
        for(int i = 0; i < ansewMirror.Count; i++)
        {
            listidx[i]=i;
        }
        for(int i = 0; i < max; i++)
        {
            int j = rand.Next(i, ansewMirror.Count);
            int temp = listidx[i];
            listidx[i] = listidx[j];
            listidx[j] = temp;
        }
        int []result =new int[max];
        for(int i = 0; i < max; i++)
        {
            result[i] = listidx[i];
        }
        List<GameObject> objects = LevelManager.instance.GetSpawn();
        int t =0;int b =0;
        foreach(var a in objects)
        {
            TileBase test = a.GetComponent<TileBase>();
            if(test is MirrorTile)
            {
                MirrorTile mirror = test as MirrorTile;
                Debug.Log("booster_có để check nhé");
                
                if (t == result[b]&& mirror.IsTrue)
                {
                    a.transform.localRotation = Quaternion.Euler(0, 0, ansewMirror[t]);
                    b++;
                    if(b==result.Count())break;
                }
                t++;
                if(ansewMirror.Count ==t)break;
            }
        }

    }
    
}
