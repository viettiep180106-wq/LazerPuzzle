using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class TileSpawnData
{
    public GameObject tilePrefab;
    public Vector2Int position;
    public float rotationZ;
}
[CreateAssetMenu(fileName ="Level_XX",menuName ="Laser Puzzle/Level Data")]
public class LevelData: ScriptableObject
{
    public int levelID;
    public int gridWidth = 5;
    public int gridHeight = 5;
    public List<TileSpawnData> tilesToSpawn;
}

