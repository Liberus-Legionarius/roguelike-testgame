using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "RoomData", menuName = "Scriptable Objects/RoomData")]
public class RoomData : ScriptableObject
{
    public RoomType roomType;
    public RoomGrid[] table;
    public bool[,] doorsPos;
    public GameObject[] cells;
    public DoorHider doorToWall;
    public Vector2Int specialObjectPos;
    public GameObject specialObject;
    public Vector2Int[] objsPos;
    public ObjData[] objs;
    public Vector2Int[] enemiesPos;
    public GameObject[] enemies;

    static Dictionary<int, CellType> intToCell = new Dictionary<int, CellType> { { 0, CellType.Default }, { 1, CellType.Wall }, { 2, CellType.Door }, { 3, CellType.Object }, { -1, CellType.None } };
    public static Dictionary<int, CellType> IntToCell { get => intToCell; }
}

public enum CellType { None, Default, Column, BadCell, Void, Wall, Door, Object, ConcreteObject}

[Serializable]
public class RoomGrid
{
    public int[] row;
}

[Serializable]
public class ObjData
{
    public GameObject[] objVariants;
}

[Serializable]
public class DoorHider
{
    [SerializeField] GameObject[] doors;
    [SerializeField] GameObject[] walls;

    public GameObject GetWall(GameObject door)
    {
        return walls[doors.ToList().IndexOf(door)];
    }
}