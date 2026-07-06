using System.Collections.Generic;
using UnityEngine;

public class BossShootAndBoomAttack : ShootingEnemy
{
    [SerializeField] float boomChance;
    [SerializeField] float boomMinDelay;
    [SerializeField] GameObject boom;
    [SerializeField] float boomPercent;
    [SerializeField] Gun bossGun;
    float timer = 0;
    Animator anim;

    protected override void Start()
    {
        base.Start();
        gun.SetGun(bossGun);
        gun.CurGun.CurMagazine = gun.CurGun.Magazine;
        anim = GetComponent<Animator>();
    }

    public override bool CanAttack(PlayerController player)
    {
        timer += Time.deltaTime;
        if (timer >= boomMinDelay)
        {
            if (Random.value < boomChance)
                return true;
            else timer = 0;
        }
        return base.CanAttack(player);
    }

    public override void Attack(PlayerController player)
    {
        if (timer >= boomMinDelay)
        {
            timer = 0;
            List<Vector2Int> toBoom = new List<Vector2Int>();
            bool[,] room = GetComponent<EnemyController>().Room;
            for (int i = 0; i < room.GetLength(0); i++)
            {
                for (int j = 0; j < room.GetLength(1); j++)
                {
                    if (room[i, j])
                    {
                        if (Random.value < boomPercent)
                        {
                            toBoom.Add(new Vector2Int(i, j));
                        }
                    }
                }
            }
            foreach (Vector2Int id in toBoom)
            {
                var pos = DefaultFunctions.CoordToPosition((id.x, id.y), room.GetLength(1), room.GetLength(0), transform.parent);
                Instantiate(boom, pos, Quaternion.identity, transform.parent);
            }
            if (CanAttack(player))
                base.Attack(player);
        }
        else base.Attack(player);
    }
    public override void GunRotate()
    {
        base.GunRotate();
        if (angle > 0 && angle < 180)
        {
            anim.SetFloat("axisY", -1);
            var parts = gun.GetComponentsInChildren<SpriteRenderer>();
            foreach(var part in parts)
            {
                part.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
            }
        }
        else
        {
            anim.SetFloat("axisY", 1); 
            var parts = gun.GetComponentsInChildren<SpriteRenderer>();
            foreach (var part in parts)
            {
                part.sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 1;
            }
        }
    }
}
