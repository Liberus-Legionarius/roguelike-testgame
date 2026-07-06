using UnityEngine;

public class EnemyStand : MonoBehaviour, IEnemyMove
{
    public float Speed {  get; set; }
    public void Move(PlayerController player)
    {

    }

    public void InitMap(bool[,] room)
    {

    }
}
