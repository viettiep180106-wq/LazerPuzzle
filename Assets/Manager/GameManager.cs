using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private int totalReceivers = 0;
    [SerializeField] private int activeReceiversCount = 0;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        totalReceivers = FindObjectsByType<LaserReceiver>(FindObjectsSortMode.None).Length;
    }
    public void ReceiverActivated()
    {
        activeReceiversCount++;
        
    }
    public void ReceiverDeactivated()
    {
        activeReceiversCount--;
    }
    private void CheckLevelComplete()
    {
        if(activeReceiversCount >= totalReceivers)
        {
            LevelComplete();
        }
    }
    public void LevelComplete()
    {
        Debug.Log("Chuc mung nam moi - Qua man!");
        // Code chuyển scene hoặc hiện UI Win ở đây
    }
}
