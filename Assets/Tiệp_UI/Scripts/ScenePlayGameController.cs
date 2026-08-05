using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScenePlayGameController : MonoBehaviour
{
    public Button Resume;
    public Button Quit;
    public Button Setting;
    public Image img;
    private void Awake()
    {
        Resume.onClick.AddListener(OnClickResume);
        Quit.onClick.AddListener(OnClickQuit);
        Setting.onClick.AddListener(OnClickSetting);
    }
    void Start()
    {
        img.gameObject.SetActive(false);
    }
    public void OnClickResume()
    {
        img.gameObject.SetActive(false);
    }
    public void OnClickQuit()
    {
        SceneLoader.Instance.LoadScene("HomeScene");
    }
    public void OnClickSetting()
    {
        img.gameObject.SetActive(true);
    }
}
