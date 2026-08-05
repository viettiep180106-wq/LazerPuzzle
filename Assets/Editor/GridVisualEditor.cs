using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GridVisual))]
public class GridVisualEditor : Editor
{
    private int selectedBrushIndex = -1;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(20);
        EditorGUILayout.HelpBox(
            "CÁCH SỬ DỤNG CỌ VẼ:\n" +
            "1. Nhìn sang màn hình Scene (Góc trái trên cùng).\n" +
            "2. Click chọn một loại khối.\n" +
            "3. Giữ SHIFT + CLICK CHUỘT TRÁI để VẼ.\n" +
            "4. Giữ CTRL + CLICK CHUỘT TRÁI để XÓA.", MessageType.Info);
    }

    private void OnSceneGUI()
    {
        GridVisual grid = (GridVisual)target;

        // 1. VẼ THANH CÔNG CỤ (PALETTE)
        Handles.BeginGUI();
        GUILayout.BeginArea(new Rect(10, 10, 200, 400));
        GUILayout.Label("🎨 BẢNG CỌ VẼ", EditorStyles.boldLabel);

        if (grid.palettePrefabs == null || grid.palettePrefabs.Length == 0)
        {
            GUILayout.Label("Hãy kéo Prefab vào mảng Palette Prefabs\ntrong Inspector!");
        }
        else
        {
            for (int i = 0; i < grid.palettePrefabs.Length; i++)
            {
                if (grid.palettePrefabs[i] == null) continue;

                GUI.backgroundColor = (selectedBrushIndex == i) ? Color.green : Color.white;
                if (GUILayout.Button(grid.palettePrefabs[i].name, GUILayout.Height(30)))
                {
                    selectedBrushIndex = (selectedBrushIndex == i) ? -1 : i;
                }
            }
            GUI.backgroundColor = Color.white;
        }
        GUILayout.EndArea();
        Handles.EndGUI();

        // 2. XỬ LÝ VẼ/XÓA CHUẨN XÁC TỌA ĐỘ
        Event e = Event.current;
        if (!e.shift && !e.control) return;

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Plane plane = new Plane(Vector3.forward, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            // Tọa độ chuột ngoài thế giới
            Vector3 worldMousePos = ray.GetPoint(distance);

            // 🌟 CHÌA KHÓA: Chuyển tọa độ thế giới về tọa độ Local của Grid
            Vector3 localMousePos = grid.transform.InverseTransformPoint(worldMousePos);

            float offsetX = (grid.gridWidth - 1) * grid.cellSize / 2f;
            float offsetY = (grid.gridHeight - 1) * grid.cellSize / 2f;

            float rawX = localMousePos.x + offsetX;
            float rawY = localMousePos.y + offsetY;

            int gridX = Mathf.RoundToInt(rawX / grid.cellSize);
            int gridY = Mathf.RoundToInt(rawY / grid.cellSize);

            if (gridX >= 0 && gridX < grid.gridWidth && gridY >= 0 && gridY < grid.gridHeight)
            {
                // Tọa độ Snap chuẩn trong môi trường Local
                Vector3 localSnapPos = new Vector3(gridX * grid.cellSize - offsetX, gridY * grid.cellSize - offsetY, 0);

                // Chuyển lại ra World để vẽ cái khung ngắm màu đỏ/xanh cho khớp với Grid đang bị scale
                Vector3 worldSnapPos = grid.transform.TransformPoint(localSnapPos);
                Vector3 handleSize = new Vector3(grid.cellSize * grid.transform.localScale.x, grid.cellSize * grid.transform.localScale.y, 0);

                Handles.color = e.shift ? Color.green : Color.red;
                Handles.DrawWireCube(worldSnapPos, handleSize);

                if (e.type == EventType.MouseDown && e.button == 0)
                {
                    // VẼ
                    if (e.shift && selectedBrushIndex >= 0 && selectedBrushIndex < grid.palettePrefabs.Length)
                    {
                        GameObject brushPrefab = grid.palettePrefabs[selectedBrushIndex];
                        if (brushPrefab != null)
                        {
                            RemoveTileAt(grid, localSnapPos);

                            GameObject newTile = (GameObject)PrefabUtility.InstantiatePrefab(brushPrefab);
                            Undo.RegisterCreatedObjectUndo(newTile, "Paint Tile");

                            newTile.transform.parent = grid.transform;
                            // 🌟 ÉP VÀO LOCAL POSITION THAY VÌ POSITION
                            newTile.transform.localPosition = localSnapPos;
                            newTile.transform.localRotation = Quaternion.identity;

                            SpriteRenderer sr = newTile.GetComponent<SpriteRenderer>();
                            if (sr != null && sr.sprite != null)
                            {
                                float spriteWidth = sr.sprite.bounds.size.x;
                                float spriteHeight = sr.sprite.bounds.size.y;
                                float newScaleX = grid.cellSize / spriteWidth;
                                float newScaleY = grid.cellSize / spriteHeight;
                                newTile.transform.localScale = new Vector3(newScaleX , newScaleY, 1f);
                            }
                        }
                        e.Use();
                    }
                    // XÓA
                    else if (e.control)
                    {
                        RemoveTileAt(grid, localSnapPos);
                        e.Use();
                    }
                }
            }
        }
        SceneView.RepaintAll();
    }

    private void RemoveTileAt(GridVisual grid, Vector3 localPos)
    {
        TileBase[] allTiles = grid.GetComponentsInChildren<TileBase>();
        foreach (TileBase t in allTiles)
        {
            // So sánh khoảng cách trong môi trường Local
            if (Vector3.Distance(t.transform.localPosition, localPos) < 0.01f)
            {
                Undo.DestroyObjectImmediate(t.gameObject);
            }
        }
    }
}