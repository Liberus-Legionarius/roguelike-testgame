using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    public string title;
    public FloorData[] floors;
}

[Serializable]
public class FloorData
{
    public string title;
    public RoomData[] start;
    public RoomData[] corridor;
    public RoomData[] combat;
    public RoomData[] hard;
    public RoomData[] market;
    public RoomData[] kladovka;
    public RoomData[] boss;
    public AudioResource music;
}