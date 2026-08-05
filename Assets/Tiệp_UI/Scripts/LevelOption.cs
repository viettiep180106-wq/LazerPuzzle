using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelOption : MonoBehaviour
{
    private LevelData data =null;
    private string nameScene ="GamePlayScene";
    [Header("Setting")]
    public Button btn;
    public TextMeshProUGUI IdLevel;
    private void Awake()
    {
        btn = GetComponent<Button>();
        IdLevel = GetComponentInChildren<TextMeshProUGUI>();
    }
    public void SetUp(LevelData d,int idx)
    {
        data = d;if(data==null)Debug.Log("Chưa được gán");
        IdLevel.text = idx.ToString();
        btn.onClick.AddListener(OnClickOptionLv);
    }
    public void OnClickOptionLv()
    {
        AudioClip clip = AudioManager.Instance.BtnLevel;
        AudioManager.Instance.PlayOneShot(clip);
        SceneLoader.Instance.SaveLevelData(data);
        SceneLoader.Instance.LoadScene(nameScene);
    }
}
