using Unity.VisualScripting;
using UnityEngine;
using AStar;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;

public class GroundEnemy : MonoBehaviour, IEnemyMove
{
    [SerializeField] protected bool hasMaxSpeed;
    [SerializeField] protected float speed;
    protected Rigidbody2D rb;
    bool[,] map;
    (int,int)[] path;
    Animator anim;

    public Action<float, float> OnChangedSide;

    public float Speed { get => speed; set => speed = value; }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        Speed += UnityEngine.Random.Range(-5,5);
    }
    public void Move(PlayerController player)
    {
        SetAnimation(player.transform.position);
        /*(int, int) playerPos = DefaultFunctions.PositionToCoord(player.transform, map.GetLength(1), map.GetLength(0), transform.parent);
        (int, int) enemyPos = DefaultFunctions.PositionToCoord(transform, map.GetLength(1), map.GetLength(0), transform.parent);
        path = GeneratePath(enemyPos, playerPos);
        MoveAlready(path[0], player, Speed);*/
        if (Physics2D.Linecast(transform.position, player.transform.position, ~((1 << 3) | (1 << 6) | (1 << 7) | (1 << 8) | (1 << 11) | (1 << 12))).collider.gameObject != player.gameObject)
        {
            (int, int) playerPos = DefaultFunctions.PositionToCoord(player.transform, map.GetLength(1), map.GetLength(0), transform.parent);
            (int, int) enemyPos = DefaultFunctions.PositionToCoord(transform, map.GetLength(1), map.GetLength(0), transform.parent);
            path = AStarPathfinding.GeneratePathSync(enemyPos.Item1, enemyPos.Item2, playerPos.Item1, playerPos.Item2, map);
            (int, int) next;
            if (path.Length > 0)
            {
                
                next = path.Length > 1 ? path[1] : path[0];

                Debug.Log($"Игрок: {playerPos}\nВраг: {enemyPos}\nНоль: {path[0]}\nОдин: {path[1]}\n След: {next}");
                MoveAlready((DefaultFunctions.CoordToPosition(next, map.GetLength(1), map.GetLength(0), transform.parent) - (Vector2)transform.position).normalized, player, speed);
            }
        }
        else MoveAlready((player.transform.position - transform.position).normalized, player, speed);
    }

    Vector2[] GeneratePath((int,int) start, (int, int) end)
    {
        if (Physics2D.Linecast(transform.position, PlayerController.Instance.transform.position, ~((1 << 3) | (1 << 6) | (1 << 7) | (1 << 8) | (1 << 11))).collider.tag == "Player")
        {
            return new Vector2[] { (DefaultFunctions.CoordToPosition(end, map.GetLength(1), map.GetLength(0), transform.parent) - (Vector2)transform.position).normalized };
        }
        var s = new Vector2Int(start.Item1, start.Item2);
        var e = new Vector2Int(end.Item1, end.Item2);
        Vector2Int pos = s;
        var path = new List<Vector2>();
        while (pos != e)
        {
            var ns = GetNeighbors(pos);
            int x = 0;
            for(int i = 0; i < ns.Length; i++)
            {
                if (Mathf.Abs(ns[i].x - e.x) + Mathf.Abs(ns[i].y - e.y) < Mathf.Abs(ns[x].x - e.x) + Mathf.Abs(ns[x].y - e.y))
                    x = i;
            }
            pos = ns[x];
            path.Add(pos);
        }
        return path.ToArray();
    }

    Vector2Int[] GetNeighbors(Vector2Int point)
    {
        var ns = new List<Vector2Int>();
        int sx = Mathf.Clamp(point.x-1, 0, map.Length-1);
        int sy = Mathf.Clamp(point.y-1, 0, map.Length-1);
        int ex = Mathf.Clamp(point.x+1, 0, map.Length-1);
        int ey = Mathf.Clamp(point.y+1, 0, map.Length-1);
        for (int i = sy; i <= ey; i++)
        {
            for (int j = sx; j <= ex; j++)
            {
                if (map[i, j] && (i != point.y || j != point.x) && (i == point.y || j == point.x))
                {
                    ns.Add(new Vector2Int(i,j));
                }
            }
        }
        return ns.ToArray();
    }

    void SetAnimation(Vector2 playerPos)
    {
        if (playerPos.y > transform.position.y + 60)
            anim.SetFloat("axisY", 1);
        else anim.SetFloat("axisY", -1);
        if (playerPos.x > transform.position.x)
            anim.SetFloat("axisX", 1);
        else anim.SetFloat("axisX", -1);
        if (rb.linearVelocity != Vector2.zero)
            anim.SetFloat("isMove", 1);
        else anim.SetFloat("isMove", -1);
        OnChangedSide?.Invoke(anim.GetFloat("axisX"), anim.GetFloat("axisY"));
    }

    protected virtual void MoveAlready(Vector2 dir, PlayerController player, float speed)
    {
        rb.AddForce(((dir * speed) - (hasMaxSpeed ? rb.linearVelocity : Vector2.zero)) * 100);
    }

    public void InitMap(bool[,] room)
    {
        map = room;
        string text = "";
        for(int i = 0; i < room.GetLength(0); i++)
        {
            for (int j = 0; j < room.GetLength(1); j++)
            {
                text = text + map[j,i] + ", ";
            }
            text = text + "\n";
        }
        Debug.Log(text);
    }

    
}
