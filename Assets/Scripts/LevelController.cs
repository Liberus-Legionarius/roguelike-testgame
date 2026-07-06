using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using SRandom = System.Random;
using URandom = UnityEngine.Random;

public class LevelController : MonoBehaviour
{
    [SerializeField] LevelData[] levels;

    /*[SerializeField] RoomData[] starts;
    [SerializeField] RoomData[] coridors;
    [SerializeField] RoomData[] magazines;
    [SerializeField] RoomData[] trophies;
    [SerializeField] RoomData[] fights;
    [SerializeField] RoomData[] longs;
    [SerializeField] RoomData[] arenas;
    [SerializeField] RoomData[] bosses;*/

    [SerializeField] GameObject roomBase;
    [SerializeField] Transform rooms;
    [SerializeField] GunStructureType[] gunTypes;
    [SerializeField] Texture2D cursor;
    [SerializeField] AudioSource sounds;
    [SerializeField] AudioSource music;

    LevelData selectedLevel;
    public Gun GiveMeGun { get => gunTypes[URandom.Range(0, gunTypes.Length)].CreateGun(); }

    public static LevelController Instance {  get; private set; }
    public bool IsLastLevel { get => currentFloor == selectedLevel.floors.Length - 1; }

    public event Action<RoomType[,]> OnMapCreated;

    static RoomType[][,] map;
    static int currentFloor = 0;

    SRandom rand;

    static int? seed;

    static public int CurrentFloor { get => currentFloor; private set => currentFloor = value; }

    Dictionary<RoomType, string> typeToShort = new Dictionary<RoomType, string> { { RoomType.Null, "N" }, { RoomType.Start, "S" }, { RoomType.Secret, "E" }, { RoomType.Boss, "F" }, { RoomType.Combat, "K" }, { RoomType.Corridor, "C" }, { RoomType.Hard, "H" }, { RoomType.Kladovka, "T" }, { RoomType.Market, "M" }, { RoomType.Void, "O" }};

    private void Awake()
    {
        Instance = this;

        GameController.SSource = sounds;
        GameController.MSource = music;
        
        if (seed == null)
            seed = DateTime.Now.GetHashCode();

        rand = new SRandom(seed.Value);

        selectedLevel = levels[rand.Next(levels.Length)];
        music.resource = selectedLevel.floors[CurrentFloor].music;
        music.Play();
        Cursor.SetCursor(cursor, new Vector2(cursor.width/2f, cursor.height/2f), CursorMode.Auto);
    }

    float musicStopped = 0;

    public void PlayBossTheme(AudioResource theme)
    {
        musicStopped = music.pitch;
        StartCoroutine(ChangeMusic(theme));
    }

    IEnumerator ChangeMusic(AudioResource newMusic)
    {
        float v = GameController.MVolume*GameController.GVolume;
        while (v > 0)
        {
            v -= Time.deltaTime;
            music.volume = v;
            yield return new WaitForEndOfFrame();
        }

        music.resource = newMusic;
        music.Play();
        while (v < GameController.MVolume *GameController.GVolume)
        {
            v += Time.deltaTime;
            music.volume = v;
            yield return new WaitForEndOfFrame();
        }
        music.volume = GameController.MVolume * GameController.GVolume;
    }

    public void BossDefeated()
    {
        StartCoroutine(ChangeMusic(selectedLevel.floors[CurrentFloor].music));
    }

    void Start()
    {
        StartCoroutine(CreateMap());
    }

    public void LoadNextFloor()
    {
        CurrentFloor++;

        PlayerController.Instance.Save();

        SceneManager.LoadScene(1);
    }

    static public void Refresh()
    {
        CurrentFloor = 0;
        seed = null;
        map = null;
    }

     IEnumerator CreateMap()
    {
        if (map != null)
            yield return null;
        map = new RoomType[selectedLevel.floors.Length][,];

        for (int x = 0; x < map.Length; x++)
        {
            int mapSize = (4 + x);
            map[x] = new RoomType[mapSize, mapSize];
            var elevatorPos = RandomPos(mapSize);

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                    map[x][i, j] = RoomType.Null;
            }

            map[x][elevatorPos.x, elevatorPos.y] = RoomType.Start;

            var bossPos = RandomPosOnDistance(mapSize, elevatorPos, mapSize);

            map[x][bossPos.x, bossPos.y] = RoomType.Boss;

            GeneratePathBetween(elevatorPos, bossPos, x);

            int roomsAll = rand.Next(mapSize * mapSize / 3, mapSize * mapSize / 2);

            List<Vector2Int> roomsCur = new List<Vector2Int> { elevatorPos, bossPos };

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (map[x][j, i] == RoomType.Corridor)
                        roomsCur.Add(new Vector2Int(j, i));
                }
            }

            int r = 0;
            while (roomsCur.Count < roomsAll && r < 100)
            {
                var from = roomsCur[rand.Next(0, roomsCur.Count)];
                roomsCur.AddRange(GeneratePathBetween(from, RandomPosOnDistance(mapSize / 2, from, mapSize), x));
                roomsCur = roomsCur.Distinct().ToList();
                r++;
            }

            if (GetNeighbors(bossPos, mapSize).Where(r => map[x][r.x, r.y] == RoomType.Corridor).ToArray().Length > 1)
            {
                var ns = GetNeighbors(bossPos, mapSize).Where(r => map[x][r.x, r.y] == RoomType.Corridor).ToArray();
                int e = rand.Next(0, ns.Length);
                for (int i = 0; i < ns.Length; i++)
                {
                    if (i != e)
                    {
                        map[x][ns[i].x, ns[i].y] = RoomType.Void;
                    }
                }
            }

            int maxLladovkaCount = rand.Next(3);
            bool hasMarket = false;

            for (int i = 2; i < roomsCur.Count; i++)
            {
                var ns = GetNeighbors(roomsCur[i], mapSize).Where(r => map[x][r.x, r.y] != RoomType.Null).ToArray();
                if (ns.Length == 1)
                {
                    if (rand.Next(100) < 25 && maxLladovkaCount > 0)
                    {
                        maxLladovkaCount--;
                        map[x][roomsCur[i].x, roomsCur[i].y] = RoomType.Kladovka;
                        map[x][ns[0].x, ns[0].y] = RoomType.Hard;
                    }
                    else if (!hasMarket)
                    {
                        map[x][roomsCur[i].x, roomsCur[i].y] = RoomType.Market;
                        hasMarket = true;
                    }
                }
            }

            int secrets = rand.Next(3);

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (map[x][j, i] == RoomType.Null)
                    {
                        var ns = GetNeighbors(new Vector2Int(j, i), mapSize).Where(r => map[x][r.x, r.y] != RoomType.Null && map[x][r.x, r.y] != RoomType.Secret && map[x][r.x, r.y] != RoomType.Boss && map[x][r.x, r.y] != RoomType.Void).ToArray();
                        if (rand.Next(100) < 10 * ns.Length && secrets > 0)
                        {
                            secrets--;
                            map[x][j, i] = RoomType.Secret;
                        }
                        else map[x][j, i] = RoomType.Void;
                    }
                    else if (map[x][j, i] == RoomType.Corridor)
                    {
                        if (rand.Next(100) < 65)
                        {
                            if (rand.Next(100) < 90)
                                map[x][j, i] = RoomType.Combat;
                            else map[x][j, i] = RoomType.Hard;
                        }
                    }
                }
            }

            map[x][elevatorPos.x, elevatorPos.y] = RoomType.Start;

            string txt = "";
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    txt = txt + typeToShort[map[x][i, j]] + ", ";
                }
                txt = txt + "\n";
            }
            Debug.Log(txt);
            yield return new WaitForEndOfFrame();
        }
        GenerateFloor();
    }


    int ShortestWay(Vector2Int start, Vector2Int end)
    {
        return (int)(Mathf.Abs(end.x - start.x) + Mathf.Abs(end.y - start.y));
    }

    Vector2Int RandomPos(int size)
    {
        return new Vector2Int(rand.Next(0, size), rand.Next(0, size));
    }

    Vector2Int RandomPosOnDistance(int distance, Vector2Int from, int size)
    {
        int curDist = 0;
        Vector2Int result;

        result = RandomPos(size);
        curDist = ShortestWay(result, from);
        for (int i = 0; i < size*size && curDist < distance; i++)
        {
            result = RandomPos(size);
            curDist = ShortestWay(result, from);
        }

        return result;
    }

    List<Vector2Int> GeneratePathBetween(Vector2Int start, Vector2Int end, int floor)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int prev = new Vector2Int(-1,-1);
        Vector2Int pos = start;
        path.Add(pos);
        int i = 0;
        try
        {
            while (pos != end && i < 100)
            {
                if (!path.Contains(pos) && map[floor][pos.x, pos.y] != RoomType.Boss && map[floor][pos.x, pos.y] != RoomType.Start)
                {
                    map[floor][pos.x, pos.y] = RoomType.Corridor;
                    path.Add(pos);
                    if (GetNeighbors(pos, map[floor].GetLength(0)).Contains(end))
                        break;
                }

                int x = Mathf.Clamp(end.x - pos.x, -1, 1);
                int y = Mathf.Clamp(end.y - pos.y, -1, 1);

                if(rand.Next(100) < 30)
                {
                    if (rand.Next(100) < 50)
                        pos = pos + new Vector2Int(x, 0);
                    else pos = pos + new Vector2Int(0, y);
                }
                else
                {
                    List<Vector2Int> a = GetNeighbors(pos, map[floor].GetLength(0)).ToList();
                    a.RemoveAll(x => path.Contains(x));
                    if(a.Count > 0)
                        pos = a[rand.Next(0, a.Count)];
                    else
                    {
                        if (rand.Next(100) < 50)
                            pos = pos + new Vector2Int(x, 0);
                        else pos = pos + new Vector2Int(0, y);
                    }
                }
                i++;
            }
        }
        finally
        {

        }
        return path;
    }

    bool InBounds(Vector2Int room, int size)
    {
        return Mathf.Clamp(room.x, 0, size - 1) == room.x && Mathf.Clamp(room.y, 0, size - 1) == room.y;
    }

    Vector2Int[] GetNeighbors(Vector2Int room, int size)
    {
        List<Vector2Int> ns = new List<Vector2Int> { room + Vector2Int.right, room + Vector2Int.left, room + Vector2Int.down, room + Vector2Int.up };
        ns.RemoveAll(x => !InBounds(x, size));
        return ns.ToArray();
    }

    void GenerateFloor()
    {

        RoomController[][] roomLinks = new RoomController[map[CurrentFloor].GetLength(0)][];

        Vector3 pos = Vector3.zero;

        for(int i = 0; i < map[CurrentFloor].GetLength(0);  i++)
        {
            roomLinks[i] = new RoomController[map[CurrentFloor].GetLength(0)];
            for(int j = 0; j < map[CurrentFloor].GetLength(0); j++)
            {
                RoomData roomData = new RoomData();

                switch (map[CurrentFloor][i,j])
                {
                    case RoomType.Void:
                    case RoomType.Null:
                    case RoomType.Secret:
                        roomLinks[i][j] = null;
                        continue;

                    case RoomType.Start:
                        roomData = selectedLevel.floors[CurrentFloor].start[rand.Next(selectedLevel.floors[CurrentFloor].start.Length)];
                        break;
                    case RoomType.Corridor:
                        roomData = selectedLevel.floors[CurrentFloor].corridor[rand.Next(selectedLevel.floors[CurrentFloor].corridor.Length)];
                        break;
                    case RoomType.Combat:
                        roomData = selectedLevel.floors[CurrentFloor].combat[rand.Next(selectedLevel.floors[CurrentFloor].combat.Length)];
                        break;
                    case RoomType.Kladovka:
                        roomData = selectedLevel.floors[CurrentFloor].kladovka[rand.Next(selectedLevel.floors[CurrentFloor].kladovka.Length)];
                        break;
                    case RoomType.Market:
                        roomData = selectedLevel.floors[CurrentFloor].market[rand.Next(selectedLevel.floors[CurrentFloor].market.Length)];
                        break;
                    case RoomType.Hard:
                        roomData = selectedLevel.floors[CurrentFloor].hard[rand.Next(selectedLevel.floors[CurrentFloor].hard.Length)];
                        break;
                    case RoomType.Boss:
                        roomData = selectedLevel.floors[CurrentFloor].boss[rand.Next(selectedLevel.floors[CurrentFloor].boss.Length)];
                        break;
                    default: continue;
                }

                var room = Instantiate(roomBase, pos, Quaternion.identity, rooms);

                room.name = $"{room.name}[{i}][{j}]";
                roomLinks[i][j] = room.GetComponent<RoomController>();
                roomLinks[i][j].Data = roomData;
                roomLinks[i][j].Init(new Vector2Int(i,j));

                if (map[CurrentFloor][i, j] == RoomType.Start)
                    PlayerController.Instance.transform.position = pos + new Vector3(0, -50);

                pos += new Vector3(2000,0);
            }
        }
        for (int i = 0; i < roomLinks.Length; i++)
        {
            for(int j = 0; j < roomLinks[i].Length; j++)
            {
                if (roomLinks[i][j] == null)
                    continue;
                RoomController[] ns = new RoomController[] { null, null, null, null, null, null, null, null, null };

                if(i > 0 && roomLinks[i - 1][j] != null)
                    ns[1] = roomLinks[i-1][j];
                if (i < roomLinks.Length-1 && roomLinks[i + 1][j] != null)
                    ns[7] = roomLinks[i + 1][j];
                if (j > 0 && roomLinks[i][j -1] != null)
                    ns[3] = roomLinks[i][j-1];
                if (j < roomLinks[i].Length-1 && roomLinks[i][j + 1] != null)
                    ns[5] = roomLinks[i][j+1];
                roomLinks[i][j].CheckDoors(ns);
            }
        }

        OnMapCreated?.Invoke(map[CurrentFloor]);
    }

    
}

public enum RoomType
{
    Null,
    Void,
    Combat,
    Corridor,
    Hard,
    Boss,
    Kladovka,
    Market,
    Start,
    Secret
}