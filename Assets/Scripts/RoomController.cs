using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Linq;

public class RoomController : MonoBehaviour
{
    [SerializeField] RoomData data;

    public RoomData Data { get { return data; } set { data = value; } }

    RoomController[] sosedy = new RoomController[] { };

    List<EnemyController> enemies = new List<EnemyController>();

    bool[,] walkable;
    bool[,] flyWalkable;

    bool passed = false;

    System.Random rand;


    int[,] grid;
    public Vector2 Elevator {  get; private set; }

    List<DoorsController> doors = new List<DoorsController>();
    Vector2Int id;

    private void Awake()
    {
        rand = new System.Random();
    }
    public void Init(Vector2Int id)
    {

        grid = new int[data.table.Length, data.table[0].row.Length];
        
        this.id = id;

        var box = GetComponent<BoxCollider2D>();
        box.size = new Vector2(data.table[0].row.Length * 25, data.table.Length * 25);
        walkable = new bool[grid.GetLength(0), grid.GetLength(1)];
        flyWalkable = new bool[grid.GetLength(0), grid.GetLength(1)];
        for(int i = 0; i < grid.GetLength(0); i++)
        {
            for(int j = 0; j < grid.GetLength(1); j++)
            {
                grid[i, j] = data.table[i].row[j];
            }
        }
        GenerateRoom();
    }


    public void CheckDoors(RoomController[] ns)
    {
        sosedy = ns;

        DestroyDoors();

        SetupDoors();

        /*for (int i = 0; i < 3; i++)
        {
            for(int j = 0; j < 3; j++)
            {
                if (sosedy[i, j] == null)
                    DestroyDoors(new Vector2Int(i, j));
                else SetupDoors(new Vector2Int(i, j));
            }
        }*/
  
    }

    void GenerateRoom()
    {
        Vector3 zerozero = transform.position + new Vector3(grid.GetLength(1) / 2 * -25, grid.GetLength(0) / 2 * 25);
        int x = 0;
        for (int i = 0; i < grid.GetLength(1); i++)
        {
            for (int j = 0; j < grid.GetLength(0); j++)
            {
                x++;
                if (grid[i,j] == -1)
                {
                    zerozero += new Vector3(25, 0);
                    continue;
                }


                GameObject cell = data.cells[grid[i,j]];

                GameObject go = Instantiate(cell, zerozero, Quaternion.identity, transform);

                if(cell.tag == "door")
                {
                    var d = go.GetComponent<DoorsController>();
                    d.Init(GetDoorId(j,i), cell);
                    doors.Add(d);
                    go.name = "door" + d.Id;
                }

                if (cell.TryGetComponent(out BoxCollider2D bc) && cell.layer != 11)
                {
                    walkable[i, j] = false;
                    if(cell.layer == 9)
                        flyWalkable[i, j] = true;
                    else flyWalkable[i,j] = false;
                }
                else
                {
                    walkable[i, j] = true;
                    flyWalkable[i, j] = true;
                }
                zerozero += new Vector3(25, 0);
            }
            zerozero.x = transform.position.x + grid.GetLength(1) / 2 * -25;
            zerozero -= new Vector3(0, 25);
        }
        if (data.roomType == RoomType.Start)
        {
            CreateElevator();
        }
        else if(data.roomType == RoomType.Boss)
        {
            Elevator = DefaultFunctions.CoordToPosition((data.specialObjectPos.x, data.specialObjectPos.y), data.table[0].row.Length, data.table.Length, transform);
        }

        for(int i = 0; i < data.objs.Length; i++)
        {
            int n = rand.Next(data.objs[i].objVariants.Length);
            if (data.objs[i].objVariants[n] == null)
                continue;
            Instantiate(data.objs[i].objVariants[n], new Vector3(data.objsPos[i].x * 25, data.objsPos[i].y * -25) + transform.position + new Vector3(grid.GetLength(1) / 2 * -25, grid.GetLength(0) / 2 * 25), Quaternion.identity, transform);
        }
    }

    Vector2Int GetDoorId(int x, int y)
    {
        int posX = 0;
        int posY = 0;
        if (x == 0)
        {
            posX = 0;
        }
        else if (x == data.table[0].row.Length - 1)
        {
            posX = 2;
        }
        else posX = 1;
        if (y == 0)
        {
            posY = 0;
        }
        else if (y == data.table.Length - 1)
        {
            posY = 2;
        }
        else posY = 1;
        return new Vector2Int(posX, posY);
    }

    void SetupDoors(Vector2Int roomPos)
    {
        var d = doors.Where(x => x.Id == roomPos).ToArray();
        
        for(int i = 0; i < d.Length; i++)
        {
            //d[i].TeleportPos = sosedy[roomPos.x, roomPos.y].GetEnterPos(roomPos);
            if (data.roomType == RoomType.Combat || data.roomType == RoomType.Hard || data.roomType == RoomType.Boss)
                d[i].Open = false;
            else passed = true;
        }
    }

    void SetupDoors()
    {
        foreach (var d in doors)
        {
            d.TeleportPos = sosedy[d.Id.x + d.Id.y * 3].GetEnterPos(d.Id);
            if (data.roomType == RoomType.Combat || data.roomType == RoomType.Hard || data.roomType == RoomType.Boss)
                d.Open = false;
            else passed = true;
        }
    }

    void DestroyDoors(Vector2Int doorPos)
    {
        var d = doors.Where(x => x.Id == doorPos).ToArray();


        for (int i = 0; i < d.Length; i++)
        {
            var go = data.doorToWall.GetWall(d[i].Orig);

            Instantiate(go, d[i].transform.position, Quaternion.identity, transform);
            Destroy(d[i].gameObject);
        }
        
    }

    void DestroyDoors()
    {
        var toRemove = new List<DoorsController>();
        foreach (var d in doors)
        {
            if (sosedy[d.Id.x + d.Id.y * 3] == null)
            {
                
                var go = data.doorToWall.GetWall(d.Orig);

                Instantiate(go, d.transform.position, Quaternion.identity, transform);
                toRemove.Add(d);
                Destroy(d.gameObject);
            }
        }
        doors.RemoveAll(x => toRemove.Contains(x));
    }


    public Vector3 GetEnterPos(Vector2Int pos)
    {
        pos.x = pos.x == 0 ? 2 : pos.x == 2 ? 0 : pos.x;
        pos.y = pos.y == 0 ? 2 : pos.y == 2 ? 0 : pos.y;
        var d = doors.Find(x => x.Id == pos);
        if (d != null)
            return d.transform.position;
        else return Vector3.zero;
    }


    public static event Action<Vector2Int> OnPlayerEnter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            OnPlayerEnter?.Invoke(id);
            if(data.enemiesPos.Length > 0 && !passed)
            {
                passed = true;
                foreach (var pos in data.enemiesPos)
                {
                    Vector2 position = new Vector2(pos.x * 25 - data.table[0].row.Length * 25/2, pos.y*-25 + data.table.Length * 25/2) + (Vector2)transform.position;
                    var enemy = Instantiate(data.enemies[UnityEngine.Random.Range(0, data.enemies.Length)], position, Quaternion.identity, transform).GetComponent<EnemyController>();
                    enemy.Init(enemy.gameObject.layer == 8 ? flyWalkable : walkable);
                    enemies.Add(enemy);
                    enemy.OnEnemyDeath += EnemyDied;
                }
            }
            
        }
    }

    void EnemyDied(EnemyController enemy)
    {
        enemies.Remove(enemy);
        if(enemies.Count == 0)
        {
            foreach(var door in doors)
            {
                door.Open = true;
            }
        }
    }
    public void CreateElevator()
    {
        Instantiate(data.specialObject, DefaultFunctions.CoordToPosition((data.specialObjectPos.x, data.specialObjectPos.y), data.table[0].row.Length, data.table.Length, transform), Quaternion.identity, transform);
    }
}
