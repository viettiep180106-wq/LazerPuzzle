using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeController : MonoBehaviour
{
    [Header("Setting")]
    public List<LevelData> listData = new List<LevelData>();
    public LevelOption OriginalPrefab;
    public RectTransform content;
    private List<LevelOption> optLevel = new List<LevelOption>();
    private void Start()
    {
        SetUp();
    }
    public void SetUp()
    {
        int i=0;
        foreach(LevelData level in listData)
        {
            i++;
            LevelOption prefab = Instantiate(OriginalPrefab);
            prefab.SetUp(level,i);
            prefab.transform.SetParent(content, false);
            optLevel.Add(prefab);
        }
    }
}
