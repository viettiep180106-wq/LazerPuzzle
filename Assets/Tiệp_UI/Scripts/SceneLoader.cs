using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    private LevelData data;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveLevelData(LevelData d)
    {
        data = d;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(sceneName);
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GamePlayScene")
        {
            if (LevelManager.instance != null)
            {
                LevelManager.instance.LoadLevel(data);
            }
            else
            {
                Debug.LogError("LevelManager chưa tồn tại!");
            }
        }

        SceneManager.sceneLoaded -= OnSceneLoaded; 
    }
}