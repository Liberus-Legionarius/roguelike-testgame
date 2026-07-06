using UnityEngine;

public class BoomAttackEnemy : MonoBehaviour, IEnemyAttack
{
    [SerializeField] int damage;
    public int Damage { get => damage; set => damage = value; }
    bool wasCollision = false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            wasCollision = true;
        }
    }
    public bool CanAttack(PlayerController player)
    {
        if(wasCollision)
        {
            return true;
        }
        return false;
    }

    public void Attack(PlayerController player)
    {
        GetComponent<EnemyController>().OtherDeath();
        GetComponent<IEnemyDeath>().Death();
    }
}
