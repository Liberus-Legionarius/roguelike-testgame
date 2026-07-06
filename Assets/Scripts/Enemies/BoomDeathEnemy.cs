using UnityEngine;

public class BoomDeathEnemy : DefaultEnemyDeath, IEnemyDeath
{
    [SerializeField] float radius;
    [SerializeField] float power;
    [SerializeField] int damage;
    override public void Death()
    {
        DefaultFunctions.Explode(transform.position, radius, power, damage);
        base.Death();
    }
}
