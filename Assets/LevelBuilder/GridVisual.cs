using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GridVisual : MonoBehaviour
{
    public int gridWidth = 5;
    public int gridHeight = 5;
    public float cellSize = 1f;
    public float padding = 1f;
    public LevelData levelDataToSave;


    [Header("🎨 BẢNG MÀU CỌ VẼ (Kéo các Prefab vào đây)")]
    public GameObject[] palettePrefabs;
    // 🌟 HÀM TÍNH TOÁN ĐỘ LỆCH (Giúp dời tâm của lưới về đúng 0,0,0)
    private Vector2 GetCenterOffset()
    {
        float offsetX = (gridWidth - 1) * cellSize / 2f;
        float offsetY = (gridHeight - 1) * cellSize / 2f;
        return new Vector2(offsetX, offsetY);
    }

    [ContextMenu("1. Tự động fit lưới cho đúng tỉ lệ")]
    public void FitGridToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float screenHeight = 2f * cam.orthographicSize;
        float screenWidth = screenHeight * cam.aspect;
        float scaleX = (screenWidth - padding) / (gridWidth * cellSize);
        float scaleY = (screenHeight - padding) / (gridHeight * cellSize);
        float finalScale = Mathf.Min(scaleX, scaleY);

        transform.localScale = new Vector3(finalScale, finalScale, 1);

        // 🌟 ÉP CHẶT GRID Ở TÂM VŨ TRỤ (0,0,0)
        transform.position = Vector3.zero;
    }

    [ContextMenu("2. Lưu level vào data")]
    public void SaveLevel()
    {
        if (levelDataToSave == null)
        {
            Debug.Log("Thiếu level");
            return;
        }
        if (levelDataToSave.tilesToSpawn == null)
        {
            levelDataToSave.tilesToSpawn = new List<TileSpawnData>();
        }
        levelDataToSave.tilesToSpawn.Clear();

        TileBase[] allTiles = GetComponentsInChildren<TileBase>();
        Vector2 offset = GetCenterOffset();
        levelDataToSave.gridHeight = gridHeight;
        levelDataToSave.gridWidth = gridWidth;
        foreach (TileBase tile in allTiles)
        {
            TileSpawnData data = new TileSpawnData();
#if UNITY_EDITOR
            data.tilePrefab = PrefabUtility.GetCorrespondingObjectFromSource(tile.gameObject);
#endif

            float rawX = tile.transform.localPosition.x + offset.x;
            float rawY = tile.transform.localPosition.y + offset.y;

            data.position = new Vector2Int(
                Mathf.RoundToInt(rawX / cellSize),
                Mathf.RoundToInt(rawY / cellSize)
            );
            data.rotationZ = tile.transform.localEulerAngles.z;
            levelDataToSave.tilesToSpawn.Add(data);
        }
#if UNITY_EDITOR
        EditorUtility.SetDirty(levelDataToSave);
        AssetDatabase.SaveAssets();
#endif
        Debug.Log("<color=green>Lưu level thành công!</color>");
    }

    [ContextMenu("3. Ép Scale các khối vừa khít lưới")]
    public void AutoScaleTiles()
    {
        TileBase[] allTiles = GetComponentsInChildren<TileBase>();
        int count = 0;

        foreach (TileBase tile in allTiles)
        {
            SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
#if UNITY_EDITOR
                Undo.RecordObject(tile.transform, "Auto Scale Tile");
#endif
                float spriteWidth = sr.sprite.bounds.size.x;
                float spriteHeight = sr.sprite.bounds.size.y;
                float newScaleX = cellSize / spriteWidth;
                float newScaleY = cellSize / spriteHeight;

                tile.transform.localScale = new Vector3(newScaleX * tile.transform.localScale.x, newScaleY * tile.transform.localScale.y, 1f);
                count++;
            }
        }
        Debug.Log($"<color=cyan>Đã ép Scale khít lưới cho {count} vật thể!</color>");
    }
    [ContextMenu("4. Xóa toàn bộ khối (Clear Level)")]
    public void ClearLevel()
    {
        TileBase[] allTiles = GetComponentsInChildren<TileBase>();

        if (allTiles.Length == 0)
        {
            Debug.Log("Lưới đã trống, không có gì để xóa!");
            return;
        }

        // Phải lặp ngược từ dưới lên để xóa an toàn trong Unity
        for (int i = allTiles.Length - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            Undo.DestroyObjectImmediate(allTiles[i].gameObject); // Dùng cái này để có thể ấn Ctrl+Z
#else
            DestroyImmediate(allTiles[i].gameObject);
#endif
        }

        Debug.Log($"<color=red>Đã dọn dẹp sạch sẽ {allTiles.Length} khối trên lưới!</color>");
    }
    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 1f, 1f, 0.2f);

        Vector2 offset = GetCenterOffset();
        float startX = -offset.x - (cellSize / 2f);
        float startY = -offset.y - (cellSize / 2f);

        for (int x = 0; x <= gridWidth; x++)
        {
            Gizmos.DrawLine(new Vector3(startX + x * cellSize, startY, 0), new Vector3(startX + x * cellSize, startY + gridHeight * cellSize, 0));
        }
        for (int y = 0; y <= gridHeight; y++)
        {
            Gizmos.DrawLine(new Vector3(startX, startY + y * cellSize, 0), new Vector3(startX + gridWidth * cellSize, startY + y * cellSize, 0));
        }
    }
}