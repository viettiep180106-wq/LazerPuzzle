using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public LevelData levelToLoad;
    //thêm
    public Booster tiep;
    //hết
    [Tooltip("Kéo object LevelContainer trên Hierarchy vào đây")]
    public Transform levelContainer;

    private List<GameObject> spawnedTiles = new List<GameObject>();
    public float cellSize = 1f;
    public float padding = 0f;
    private void Awake()
    {
        instance = this;
    }
   

    public void LoadLevel(LevelData data)
    {
        ClearLevel();
        //thêm
        tiep.GetDataMirror(data);
        RandomSpawnMirorTiles(data);
        //hết
        Camera cam = Camera.main;
        if (cam == null) return;

        // 1. TÍNH FINAL SCALE GIỐNG HỆT GRID VISUAL
        float screenHeight = 2f * cam.orthographicSize;
        float screenWidth = screenHeight * cam.aspect;
        float scaleX = (screenWidth - padding) / (data.gridWidth * cellSize);
        float scaleY = (screenHeight - padding) / (data.gridHeight * cellSize);
        float finalScale = Mathf.Min(scaleX, scaleY);

        //  BÍ QUYẾT: Ép Scale và Vị trí của Container giống hệt Grid Visual
        levelContainer.localScale = new Vector3(finalScale, finalScale, 1f);
        levelContainer.position = Vector3.zero;

        // 2. TÍNH ĐỘ LỆCH TÂM GIỐNG HỆT GRID VISUAL
        float offsetX = (data.gridWidth - 1) * cellSize / 2f;
        float offsetY = (data.gridHeight - 1) * cellSize / 2f;

        foreach (TileSpawnData tileData in data.tilesToSpawn)
        {
            if (tileData.tilePrefab != null)
            {
                // Đẻ object và nhét ngay vào Container
                GameObject newTile = Instantiate(tileData.tilePrefab);
                newTile.transform.SetParent(levelContainer);

                //  TÍNH TỌA ĐỘ LOCAL CHUẨN XÁC Y NHƯ LÚC DÙNG CỌ VẼ
                float localX = (tileData.position.x * cellSize) - offsetX;
                float localY = (tileData.position.y * cellSize) - offsetY;

                newTile.transform.localPosition = new Vector3(localX, localY, 0f);
                newTile.transform.localRotation = Quaternion.Euler(0f, 0f, tileData.rotationZ);

                //  ÉP SCALE ĐỘC LẬP (Không cần * finalScale vì Container đã lo việc đó)
                SpriteRenderer sr = newTile.GetComponent<SpriteRenderer>();
                if (sr != null && sr.sprite != null)
                {
                    float spriteWidth = sr.sprite.bounds.size.x;
                    float spriteHeight = sr.sprite.bounds.size.y;

                    float newScaleX = cellSize / spriteWidth;
                    float newScaleY = cellSize / spriteHeight;

                    newTile.transform.localScale = new Vector3(newScaleX, newScaleY, 1f);
                }

                spawnedTiles.Add(newTile);
            }
        }

        Debug.Log($"<color=yellow> ĐÃ LOAD LEVEL: {data.name} (Đồng bộ 100% với GridVisual)</color>");
    }

    private void ClearLevel()
    {
        foreach (GameObject tile in spawnedTiles)
        {
            Destroy(tile);
        }
        spawnedTiles.Clear();
    }
    /// thêm 
    public List<GameObject> GetSpawn()
    {
        return spawnedTiles;
    }
    public void RandomSpawnMirorTiles(LevelData data)
    {
        int[]Angle = {0,90,180,270};
        // thay đổi dữ liệu gốc khi chạy
        foreach(TileSpawnData item in data.tilesToSpawn)
        {
            TileBase test1 = item.tilePrefab.GetComponent<TileBase>();
            if(test1 is MirrorTile)
            {
                Debug.Log("booster_có mirror để đảo nhé");
                int x =0;
                for(int i = 0; i <4; i++)
                {
                    if(item.rotationZ == Angle[i]){
                        x =i;
                        break;
                    }
                }
                int indexAngle = Random.Range(0,4);
                if(indexAngle == x)
                {
                    if(x<3)item.rotationZ = Angle[x+1];
                    else item.rotationZ = Angle[x-1];
                }
                else
                {
                    item.rotationZ = Angle[indexAngle];
                }
            }
        }
    }
    //hết
}